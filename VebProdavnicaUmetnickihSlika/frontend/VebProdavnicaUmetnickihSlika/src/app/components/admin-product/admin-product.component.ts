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
import { Product } from '../../models/Product';
import { Subscription } from 'rxjs';
import { ProductService } from '../../services/product.service';
import { ProductDialogComponent } from '../../dialogs/product-dialog/product-dialog.component';

@Component({
  selector: 'app-admin-product',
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
  templateUrl: './admin-product.component.html',
  styleUrl: './admin-product.component.css'
})
export class AdminProductComponent {
  products: Product[] = [];
  searchText: string = '';
  page: number = 1;
  pageSize: number = 3;
  sortField: string = 'productName';
  ascending: boolean = true;
  alertMessage: string | null = null;
  private subscription: Subscription = new Subscription();
  private isDialogOpen = false;

  constructor(private productService: ProductService, public dialog: MatDialog) { }

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.subscription.add(
      this.productService.getAllProducts().subscribe(products => {
        this.products = products;
      })
    );
  }

  ngOnChanges(): void {
    this.loadProducts();
  }

  ngOnDestroy(): void {
    this.subscription.unsubscribe();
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
    const dialogRef = this.dialog.open(ProductDialogComponent, {
      data: { action: 'create' },
      width: '400px',
      disableClose: true,
      hasBackdrop: true,
      position: { top: "-25%", left:"35%" }
    });

    dialogRef.afterClosed().subscribe(result => {
      this.isDialogOpen = false;
      if (result) {
        this.alertMessage = 'Successfully created product.';
        this.loadProducts();
        this.autoCloseAlert();
      }
    });
  }

  openEditDialog(productId: string): void {
    if (this.isDialogOpen) {
      return;
    }

    this.isDialogOpen = true;
    const dialogRef = this.dialog.open(ProductDialogComponent, {
      data: { action: 'edit', id: productId },
      width: '400px',
      disableClose: true,
      hasBackdrop: true,
      position: { top: "-25%", left:"35%" }
    });

    dialogRef.afterClosed().subscribe(result => {
      this.isDialogOpen = false;
      if (result) {
        this.alertMessage = 'Successfully updated product.';
        this.loadProducts();
        this.autoCloseAlert();
      }
    });
  }

  openDeleteDialog(productId: string): void {
    if (this.isDialogOpen) {
      return;
    }

    this.isDialogOpen = true;
    const dialogRef = this.dialog.open(ProductDialogComponent, {
      data: { action: 'delete', id: productId },
      width: '400px',
      disableClose: true,
      hasBackdrop: true,
      position: { top: "-25%", left:"35%" }
    });

    dialogRef.afterClosed().subscribe(result => {
      this.isDialogOpen = false
      if (result) {
        this.alertMessage = 'Successfully deleted product.';
        this.loadProducts();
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
