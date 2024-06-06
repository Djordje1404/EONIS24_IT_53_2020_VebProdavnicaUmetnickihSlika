import { Routes } from '@angular/router';
import { AdminsComponent } from './components/admins/admins.component';
import { ArtistsComponent } from './components/artists/artists.component';
import { HomeComponent } from './components/home/home.component';
import { AdminArtistsComponent } from './components/admin-artists/admin-artists.component';
import { ProductDetailComponent } from './components/product-detail/product-detail.component';
import { ProductComponent } from './components/product/product.component';

export const routes: Routes = [
    { path: '',         component: HomeComponent},
    { path: 'admins',    component: AdminsComponent},
    { path: 'artists',    component: ArtistsComponent},
    { path: 'admin-artists',    component: AdminArtistsComponent},
    { path: 'products',    component: ProductComponent},
    { path: 'product-detail/:id', component: ProductDetailComponent },
];
