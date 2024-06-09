import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, concatMap, from, toArray } from 'rxjs';
import { ORDERDETAIL_URL, ORDERHEADER_URL } from '../app.constants';
import { OrderDetail } from '../models/OrderDetail';
import { OrderHeader, orderStatusEnum } from '../models/OrderHeader';

@Injectable({
  providedIn: 'root'
})
export class OrderHeaderService {

  private apiUrl = ORDERHEADER_URL;

  constructor(private http: HttpClient) { }

  createOrderHeader(orderHeader: OrderHeader): Observable<OrderHeader> {
    return this.http.post<OrderHeader>(`${ORDERHEADER_URL}`, orderHeader);
  }

  createOrderDetail(orderDetail: OrderDetail): Observable<OrderDetail> {
    return this.http.post<OrderDetail>(`${ORDERDETAIL_URL}`, orderDetail);
  }

  placeOrder(orderHeader: OrderHeader, orderDetails: OrderDetail[]): Observable<{ orderHeader: OrderHeader, orderDetails: OrderDetail[] }> {
    return new Observable<{ orderHeader: OrderHeader, orderDetails: OrderDetail[] }>((observer) => {
      this.createOrderHeader(orderHeader).subscribe(
        createdOrderHeader => {
          const orderHeaderId = createdOrderHeader.orderId as string;
          const orderDetailsWithHeaderId = orderDetails.map(detail => ({
            orderDetailId: detail.orderDetailId,
            orderId: orderHeaderId, // Assign the newly created order header ID
            productId: detail.productId,
            quantity: detail.quantity
          }));
          console.log("Created orderHeader: " + createdOrderHeader.orderId);
          console.log("Order details being sent: ", orderDetailsWithHeaderId); //do ovde ima productId

          from(orderDetailsWithHeaderId).pipe(
            concatMap(detail => {
              console.log("Creating order detail: ", detail);
              return this.createOrderDetail(detail);
            }),
            toArray()
          ).subscribe(
            createdOrderDetails => {
              // Dodaj productId natrag u createdOrderDetails
              const updatedOrderDetails = createdOrderDetails.map((detail, index) => ({
                ...detail,
                productId: orderDetailsWithHeaderId[index].productId
              }));

              console.log("Updated orderDetails with productId: ", updatedOrderDetails);
              observer.next({ orderHeader: createdOrderHeader, orderDetails: updatedOrderDetails });
              observer.complete();
            },
            error => {
              observer.error(error);
            }
          );
        },
        error => {
          observer.error(error);
        }
      );
    });
  }

  updateOrderStatus(orderId: string, status: orderStatusEnum): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/update-status/${orderId}`, { status });
  }
}