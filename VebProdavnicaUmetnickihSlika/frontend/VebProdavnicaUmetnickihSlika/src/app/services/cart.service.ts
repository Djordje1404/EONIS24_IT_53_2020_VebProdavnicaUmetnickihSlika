import { Injectable } from '@angular/core';
import { OrderDetail } from '../models/OrderDetail';
import { BehaviorSubject } from 'rxjs';
import { LocalStorageService } from './local-storage.service';

@Injectable({
  providedIn: 'root'
})
export class CartService {
  private orderDetailsSubject = new BehaviorSubject<OrderDetail[]>(this.loadCartFromLocalStorage());
  orderDetails$ = this.orderDetailsSubject.asObservable();
  private cartKey = 'cart';

  constructor(private localStorageService: LocalStorageService) {}

  get orderDetails(): OrderDetail[] {
    return this.orderDetailsSubject.getValue();
  }

  addToCart(orderDetail: OrderDetail): void {
    const currentOrderDetails = this.orderDetails;
    const existingOrderDetail = currentOrderDetails.find(detail => detail.productId === orderDetail.productId);

    if (existingOrderDetail) {
      existingOrderDetail.quantity += orderDetail.quantity;
    } else {
      currentOrderDetails.push(orderDetail);
    }

    this.orderDetailsSubject.next(currentOrderDetails);
    this.saveCartToLocalStorage(currentOrderDetails);
  }

  getCart(): OrderDetail[] {
    const cart = localStorage.getItem(this.cartKey);
    return cart ? JSON.parse(cart) : [];
  }

  updateCart(orderDetails: OrderDetail[]): void {
    this.orderDetailsSubject.next(orderDetails);
    this.saveCartToLocalStorage(orderDetails);
  }

  removeFromCart(orderDetailId: string): void {
    const currentOrderDetails = this.orderDetails.filter(detail => detail.orderDetailId !== orderDetailId);
    this.orderDetailsSubject.next(currentOrderDetails);
    this.saveCartToLocalStorage(currentOrderDetails);
  }

  clearCart(): void {
    this.orderDetailsSubject.next([]);
    this.saveCartToLocalStorage([]);
  }

  private saveCartToLocalStorage(orderDetails: OrderDetail[]): void {
    this.localStorageService.setItem('cart', JSON.stringify(orderDetails));
  }

  private loadCartFromLocalStorage(): OrderDetail[] {
    const cart = this.localStorageService.getItem('cart');
    return cart ? JSON.parse(cart) : [];
  }
}