import { Routes } from '@angular/router';
import { AdminsComponent } from './components/admins/admins.component';
import { ArtistsComponent } from './components/artists/artists.component';
import { HomeComponent } from './components/home/home.component';
import { AdminArtistsComponent } from './components/admin-artists/admin-artists.component';
import { ProductDetailComponent } from './components/product-detail/product-detail.component';
import { ProductComponent } from './components/product/product.component';
import { CartComponent } from './components/cart/cart.component';
import { ArtPeriodsComponent } from './components/art-periods/art-periods.component';
import { CoverTypesComponent } from './components/cover-types/cover-types.component';
import { AdminProductComponent } from './components/admin-product/admin-product.component';
import { CustomersComponent } from './components/customers/customers.component';

export const routes: Routes = [
    { path: '',         component: HomeComponent},
    { path: 'admins',    component: AdminsComponent},
    { path: 'artists',    component: ArtistsComponent},
    { path: 'admin-artists',    component: AdminArtistsComponent},
    { path: 'artPeriod',    component: ArtPeriodsComponent},
    { path: 'customers',    component: CustomersComponent},
    { path: 'coverType',    component: CoverTypesComponent},
    { path: 'cart', component: CartComponent },
    { path: 'products',    component: ProductComponent},
    { path: 'admin-products',    component: AdminProductComponent},
    { path: 'product-detail/:id', component: ProductDetailComponent },
];
