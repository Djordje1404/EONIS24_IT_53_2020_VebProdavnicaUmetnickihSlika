import { Injectable } from '@angular/core';
import { ORDERDETAIL_URL } from '../app.constants';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class OrderDetailService {

  constructor(private http: HttpClient) { }

  saveOrderDetails(orderDetails: any): Observable<any> {
    return this.http.post(ORDERDETAIL_URL, orderDetails);
  }

  
}