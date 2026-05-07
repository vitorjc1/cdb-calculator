import { CurrencyPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { AbstractControl, FormControl, FormGroup, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { finalize } from 'rxjs';

import { CdbCalculationResponse } from './cdb-calculation.models';
import { CdbCalculatorService } from './cdb-calculator.service';

const currencyFormatter = new Intl.NumberFormat('pt-BR', {
  minimumFractionDigits: 2,
  maximumFractionDigits: 2,
});

const allowedNavigationKeys = new Set([
  'ArrowLeft',
  'ArrowRight',
  'ArrowUp',
  'ArrowDown',
  'Backspace',
  'Delete',
  'End',
  'Enter',
  'Home',
  'Tab',
]);

function parseCurrencyValue(value: string | null | undefined): number | null {
  const rawValue = value?.trim() ?? '';

  if (rawValue.length === 0)
  {
    return null;
  }

  const normalizedValue = rawValue.replace(/\./g, '').replace(',', '.');
  const parsedValue = Number.parseFloat(normalizedValue);

  return Number.isFinite(parsedValue) ? parsedValue : null;
}

function parseMonthsValue(value: string | null | undefined): number | null {
  const digits = value?.replace(/\D/g, '') ?? '';

  if (digits.length === 0)
  {
    return null;
  }

  return Number.parseInt(digits, 10);
}

function sanitizeCurrencyInput(value: string): string {
  const normalizedValue = value.replace(/\s+/g, '').replace(/[^\d,\.]/g, '').replace(/\./g, ',');
  const [integerCandidate, ...decimalCandidates] = normalizedValue.split(',');
  const integerPart = integerCandidate.replace(/\D/g, '').replace(/^0+(?=\d)/, '');
  const decimalPart = decimalCandidates.join('').replace(/\D/g, '').slice(0, 2);
  const hasSeparator = normalizedValue.includes(',');

  if (!integerPart && !decimalPart && !hasSeparator)
  {
    return '';
  }

  if (hasSeparator)
  {
    return `${integerPart || '0'},${decimalPart}`;
  }

  return integerPart;
}

function sanitizeMonthsInput(value: string): string {
  return value.replace(/\D/g, '').replace(/^0+(?=\d)/, '');
}

function formatCurrencyValue(value: string): string {
  const parsedValue = parseCurrencyValue(value);

  return parsedValue === null ? value : currencyFormatter.format(parsedValue);
}

function currencyValueValidator(control: AbstractControl): ValidationErrors | null {
  const rawValue = `${control.value ?? ''}`.trim();

  if (rawValue.length === 0)
  {
    return null;
  }

  const parsedValue = parseCurrencyValue(rawValue);

  return parsedValue !== null && parsedValue > 0 ? null : { currency: true };
}

function monthsValueValidator(control: AbstractControl): ValidationErrors | null {
  const rawValue = `${control.value ?? ''}`.trim();

  if (rawValue.length === 0)
  {
    return null;
  }

  const parsedValue = parseMonthsValue(rawValue);

  return parsedValue !== null && parsedValue > 1 ? null : { months: true };
}

function isShortcutKey(event: KeyboardEvent): boolean {
  return event.ctrlKey || event.metaKey || event.altKey;
}

function isDigitKey(key: string): boolean {
  return /^\d$/.test(key);
}

@Component({
  selector: 'app-root',
  imports: [CurrencyPipe, ReactiveFormsModule],
  templateUrl: './app.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class App {
  private readonly cdbCalculatorService = inject(CdbCalculatorService);

  protected readonly result = signal<CdbCalculationResponse | null>(null);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly isLoading = signal(false);

  protected readonly form = new FormGroup({
    initialValue: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, currencyValueValidator],
    }),
    months: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, monthsValueValidator],
    }),
  });

  protected handleInitialValueKeydown(event: KeyboardEvent): void {
    if (isShortcutKey(event) || allowedNavigationKeys.has(event.key) || isDigitKey(event.key)) {
      return;
    }

    if (event.key === ',' || event.key === '.') {
      const currentValue = (event.target as HTMLInputElement).value;

      if (!currentValue.includes(',') && !currentValue.includes('.')) {
        return;
      }
    }

    event.preventDefault();
  }

  protected handleMonthsKeydown(event: KeyboardEvent): void {
    if (isShortcutKey(event) || allowedNavigationKeys.has(event.key) || isDigitKey(event.key)) {
      return;
    }

    event.preventDefault();
  }

  protected handleInitialValueInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    const sanitizedValue = sanitizeCurrencyInput(input.value);

    input.value = sanitizedValue;
    this.form.controls.initialValue.setValue(sanitizedValue);
  }

  protected handleMonthsInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    const sanitizedValue = sanitizeMonthsInput(input.value);

    input.value = sanitizedValue;
    this.form.controls.months.setValue(sanitizedValue);
  }

  protected formatInitialValue(): void {
    const formattedValue = formatCurrencyValue(this.form.controls.initialValue.value);

    this.form.controls.initialValue.setValue(formattedValue);
  }

  protected normalizeMonths(): void {
    const normalizedValue = sanitizeMonthsInput(this.form.controls.months.value);

    this.form.controls.months.setValue(normalizedValue);
  }

  protected calculate(): void {
    this.errorMessage.set(null);
    this.result.set(null);

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const initialValue = parseCurrencyValue(this.form.controls.initialValue.value);
    const months = parseMonthsValue(this.form.controls.months.value);

    if (initialValue === null || months === null) {
      return;
    }

    this.isLoading.set(true);

    this.cdbCalculatorService.calculate({ initialValue, months })
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (result) => this.result.set(result),
        error: () => this.errorMessage.set('Não foi possível calcular o investimento. Verifique a API e tente novamente.'),
      });
  }
}
