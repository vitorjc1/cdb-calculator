export interface CdbCalculationRequest {
  initialValue: number;
  months: number;
}

export interface CdbCalculationResponse {
  grossAmount: number;
  netAmount: number;
}
