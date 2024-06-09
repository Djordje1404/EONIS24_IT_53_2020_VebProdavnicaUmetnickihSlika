import { Component, OnInit } from '@angular/core';
import { OrderDetail } from '../../models/OrderDetail';
import { CartService } from '../../services/cart.service';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { RouterModule } from '@angular/router';
import { NavbarComponent } from '../navbar/navbar.component';
import { Product } from '../../models/Product';
import { ProductService } from '../../services/product.service';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [
    CommonModule, 
    HttpClientModule, 
    RouterModule, 
    NavbarComponent, 
    FormsModule
  ],
  templateUrl: './cart.component.html',
  styleUrl: './cart.component.css'
})
export class CartComponent implements OnInit {
  orderDetails: OrderDetail[] = [];
  productNameMap: { [key: string]: string } = {};
  productMap: { [key: string]: Product } = {};

  constructor(private cartService: CartService, private productService: ProductService) { }

  ngOnInit(): void {
    console.log('CartComponent initialized');
    this.cartService.orderDetails$.subscribe((orderDetails: OrderDetail[]) => {
      console.log('Order details loaded:', orderDetails);
      this.orderDetails = orderDetails;
      this.loadProductNames();
    }, error => {
      console.error('Error loading order details:', error);
    });
  }

  loadProductNames(): void {
    this.orderDetails.forEach(orderDetail => {
      this.productService.getProduct(orderDetail.productId).subscribe(data => {
        console.log('Product data loaded:', data);
        this.productNameMap[orderDetail.productId] = data.productName;
        this.productMap[orderDetail.productId] = data;
      }, error => {
        console.error('Error loading product data:', error);
      });
    });
  }

  getProductName(productId: string): string {
    return this.productNameMap[productId] || 'Unknown Product';
  }

  getPrice(orderDetail: OrderDetail): number {
    const product = this.productMap[orderDetail.productId];
    if (!product) {
      return 0;
    }
    if (orderDetail.quantity > 10) {
      return product.price10;
    } else if (orderDetail.quantity > 5) {
      return product.price5;
    } else {
      return product.price;
    }
  }

  increaseQuantity(orderDetail: OrderDetail): void {
    if (this.productMap[orderDetail.productId].quantityOnStock > orderDetail.quantity) {
      orderDetail.quantity++;
      this.updateCart();
    } else {
      alert('Not enough stock available');
    }
  }

  decreaseQuantity(orderDetail: OrderDetail): void {
    if (orderDetail.quantity > 1) {
      orderDetail.quantity--;
      this.updateCart();
    }
  }

  updateCart(): void {
    this.cartService.updateCart(this.orderDetails);
  }

  removeFromCart(orderDetailId: string): void {
    console.log('Removing from cart:', orderDetailId);
    this.cartService.removeFromCart(orderDetailId);
  }

  clearCart(): void {
    console.log('Clearing cart');
    this.cartService.clearCart();
  }

  isStockSufficient(): boolean {
    return this.orderDetails.every(orderDetail => 
      orderDetail.quantity <= this.productMap[orderDetail.productId]?.quantityOnStock
    );
  }

  getInsufficientStockProductNames(): string[] {
    return this.orderDetails
      .filter(orderDetail => orderDetail.quantity > this.productMap[orderDetail.productId]?.quantityOnStock)
      .map(orderDetail => this.productNameMap[orderDetail.productId]);
  }
}