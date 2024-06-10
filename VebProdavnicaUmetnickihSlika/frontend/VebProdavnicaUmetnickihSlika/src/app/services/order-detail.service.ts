import { Injectable } from '@angular/core';
import { ORDERDETAIL_URL, ORDER_URL } from '../app.constants';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { OrderDetail } from '../models/OrderDetail';

@Injectable({
  providedIn: 'root'
})
export class OrderDetailService {

  constructor(private http: HttpClient) { }

  saveOrderDetails(orderDetails: any): Observable<any> {
    return this.http.post(ORDERDETAIL_URL, orderDetails);
  }

  getOrderDetailsByOrderHeaderId(orderHeaderId: string): Observable<{ orderHeader: any, orderDetail: OrderDetail[] }> {
    return this.http.get<{ orderHeader: any, orderDetail: OrderDetail[] }>(`${ORDER_URL}/details/${orderHeaderId}`);
  }
  
}