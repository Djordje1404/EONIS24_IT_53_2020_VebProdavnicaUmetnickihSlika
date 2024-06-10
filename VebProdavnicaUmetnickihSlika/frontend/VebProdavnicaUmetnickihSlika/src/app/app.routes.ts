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
import { LoginComponent } from './components/login/login.component';
import { AuthGuard } from './components/auth.guard';
import { RegisterComponent } from './components/register/register.component';
import { OrderSummaryComponent } from './components/order-summary/order-summary.component';
import { StripePaymentComponent } from './components/stripe-payment/stripe-payment.component';
import { OrderHeadersComponent } from './components/order-headers/order-headers.component';
import { OrderDetailsComponent } from './components/order-details/order-details.component';
import { EditOrderComponent } from './components/edit-order/edit-order.component';

export const routes: Routes = [
    { path: '',         component: HomeComponent},
    { path: 'admins',    component: AdminsComponent, canActivate: [AuthGuard]},
    { path: 'artists',    component: ArtistsComponent},
    { path: 'admin-artists',    component: AdminArtistsComponent, canActivate: [AuthGuard]},
    { path: 'artPeriod',    component: ArtPeriodsComponent, canActivate: [AuthGuard]},
    { path: 'customers',    component: CustomersComponent, canActivate: [AuthGuard]},
    { path: 'coverType',    component: CoverTypesComponent, canActivate: [AuthGuard]},
    { path: 'cart', component: CartComponent, canActivate: [AuthGuard] },
    { path: 'order-summary', component: OrderSummaryComponent },
    { path: 'products',    component: ProductComponent},
    { path: 'admin-products',    component: AdminProductComponent, canActivate: [AuthGuard]},
    { path: 'product-detail/:id', component: ProductDetailComponent },
    { path: 'login', component: LoginComponent },
    { path: 'register', component: RegisterComponent },
    { path: 'stripe-payment', component: StripePaymentComponent },
    { path: 'orderHeader', component: OrderHeadersComponent, canActivate: [AuthGuard] },
    { path: 'orderDetails', component: OrderDetailsComponent },
    { path: 'edit-order', component: EditOrderComponent, canActivate: [AuthGuard] },
    { path: 'edit-order/:id', component: EditOrderComponent, canActivate: [AuthGuard]}


];
