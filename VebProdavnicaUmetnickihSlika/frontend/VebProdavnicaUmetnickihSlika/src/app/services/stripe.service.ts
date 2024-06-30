import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { OrderDetail } from '../models/OrderDetail';
import { StripePaymentDto } from '../models/StripePaymentDto';

@Injectable({
  providedIn: 'root'
})
export class StripeService {
  private baseUrl = 'http://localhost:7171/api/Stripe'; // Prilagodite URL vašim potrebama

  constructor(private http: HttpClient) { }

  processPayment(paymentData: StripePaymentDto): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/process-payment`, paymentData);
  }

  createPaymentIntent(paymentData: StripePaymentDto): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/create-payment-intent`, paymentData);
  }

}