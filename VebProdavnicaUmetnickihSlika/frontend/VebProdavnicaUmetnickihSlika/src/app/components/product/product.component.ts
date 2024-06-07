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
import { CoverType } from '../../models/CoverType';
import { CoverTypeService } from '../../services/cover-type.service';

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
  coverTypes: CoverType[] = [];
  artistMap: { [key: string]: string } = {};
  coverTypeMap: { [key: string]: string } = {};
  private subscription: Subscription = new Subscription();

  constructor(private productService: ProductService, private artistService: ArtistService, private coverTypesService: CoverTypeService) { }

  ngOnInit(): void {
    this.loadProducts();
    this.loadArtists();
    this.loadCoverTypes();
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

  loadCoverTypes(): void {
    this.coverTypesService.getAllCoverTypes().subscribe(coverTypes => {
      this.coverTypes = coverTypes;
      this.mapCoverTypes();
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

  mapCoverTypes(): void {
    if (this.products.length > 0 && this.coverTypes.length > 0) {
      this.products.forEach(product => {
        const coverType = this.coverTypes.find(a => a.coverTypeId === product.coverTypeId);
        if (coverType) {
          this.coverTypeMap[product.coverTypeId] = `${coverType.name}`;
        }
      });
    }
  }

  getArtistName(artistId: string): string {
    return this.artistMap[artistId] || 'Unknown Artist';
  }

  getCoverTypeName(coverTypeId: string): string {
    return this.coverTypeMap[coverTypeId] || 'Unknown CoverType';
  }

  ngOnChanges(): void {
    this.loadProducts();
  }

  ngOnDestroy(): void{
    this.subscription.unsubscribe;
  }
}
