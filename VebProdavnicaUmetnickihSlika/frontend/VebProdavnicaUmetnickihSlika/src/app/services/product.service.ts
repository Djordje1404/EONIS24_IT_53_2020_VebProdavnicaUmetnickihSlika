import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { PRODUCT_URL } from '../app.constants';
import { Product } from '../models/Product';

@Injectable({
  providedIn: 'root'
})
export class ProductService {

  constructor(private httpClient: HttpClient) { }

  public getAllProducts(): Observable<any>{
    return this.httpClient.get(PRODUCT_URL);
  }

  public getProduct(productId : string): Observable<any>{
    return this.httpClient.get(PRODUCT_URL + "/" + productId)
  }

  public addProduct(product : Product): Observable<any>{
    return this.httpClient.post(PRODUCT_URL, product);
  }

  public updateProduct(product : Product): Observable<any>{
    return this.httpClient.put(PRODUCT_URL, product);
  }

  public deleteProduct(productId : string): Observable<any>{
    return this.httpClient.delete(PRODUCT_URL + "/" + productId)
  }

  public updateProductStock(productId: string, newStock: number): Observable<any> {
    return this.httpClient.put(`${PRODUCT_URL}/${productId}/stock`, { quantityOnStock: newStock });
  }
  
}
