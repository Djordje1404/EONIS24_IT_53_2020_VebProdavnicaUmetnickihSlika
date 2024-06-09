import { NgModule } from "@angular/core";
import { AppComponent } from "./app.component";
import { BrowserModule } from "@angular/platform-browser";
import { RouterModule } from "@angular/router";
import { HTTP_INTERCEPTORS, HttpClientModule } from "@angular/common/http";
import { routes } from "./app.routes";
import { NgbPagination } from "@ng-bootstrap/ng-bootstrap";
import { FormsModule } from "@angular/forms";
import { NgxPaginationModule } from "ngx-pagination";
import { BehaviorSubject } from "rxjs";
import { AuthInterceptor } from "./components/auth.interceptor";
import { StripeService } from "./services/stripe.service";
//import { MatDialogModule } from "@angular/material/dialog"

@NgModule({
    declarations: [
      
      // Dodajte ostale komponente ako ih imate
    ],
    imports: [
      HttpClientModule,
      BrowserModule,
      NgbPagination,
      //MatDialogModule,
      FormsModule,
      NgxPaginationModule,
      RouterModule.forRoot(routes), 
      // Dodajte ostale module ako ih koristite
    ],
    providers: [
      { provide: HTTP_INTERCEPTORS, useClass: AuthInterceptor, multi: true },
      StripeService
    ],
    bootstrap: []
  })
  export class AppModule { }