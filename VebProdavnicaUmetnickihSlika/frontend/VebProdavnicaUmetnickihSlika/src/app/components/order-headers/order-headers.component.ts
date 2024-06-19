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
import { OrderDetailService } from '../../services/order-detail.service';
import { AdminService } from '../../services/admin.service';
import { CustomerService } from '../../services/customer.service';
import { OrderHeaderDialogComponent } from '../../dialogs/order-header-dialog/order-header-dialog.component';
import { EnumToStringPipe } from '../../pipes/enum-to-string.pipe';
import { AuthService } from '../../services/auth.service';
import { Admin } from '../../models/Admin';
import { Customer } from '../../models/Customer';

@Component({
    selector: 'app-order-headers',
    standalone: true,
    templateUrl: './order-headers.component.html',
    styleUrls: ['./order-headers.component.css'],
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
    userRole: string = '';

    constructor(
        private orderHeaderService: OrderHeaderService,
        private adminService: AdminService,
        private customerService: CustomerService,
        private router: Router,
        public dialog: MatDialog,
        private authService: AuthService
    ) { }

    ngOnInit(): void {
      this.authService.getCurrentUser().subscribe(user => {
        this.userRole = user.role;
        if (this.userRole === 'Admin') {
          this.loadOrderHeaders();
        } else if (this.userRole === 'Customer') {
          console.log('Customer ID:', user.customerId);
          this.loadCustomerOrderHeaders(user.customerId);
        }
      });
    
      this.loadCustomers();
      this.loadAdmins();
    }
    
    loadCustomerOrderHeaders(customerId: string): void {
      console.log('Loading orders for customer ID:', customerId);
      this.subscription.add(
        this.orderHeaderService.getOrderHeadersByCustomerId(customerId).subscribe(orderHeaders => {
          console.log('Customer Order Headers:', orderHeaders);
          this.orderHeaders = orderHeaders;
          this.mapCustomers();
          this.mapAdmins();
        })
      );
    }
    
    

    loadOrderHeaders(): void {
        this.subscription.add(
            this.orderHeaderService.getAllOrderHeaders().subscribe(orderHeaders => {
                this.orderHeaders = orderHeaders;
                this.mapCustomers();
                this.mapAdmins();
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

    mapAdmins(): void {
        this.orderHeaders.forEach(orderHeader => {
            const admin = this.admins.find(a => a.adminId === orderHeader.adminId);
            if (admin) {
                this.adminMap[orderHeader.adminId] = `${admin.firstName} ${admin.lastName}`;
            }
        });
    }

    mapCustomers(): void {
        this.orderHeaders.forEach(orderHeader => {
            const customer = this.customers.find(c => c.customerId === orderHeader.customerId);
            if (customer) {
                this.customerMap[orderHeader.customerId] = `${customer.firstName} ${customer.lastName}`;
            }
        });
    }

    ngOnDestroy(): void {
        this.subscription.unsubscribe();
    }

    filteredOrderHeaders(): OrderHeader[] {
        return this.orderHeaders.filter(order => {
            const customerName = this.customerMap[order.customerId]?.toLowerCase() || '';
            const adminName = this.adminMap[order.adminId]?.toLowerCase() || '';
            const searchTextLower = this.searchText.toLowerCase();

            return customerName.includes(searchTextLower) || adminName.includes(searchTextLower);
        });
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
            position: { top: "-25%", left: "35%" }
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
