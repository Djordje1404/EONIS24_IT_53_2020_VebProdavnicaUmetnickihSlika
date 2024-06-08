import { Component, OnInit } from '@angular/core';
import { Product } from '../../models/Product';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ProductService } from '../../services/product.service';
import { NavbarComponent } from "../navbar/navbar.component";
import { ArtistService } from '../../services/artist.service';
import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { Artist } from '../../models/Artist';
import { FormsModule } from '@angular/forms';
import { CartService } from '../../services/cart.service';
import { OrderDetail } from '../../models/OrderDetail';
import { CoverTypeService } from '../../services/cover-type.service';
import { CoverType } from '../../models/CoverType';
import { ArtPeriodService } from '../../services/art-period.service';
import { ArtPeriod } from '../../models/ArtPeriod';
import { AuthService } from '../../services/auth.service';

@Component({
    selector: 'app-product-detail',
    standalone: true,
    templateUrl: './product-detail.component.html',
    styleUrl: './product-detail.component.css',
    imports: [CommonModule, HttpClientModule, RouterModule, NavbarComponent, FormsModule]
})
export class ProductDetailComponent implements OnInit {
  product: Product | undefined;
  artist: Artist[] = [];
  artistMap: { [key: string]: string } = {};
  quantity: number = 1;
  coverTypeMap: { [key: string]: string } = {};
  artPeriodMap: { [key: string]: string } = {};

  constructor(
    private route: ActivatedRoute,
    private productService: ProductService,
    private artistService: ArtistService,
    private coverTypeService: CoverTypeService,
    private artPeriodService: ArtPeriodService,
    private cartService: CartService,
    private authService: AuthService,
    private router: Router
  ) { }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id'); // Dobijanje ID-a kao string
    console.log('Product ID:', id); // Log za ID
    if (id) {
      this.productService.getProduct(id).subscribe(data => {
        this.product = data;
        this.loadArtists();
        this.loadCoverTypes();
        this.loadArtPeriods();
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

  loadCoverTypes(): void {
      this.coverTypeService.getAllCoverTypes().subscribe(data => {
      data.forEach((coverType: CoverType) => {
        this.coverTypeMap[coverType.coverTypeId] = coverType.name;
      });
    }, error => {
      console.error('Error fetching cover types:', error);
    });
  }

  loadArtPeriods(): void {
      this.artPeriodService.getAllArtPeriods().subscribe(data => {
      data.forEach((artPeriod: ArtPeriod) => {
        this.artPeriodMap[artPeriod.artPeriodId] = artPeriod.artPeriodName;
      });
    }, error => {
      console.error('Error fetching cover types:', error);
    });
  }

  getArtistName(artistId: string): string {
    return this.artistMap[artistId] || 'Unknown Artist';
  }

  getCoverTypeName(coverTypeId: string): string {
    return this.coverTypeMap[coverTypeId] || 'Unknown CoverType';
  }

  getArtPeriodName(artPeriodId: string): string {
    return this.artPeriodMap[artPeriodId] || 'Unknown ArtPeriod';
  }

  addToCart(): void {
    if (!this.authService.isLoggedIn()) {
      this.authService.setRedirectUrl(this.router.url); // Sačuvaj trenutni URL
      this.router.navigate(['/login']); // Preusmeri na login stranicu
    } else {
      if (this.quantity < 1) {
        alert('You must order at least 1 item.');
      } else if (this.quantity > (this.product?.quantityOnStock || 0)) {
        alert(`Cannot add ${this.quantity} items to the cart. Only ${this.product?.quantityOnStock} available in stock.`);
      } else if (this.product?.productId) {
        const orderDetail: OrderDetail = {
          orderDetailId: `${new Date().getTime()}`, // Generišite jedinstveni ID
          quantity: this.quantity,
          productId: this.product.productId,
          orderId: '', // Možete dodati logiku za postavljanje ID-a porudžbine ako je potrebno
          price: this.product.price,
          price5: this.product.price5,
          price10: this.product.price10
        };

        this.cartService.addToCart(orderDetail);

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
}