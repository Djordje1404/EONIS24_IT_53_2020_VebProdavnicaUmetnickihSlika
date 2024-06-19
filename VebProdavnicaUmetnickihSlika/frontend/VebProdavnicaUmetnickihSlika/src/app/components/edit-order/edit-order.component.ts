import { CommonModule } from '@angular/common';
import { Component, NgModule, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { NavbarComponent } from '../navbar/navbar.component';
import { OrderDetail } from '../../models/OrderDetail';
import { OrderHeader, orderStatusEnum, paymentMethodEnum, paymentStatusEnum } from '../../models/OrderHeader';
import { OrderDetailService } from '../../services/order-detail.service';
import { OrderHeaderService } from '../../services/order-header.service';
import { EnumToStringPipe } from '../../pipes/enum-to-string.pipe';
import { ProductService } from '../../services/product.service';
import { forkJoin } from 'rxjs';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { AdminService } from '../../services/admin.service';

@Component({
  selector: 'app-edit-order',
  standalone: true,
  imports: [CommonModule, NavbarComponent, EnumToStringPipe, FormsModule],
  templateUrl: './edit-order.component.html',
  styleUrl: './edit-order.component.css'
})
export class EditOrderComponent implements OnInit {
  orderId: string | null = null;
  orderHeader: OrderHeader | null = null;
  orderDetails: OrderDetail[] = [];
  productMap: { [key: string]: any } = {};
  userRole: string | null = null;
  updateSuccessMessage: string | null = null;
  admins: any[] = [];


  orderStatuses = [
    { value: orderStatusEnum.Pending, display: 'Pending' },
    { value: orderStatusEnum.Approved, display: 'Approved' },
    { value: orderStatusEnum.Processing, display: 'Processing' },
    { value: orderStatusEnum.Shipped, display: 'Shipped' },
    { value: orderStatusEnum.Cancelled, display: 'Cancelled' },
    { value: orderStatusEnum.Failed, display: 'Failed' }
  ];

  paymentMethods = [
    { value: paymentMethodEnum.Card, display: 'Card' },
    { value: paymentMethodEnum.Paypal, display: 'Paypal' }
  ];

  paymentStatuses = [
    { value: paymentStatusEnum.Pending, display: 'Pending' },
    { value: paymentStatusEnum.Approved, display: 'Approved' },
    { value: paymentStatusEnum.Rejected, display: 'Rejected' }
  ];

  constructor(
    private route: ActivatedRoute,
    private orderHeaderService: OrderHeaderService,
    private orderDetailService: OrderDetailService,
    private productService: ProductService,
    private authService: AuthService,
    private adminService: AdminService
  ) { }

  ngOnInit(): void {
    this.userRole = this.authService.getUserRole();
    this.route.paramMap.subscribe(params => {
      this.orderId = params.get('id');
      if (this.orderId) {
        this.loadData(this.orderId);
      }
    });
    this.loadAdmins(); // Dodato za učitavanje admina
  }

  loadAdmins(): void {
    this.adminService.getAllAdmins().subscribe(
      (admins) => {
        this.admins = admins;
      },
      (error) => {
        console.error('Error fetching admins', error);
      }
    );
  }


  loadData(orderId: string): void {
    forkJoin([
      this.orderDetailService.getOrderDetailsByOrderHeaderId(orderId),
      this.productService.getAllProducts()
    ]).subscribe(
      ([orderResponse, products]) => {
        this.orderHeader = {
          ...orderResponse.orderHeader,
          orderDate: this.formatDate(orderResponse.orderHeader.orderDate),
          shippingDate: this.formatDate(orderResponse.orderHeader.shippingDate),
          paymentDate: this.formatDate(orderResponse.orderHeader.paymentDate),
        };
        this.orderDetails = orderResponse.orderDetail;
        this.productMap = products.reduce((map: { [key: string]: any }, product: any) => {
          map[product.productId] = product;
          return map;
        }, {});
      },
      error => console.error('Error fetching data', error)
    );
  }

  formatDate(date: string): string {
    if (!date) return '';
    return new Date(date).toISOString().split('T')[0];
  }


  calculatePrice(detail: OrderDetail): number {
    const product = this.productMap[detail.productId];
    if (!product) return 0;

    if (detail.quantity > 10) {
      return product.price10;
    } else if (detail.quantity >= 5) {
      return product.price5;
    } else {
      return product.price;
    }
  }

  getValidOrderStatuses(currentStatus: number): any[] {
    const validTransitions: { [key: number]: number[] } = {
      [orderStatusEnum.Pending]: [orderStatusEnum.Pending, orderStatusEnum.Approved, orderStatusEnum.Cancelled],
      [orderStatusEnum.Approved]: [orderStatusEnum.Approved, orderStatusEnum.Processing, orderStatusEnum.Cancelled],
      [orderStatusEnum.Processing]: [orderStatusEnum.Processing, orderStatusEnum.Shipped, orderStatusEnum.Cancelled],
      [orderStatusEnum.Shipped]: [orderStatusEnum.Shipped],
      [orderStatusEnum.Cancelled]: [orderStatusEnum.Cancelled],
      [orderStatusEnum.Failed]: [orderStatusEnum.Failed]
    };
  
    const validStatuses = validTransitions[currentStatus] || [];
    return this.orderStatuses.filter(status => validStatuses.includes(status.value));
  }
  
  validateStatusTransition(oldStatus: number, newStatus: number, type: 'order' | 'payment'): boolean {
    const validTransitions: { [key: string]: { [key: number]: number[] } } = {
      order: {
        [orderStatusEnum.Pending]: [orderStatusEnum.Pending, orderStatusEnum.Approved, orderStatusEnum.Cancelled],
        [orderStatusEnum.Approved]: [orderStatusEnum.Approved, orderStatusEnum.Processing, orderStatusEnum.Cancelled],
        [orderStatusEnum.Processing]: [orderStatusEnum.Processing, orderStatusEnum.Shipped, orderStatusEnum.Cancelled],
        [orderStatusEnum.Shipped]: [orderStatusEnum.Shipped],
        [orderStatusEnum.Cancelled]: [orderStatusEnum.Cancelled],
        [orderStatusEnum.Failed]: [orderStatusEnum.Failed]
      },
      payment: {
        [paymentStatusEnum.Pending]: [paymentStatusEnum.Pending, paymentStatusEnum.Approved, paymentStatusEnum.Rejected],
        [paymentStatusEnum.Approved]: [paymentStatusEnum.Approved],
        [paymentStatusEnum.Rejected]: [paymentStatusEnum.Rejected]
      }
    };

    if (validTransitions[type] && validTransitions[type][oldStatus]) {
      return validTransitions[type][oldStatus].includes(newStatus);
    }
    return false;
  }

  updateOrderHeader(): void {
    if (!this.orderHeader) return;

    const updatedOrderHeader: OrderHeader = {
      ...this.orderHeader,
      orderDate: new Date(this.orderHeader.orderDate),
      shippingDate: new Date(this.orderHeader.shippingDate),
      paymentDate: new Date(this.orderHeader.paymentDate),
      orderStatus: Number(this.orderHeader.orderStatus),  // Ensure the orderStatus is sent as a number
      paymentMethod: Number(this.orderHeader.paymentMethod),  // Ensure the paymentMethod is sent as a number
      paymentStatus: Number(this.orderHeader.paymentStatus),  // Ensure the paymentStatus is sent as a number
    };

    this.orderHeaderService.updateOrderHeader(updatedOrderHeader).subscribe(
      response => {
        this.updateSuccessMessage = 'Order updated successfully!';
        setTimeout(() => this.updateSuccessMessage = null, 3000);
      },
      error => {
        console.error('Error updating order header', error);
      }
    );
  }


  closeUpdateSuccessMessage(): void {
    this.updateSuccessMessage = null;
  }
}