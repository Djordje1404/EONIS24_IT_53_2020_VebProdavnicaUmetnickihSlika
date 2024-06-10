import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { NavbarComponent } from '../navbar/navbar.component';
import { HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { Router, RouterModule } from '@angular/router';
import { NgxPaginationModule } from 'ngx-pagination';
import { NgPipesModule } from 'ngx-pipes';
import { OrderByPipe } from '../../pipes/order-by.pipe';
import { OrderHeader } from '../../models/OrderHeader';
import { Subscription } from 'rxjs';
import { OrderHeaderService } from '../../services/order-header.service';
import { OrderDetail } from '../../models/OrderDetail';
import { Admin } from '../../models/Admin';
import { Customer } from '../../models/Customer';
import { OrderDetailService } from '../../services/order-detail.service';
import { AdminService } from '../../services/admin.service';
import { CustomerService } from '../../services/customer.service';
import { OrderHeaderDialogComponent } from '../../dialogs/order-header-dialog/order-header-dialog.component';
import { EnumToStringPipe } from '../../pipes/enum-to-string.pipe';


@Component({
    selector: 'app-order-headers',
    standalone: true,
    templateUrl: './order-headers.component.html',
    styleUrl: './order-headers.component.css',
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
        MatNativeDateModule,
        EnumToStringPipe
    ]
})
export class OrderHeadersComponent {
  orderHeaders: OrderHeader[] = [];
  admins: Admin[] = [];
  customers: Customer[] = [];
  searchText: string = '';
  page: number = 1;
  pageSize: number = 3;
  sortField: string = 'orderId';
  ascending: boolean = true;
  alertMessage: string | null = null;
  private subscription: Subscription = new Subscription();
  private isDialogOpen = false;
  orderDetailMap: { [key: string]: string } = {};
  adminMap: { [key: string]: string } = {};
  customerMap: { [key: string]: string } = {};

  constructor(
    private orderHeaderService: OrderHeaderService,
    private adminService: AdminService,
    private customerService: CustomerService,
    private router: Router,
    public dialog: MatDialog
  
  ) { }

  ngOnInit(): void {
    this.loadOrderHeaders();
    // this.loadOrderDetails();
    this.loadCustomers();
    this.loadAdmins();
  }

  loadOrderHeaders(): void {
    this.subscription.add(
      this.orderHeaderService.getAllOrderHeaders().subscribe(orderHeaders => {
        this.orderHeaders = orderHeaders;
      })
    );
  }

  loadAdmins(): void {
    this.adminService.getAllAdmins().subscribe(admins => {
      this.admins = admins;
      this.mapAdmins();
    });
  }

  loadCustomers(): void {
    this.customerService.getAllCustomers().subscribe(customers => {
      this.customers = customers;
      this.mapCustomers();
    });
  }

  // loadOrderDetails(): void {
  //   this.orderDetailService.getAllOrderDetails().subscribe(orderDetails => {
  //     this.orderDetails = orderDetails;
  //     this.mapOrderDetails();
  //   });
  // }

  mapAdmins(): void {
    if (this.orderHeaders.length > 0 && this.admins.length > 0) {
      this.orderHeaders.forEach(orderHeader => {
        const admin = this.admins.find(a => a.adminId === orderHeader.adminId);
        if (admin) {
          this.adminMap[orderHeader.adminId] = `${admin.firstName} ${admin.lastName}`;
        }
      });
    }
  }
  
  mapCustomers(): void {
    if (this.orderHeaders.length > 0 && this.customers.length > 0) {
      this.orderHeaders.forEach(orderHeader => {
        const customer = this.customers.find(a => a.customerId === orderHeader.customerId);
        if (customer) {
          this.customerMap[orderHeader.customerId] = `${customer.firstName} ${customer.lastName}`;
        }
      });
    }
  }

  // mapOrderDetails(): void {
  //   if (this.orderHeaders.length > 0 && this.orderDetails.length > 0) {
  //     this.orderHeaders.forEach(orderHeader => {
  //       const orderDetail = this.orderDetails.find(a => a.orderDetailId === orderHeader.orderDetailId);
  //       if (customer) {
  //         this.customerMap[orderHeader.adminId] = `${customer.firstName} ${customer.lastName}`;
  //       }
  //     });
  //   }
  // }

  ngOnChanges(): void {
    this.loadOrderHeaders();
  }

  ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  searchOrderHeaders(firstName?: string, lastName?: string, dateOfBirth?: Date): void {
    this.orderHeaderService.searchOrderHeaders(firstName, lastName, dateOfBirth).subscribe(
      (data: OrderHeader[]) => {
        this.orderHeaders = data;
      },
      error => {
        console.error('Error fetching orderHeaders', error);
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
    const dialogRef = this.dialog.open(OrderHeaderDialogComponent, {
      data: { action: 'create' },
      width: '400px',
      disableClose: true,
      hasBackdrop: true,
      position: { top: "-25%", left:"35%" }
    });

    dialogRef.afterClosed().subscribe(result => {
      this.isDialogOpen = false;
      if (result) {
        this.alertMessage = 'Successfully created order.';
        this.loadOrderHeaders();
        this.autoCloseAlert();
      }
    });
  }

  openEditOrder(orderId: string): void {
    this.router.navigate(['/edit-order', orderId]);
  }

  closeAlert(): void {
    this.alertMessage = null;
  }

  autoCloseAlert(): void {
    setTimeout(() => this.closeAlert(), 3000); // 3 sekunde
  }
}
