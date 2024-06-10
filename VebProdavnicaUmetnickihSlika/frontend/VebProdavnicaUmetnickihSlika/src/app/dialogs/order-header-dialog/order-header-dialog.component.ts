import { Component, Inject } from '@angular/core';
import { OrderHeader, orderStatusEnum, paymentMethodEnum, paymentStatusEnum  } from '../../models/OrderHeader';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { OrderHeaderService } from '../../services/order-header.service';
import { AdminService } from '../../services/admin.service';
import { CustomerService } from '../../services/customer.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';

@Component({
  selector: 'app-order-header-dialog',
  standalone: true,
  imports: [
    CommonModule, 
    MatDialogModule, 
    MatFormFieldModule, 
    MatInputModule, 
    FormsModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatSelectModule
  ],
  templateUrl: './order-header-dialog.component.html',
  styleUrl: './order-header-dialog.component.css'
})
export class OrderHeaderDialogComponent {
  orderHeader: OrderHeader;
  action: string;
  admins: any[] = [];
  customers: any[] = [];
  orderStatuses = Object.values(orderStatusEnum);
  paymentStatuses = Object.values(paymentStatusEnum);
  paymentMethods = Object.values(paymentMethodEnum);

  constructor(
    public dialogRef: MatDialogRef<OrderHeaderDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { action: string, id?: string },
    private adminService: AdminService,
    private customerService: CustomerService,
    private orderHeaderService: OrderHeaderService,
  ) {
    this.action = data.action;

    if (this.action === 'edit' && data.id) {
      this.orderHeaderService.getOrderHeader(data.id).subscribe((orderHeader: OrderHeader) => {
        this.orderHeader = orderHeader;
      });
    } else {
      this.orderHeader = new OrderHeader();
    }
  }

  ngOnInit(): void {
    this.loadAdmins();
    this.loadCustomers();
  }

  loadAdmins(): void {
    this.adminService.getAllAdmins().subscribe(data => {
      this.admins = data;
    });
  }

  loadCustomers(): void {
    this.customerService.getAllCustomers().subscribe(data => {
      this.customers = data;
    });
  }


  onSave(): void {
    if (this.action === 'create') {
      this.orderHeaderService.addOrderHeader(this.orderHeader).subscribe(() => {
        this.dialogRef.close(true);
      });
    } else if (this.action === 'edit') {
      this.orderHeaderService.updateOrderHeader(this.orderHeader).subscribe(() => {
        this.dialogRef.close(true);
      });
    }
  }

  onDelete(): void {
    if (this.action === 'delete' && this.data.id) {
      this.orderHeaderService.deleteOrderHeader(this.data.id).subscribe(() => {
        this.dialogRef.close(true);
      });
    }
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}