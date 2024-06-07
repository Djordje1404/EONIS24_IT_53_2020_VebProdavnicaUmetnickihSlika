import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { RouterModule } from '@angular/router';
import { NgxPaginationModule } from 'ngx-pagination';
import { NgPipesModule } from 'ngx-pipes';
import { NavbarComponent } from '../navbar/navbar.component';
import { OrderByPipe } from '../../pipes/order-by.pipe';
import { Customer } from '../../models/Customer';
import { Subscription } from 'rxjs';
import { CustomerService } from '../../services/customer.service';
import { CustomerDialogComponent } from '../../dialogs/customer-dialog/customer-dialog.component';

@Component({
  selector: 'app-customers',
  standalone: true,
  imports: [
    CommonModule, 
    HttpClientModule, 
    RouterModule, 
    NavbarComponent, 
    NgxPaginationModule, 
    FormsModule, 
    NgPipesModule,
    OrderByPipe,
    MatDialogModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule

  ],
  templateUrl: './customers.component.html',
  styleUrl: './customers.component.css'
})
export class CustomersComponent {
  customers: Customer[] = [];
  searchText: string = '';
  page: number = 1;
  pageSize: number = 3;
  sortField: string = 'FirstName';
  ascending: boolean = true;
  alertMessage: string | null = null;
  private subscription: Subscription = new Subscription();
  private isDialogOpen = false;

  constructor(private customerService: CustomerService, public dialog: MatDialog) { }

  ngOnInit(): void {
    this.loadCustomers();
  }

  loadCustomers(): void {
    this.subscription.add(
      this.customerService.getAllCustomers().subscribe(customers => {
        this.customers = customers;
      })
    );
  }

  ngOnChanges(): void {
    this.loadCustomers();
  }

  ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  searchCustomers(firstName?: string, lastName?: string, dateOfBirth?: Date): void {
    this.customerService.searchCustomers(firstName, lastName, dateOfBirth).subscribe(
      (data: Customer[]) => {
        this.customers = data;
      },
      error => {
        console.error('Error fetching customers', error);
      }
    );
  }

  sort(field: string): void {
    if (this.sortField === field) {
      this.ascending = !this.ascending;
    } else {
      this.sortField = field;
      this.ascending = true;
    }
  }

  openCreateDialog(): void {
    if (this.isDialogOpen) {
      return;
    }

    this.isDialogOpen = true;
    const dialogRef = this.dialog.open(CustomerDialogComponent, {
      data: { action: 'create' },
      width: '400px',
      disableClose: true,
      hasBackdrop: true,
      position: { top: "-25%", left:"35%" }
    });

    dialogRef.afterClosed().subscribe(result => {
      this.isDialogOpen = false;
      if (result) {
        this.alertMessage = 'Successfully created customer.';
        this.loadCustomers();
        this.autoCloseAlert();
      }
    });
  }

  openEditDialog(customerId: string): void {
    if (this.isDialogOpen) {
      return;
    }

    this.isDialogOpen = true;
    const dialogRef = this.dialog.open(CustomerDialogComponent, {
      data: { action: 'edit', id: customerId },
      width: '400px',
      disableClose: true,
      hasBackdrop: true,
      position: { top: "-25%", left:"35%" }
    });

    dialogRef.afterClosed().subscribe(result => {
      this.isDialogOpen = false;
      if (result) {
        this.alertMessage = 'Successfully updated customer.';
        this.loadCustomers();
        this.autoCloseAlert();
      }
    });
  }

  openDeleteDialog(customerId: string): void {
    if (this.isDialogOpen) {
      return;
    }

    this.isDialogOpen = true;
    const dialogRef = this.dialog.open(CustomerDialogComponent, {
      data: { action: 'delete', id: customerId },
      width: '400px',
      disableClose: true,
      hasBackdrop: true,
      position: { top: "-25%", left:"35%" }
    });

    dialogRef.afterClosed().subscribe(result => {
      this.isDialogOpen = false
      if (result) {
        this.alertMessage = 'Successfully deleted customer.';
        this.loadCustomers();
        this.autoCloseAlert();
      }
    });
  }

  closeAlert(): void {
    this.alertMessage = null;
  }

  autoCloseAlert(): void {
    setTimeout(() => this.closeAlert(), 3000); // 3 sekunde
  }
}
