import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CalculateTaxRequest, CalculateTaxResponse } from '../models/tax-calculation.model';

@Injectable({
  providedIn: 'root'
})
export class TaxCalculatorService {
  private http = inject(HttpClient);

  private apiUrl = 'http://localhost:5260/api/incometax';

  calculateTax(request: CalculateTaxRequest): Observable<CalculateTaxResponse> {
    return this.http.post<CalculateTaxResponse>(`${this.apiUrl}/calculate`, request);
  }
}