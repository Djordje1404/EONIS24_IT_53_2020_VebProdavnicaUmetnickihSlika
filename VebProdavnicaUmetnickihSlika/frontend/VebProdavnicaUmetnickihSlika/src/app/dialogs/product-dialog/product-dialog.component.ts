import { CommonModule } from '@angular/common';
import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { Product } from '../../models/Product';
import { ProductService } from '../../services/product.service';
import { ArtPeriodService } from '../../services/art-period.service';
import { ArtistService } from '../../services/artist.service';
import { CoverTypeService } from '../../services/cover-type.service';

@Component({
  selector: 'app-product-dialog',
  standalone: true,
  imports: [
    CommonModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatIconModule,
    MatSelectModule,
    FormsModule,
    ReactiveFormsModule
  ],
  templateUrl: './product-dialog.component.html',
  styleUrls: ['./product-dialog.component.css']
})
export class ProductDialogComponent implements OnInit {
  productForm: FormGroup;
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
    private artPeriodService: ArtPeriodService,
    private fb: FormBuilder
  ) {
    this.action = data.action;

    this.productForm = this.fb.group({
      productName: ['', Validators.required],
      description: ['', Validators.required],
      code: ['', Validators.required],
      listPrice: ['', [Validators.required, Validators.pattern('^[0-9]*$')]],
      price: ['', [Validators.required, Validators.pattern('^[0-9]*$')]],
      price5: ['', [Validators.required, Validators.pattern('^[0-9]*$')]],
      price10: ['', [Validators.required, Validators.pattern('^[0-9]*$')]],
      technique: ['', Validators.required],
      quantityOnStock: ['', [Validators.required, Validators.pattern('^[0-9]*$')]],
      imageUrl: ['', Validators.required],
      artPeriodId: ['', Validators.required],
      coverTypeId: ['', Validators.required],
      artistId: ['', Validators.required]
    });

    if (this.action === 'edit' && data.id) {
      this.productService.getProduct(data.id).subscribe((product: Product) => {
        this.productForm.patchValue(product);
      });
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
    if (this.productForm.invalid) return;

    const formValue = this.productForm.value;
    const product: Product = { ...formValue };

    if (this.action === 'create') {
      this.productService.addProduct(product).subscribe(() => {
        this.dialogRef.close(true);
      });
    } else if (this.action === 'edit') {
      if (this.data.id) {  // Ensure data.id is defined
        product.productId = this.data.id;
        this.productService.updateProduct(product).subscribe(() => {
          this.dialogRef.close(true);
        });
      }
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
