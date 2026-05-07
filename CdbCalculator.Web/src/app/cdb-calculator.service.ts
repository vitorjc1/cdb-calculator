import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { CdbCalculationRequest, CdbCalculationResponse } from './cdb-calculation.models';

@Injectable({ providedIn: 'root' })
export class CdbCalculatorService {
  private readonly httpClient = inject(HttpClient);

  calculate(request: CdbCalculationRequest): Observable<CdbCalculationResponse> {
    return this.httpClient.post<CdbCalculationResponse>('/api/cdb/calculate', request);
  }
}
