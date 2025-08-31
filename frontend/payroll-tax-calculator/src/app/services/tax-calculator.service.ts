import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CalculateTaxRequest, CalculateTaxResponse } from '../models/tax-calculation.model';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class TaxCalculatorService {
  private http = inject(HttpClient);

  private apiUrl = `${environment.apiUrl}/incometax`;

  calculateTax(request: CalculateTaxRequest): Observable<CalculateTaxResponse> {
    return this.http.post<CalculateTaxResponse>(`${this.apiUrl}/calculate`, request);
  }
}