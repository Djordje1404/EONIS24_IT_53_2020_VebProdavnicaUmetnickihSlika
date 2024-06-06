import { Component } from '@angular/core';
import { Product } from '../../models/Product';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { ProductService } from '../../services/product.service';
import { NavbarComponent } from "../navbar/navbar.component";
import { ArtistService } from '../../services/artist.service';
import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { Artist } from '../../models/Artist';
import { FormsModule } from '@angular/forms';

@Component({
    selector: 'app-product-detail',
    standalone: true,
    templateUrl: './product-detail.component.html',
    styleUrl: './product-detail.component.css',
    imports: [CommonModule, HttpClientModule, RouterModule, NavbarComponent, FormsModule]
})
export class ProductDetailComponent {
  product: Product | undefined;
  artist: Artist[] = [];
  artistMap: { [key: string]: string } = {};
  quantity: number = 1;
  coverTypes: string[] = ['Wooden Frame', 'Metal Frame', 'Plastic Frame']; // Primer tipova rama
  selectedCoverType: string = '';

  constructor(
    private route: ActivatedRoute,
    private productService: ProductService,
    private artistService: ArtistService
  ) { }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id'); // Dobijanje ID-a kao string
    console.log('Product ID:', id); // Log za ID
    if (id) {
      this.productService.getProduct(id).subscribe(data => {
        this.product = data;
        this.loadArtists();
      }, error => {
        console.error('Error fetching product:', error);
      });
    }
  }

  loadArtists(): void {
    this.artistService.getAllArtists().subscribe(data => {
      data.forEach((artist: Artist) => {
        this.artistMap[artist.artistId] = `${artist.artistFirstName} ${artist.artistLastName}`;
      });
    }, error => {
      console.error('Error fetching artists:', error);
    });
  }

  getArtistName(artistId: string): string {
    return this.artistMap[artistId] || 'Unknown Artist';
  }

  addToCart(): void {
    if (this.quantity < 1) {
      alert('You must order at least 1 item.');
    } else if (this.quantity > (this.product?.quantityOnStock || 0)) {
      alert(`Cannot add ${this.quantity} items to the cart. Only ${this.product?.quantityOnStock} available in stock.`);
    } else if (!this.selectedCoverType) {
      alert('You must select a cover type.');
    } else if (this.product?.productId) {
      // Implement the logic to add the product to the cart with the specified quantity and cover type
      console.log(`Adding ${this.quantity} of ${this.product?.productName} with ${this.selectedCoverType} to the cart.`);

      // Update the product quantity on stock
      if (this.product) {
        this.product.quantityOnStock -= this.quantity;
      }

      // Optionally, you can send a request to the server to update the stock
      this.productService.updateProductStock(this.product.productId, this.product.quantityOnStock).subscribe(response => {
        console.log('Stock updated successfully');
      }, error => {
        console.error('Error updating stock:', error);
      });
    }
  }
}