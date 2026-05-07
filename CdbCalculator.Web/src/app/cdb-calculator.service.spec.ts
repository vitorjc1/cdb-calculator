import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';

import { CdbCalculatorService } from './cdb-calculator.service';

describe('CdbCalculatorService', () => {
  let service: CdbCalculatorService;
  let httpTestingController: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });

    service = TestBed.inject(CdbCalculatorService);
    httpTestingController = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTestingController.verify();
  });

  it('should post calculation request to API', () => {
    service.calculate({ initialValue: 1000, months: 12 }).subscribe((result) => {
      expect(result).toEqual({ grossAmount: 1123.08, netAmount: 1098.47 });
    });

    const request = httpTestingController.expectOne('/api/cdb/calculate');

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ initialValue: 1000, months: 12 });

    request.flush({ grossAmount: 1123.08, netAmount: 1098.47 });
  });
});
