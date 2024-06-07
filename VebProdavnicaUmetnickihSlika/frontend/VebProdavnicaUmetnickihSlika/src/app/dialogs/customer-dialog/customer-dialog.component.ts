import { CommonModule } from '@angular/common';
import { Component, Inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { Customer } from '../../models/Customer';
import { roleEnum } from '../../models/Admin';
import { CustomerService } from '../../services/customer.service';

@Component({
  selector: 'app-customer-dialog',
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
  templateUrl: './customer-dialog.component.html',
  styleUrl: './customer-dialog.component.css'
})
export class CustomerDialogComponent implements OnInit{
  customer: Customer;
  action: string;
  roles = Object.keys(roleEnum).filter(key => isNaN(Number(key))); // Filter the role names

  constructor(
    public dialogRef: MatDialogRef<CustomerDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { action: string, id?: string },
    private customerService: CustomerService
  ) {
    this.action = data.action;

    if (this.action === 'edit' && data.id) {
      this.customerService.getCustomer(data.id).subscribe((customer: Customer) => {
        this.customer = customer;
        this.customer.role = roleEnum.Customer; // Ensure the role is set to Customer on edit
      });
    } else {
      this.customer = new Customer();
      this.customer.role = roleEnum.Customer; // Ensure the role is set to Customer on create
    }
  }

  ngOnInit(): void { }

  onSave(): void {
    if (this.action === 'create') {
      this.customerService.addCustomer(this.customer).subscribe(() => {
        this.dialogRef.close(true);
      });
    } else if (this.action === 'edit') {
      this.customerService.updateCustomer(this.customer).subscribe(() => {
        this.dialogRef.close(true);
      });
    }
  }

  onDelete(): void {
    if (this.action === 'delete' && this.data.id) {
      this.customerService.deleteCustomer(this.data.id).subscribe(() => {
        this.dialogRef.close(true);
      });
    }
  }

  onCancel(): void {
    this.dialogRef.close();
  }

  getRoleValue(roleName: string): roleEnum {
    return roleEnum[roleName as keyof typeof roleEnum];
  }
}
