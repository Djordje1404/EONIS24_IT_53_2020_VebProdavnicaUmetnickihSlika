import { CommonModule } from '@angular/common';
import { Component, Inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { Product } from '../../models/Product';
import { ProductService } from '../../services/product.service';
import { ArtPeriodService } from '../../services/art-period.service';
import { ArtistService } from '../../services/artist.service';
import { CoverTypeService } from '../../services/cover-type.service';
import { MatSelectModule } from '@angular/material/select'

@Component({
  selector: 'app-product-dialog',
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
  templateUrl: './product-dialog.component.html',
  styleUrl: './product-dialog.component.css'
})
export class ProductDialogComponent {
  product: Product;
  action: string;
  artists: any[] = [];
  coverTypes: any[] = [];
  artPeriods: any[] = [];

  constructor(
    public dialogRef: MatDialogRef<ProductDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { action: string, id?: string },
    private productService: ProductService,
    private artistService: ArtistService,
    private coverTypeService: CoverTypeService,
    private artPeriodService: ArtPeriodService
  ) {
    this.action = data.action;

    if (this.action === 'edit' && data.id) {
      this.productService.getProduct(data.id).subscribe((product: Product) => {
        this.product = product;
      });
    } else {
      this.product = new Product();
    }
  }

  ngOnInit(): void {
    this.loadArtists();
    this.loadCoverTypes();
    this.loadArtPeriods();
  }

  loadArtists(): void {
    this.artistService.getAllArtists().subscribe(data => {
      this.artists = data;
    });
  }

  loadCoverTypes(): void {
    this.coverTypeService.getAllCoverTypes().subscribe(data => {
      this.coverTypes = data;
    });
  }

  loadArtPeriods(): void {
    this.artPeriodService.getAllArtPeriods().subscribe(data => {
      this.artPeriods = data;
    });
  }

  onSave(): void {
    if (this.action === 'create') {
      this.productService.addProduct(this.product).subscribe(() => {
        this.dialogRef.close(true);
      });
    } else if (this.action === 'edit') {
      this.productService.updateProduct(this.product).subscribe(() => {
        this.dialogRef.close(true);
      });
    }
  }

  onDelete(): void {
    if (this.action === 'delete' && this.data.id) {
      this.productService.deleteProduct(this.data.id).subscribe(() => {
        this.dialogRef.close(true);
      });
    }
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}