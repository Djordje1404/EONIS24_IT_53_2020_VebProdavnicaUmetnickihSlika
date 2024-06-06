import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { Component } from '@angular/core';
import { MatDialogModule } from '@angular/material/dialog';
import { RouterModule } from '@angular/router';
import { Subscription } from 'rxjs';
import { Product } from '../../models/Product';
import { NavbarComponent } from '../navbar/navbar.component';
import { ProductService } from '../../services/product.service';
import { ArtistService } from '../../services/artist.service';
import { Artist } from '../../models/Artist';

@Component({
  selector: 'app-product',
  standalone: true,
  imports: [CommonModule, HttpClientModule, RouterModule, NavbarComponent, MatDialogModule],
  templateUrl: './product.component.html',
  styleUrl: './product.component.css'
})
export class ProductComponent {
  products: Product[] = [];
  artists: Artist[] = [];
  artistMap: { [key: string]: string } = {};
  private subscription: Subscription = new Subscription();

  constructor(private productService: ProductService, private artistService: ArtistService) { }

  ngOnInit(): void {
    this.loadProducts();
    this.loadArtists();
  }

  loadProducts(): void {
    this.subscription.add(
      this.productService.getAllProducts().subscribe(products => {
        this.products = products;
      })
    );
  }

  loadArtists(): void {
    this.artistService.getAllArtists().subscribe(artists => {
      this.artists = artists;
      this.mapArtists();
    });
  }

  mapArtists(): void {
    if (this.products.length > 0 && this.artists.length > 0) {
      this.products.forEach(product => {
        const artist = this.artists.find(a => a.artistId === product.artistId);
        if (artist) {
          this.artistMap[product.artistId] = `${artist.artistFirstName} ${artist.artistLastName}`;
        }
      });
    }
  }

  getArtistName(artistId: string): string {
    return this.artistMap[artistId] || 'Unknown Artist';
  }

  ngOnChanges(): void {
    this.loadProducts();
  }

  ngOnDestroy(): void{
    this.subscription.unsubscribe;
  }
}
