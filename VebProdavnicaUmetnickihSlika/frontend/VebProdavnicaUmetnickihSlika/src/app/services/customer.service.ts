import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { CUSTOMER_URL } from '../app.constants';
import { Observable } from 'rxjs';
import { Customer } from '../models/Customer';

@Injectable({
  providedIn: 'root'
})
export class CustomerService {

  constructor(private httpClient: HttpClient) { }

  public getAllCustomers(): Observable<any>{
    return this.httpClient.get(CUSTOMER_URL);
  }

  public getCustomer(customerId : string): Observable<any>{
    return this.httpClient.get(CUSTOMER_URL + "/" + customerId)
  }

  public addCustomer(customer : Customer): Observable<any>{
    return this.httpClient.post(CUSTOMER_URL, customer);
  }

  public updateCustomer(customer : Customer): Observable<any>{
    return this.httpClient.put(CUSTOMER_URL, customer);
  }

  public deleteCustomer(customerId : string): Observable<any>{
    return this.httpClient.delete(CUSTOMER_URL + "/" + customerId)
  }

  public searchCustomers(firstName?: string, lastName?: string, dateOfBirth?: Date): Observable<any> {
    let params = new HttpParams();
    if (firstName) {
      params = params.append('firstName', firstName);
    }
    if (lastName) {
      params = params.append('lastName', lastName);
    }
    if (dateOfBirth) {
      params = params.append('dateOfBirth', dateOfBirth.toISOString());
    }

    return this.httpClient.get(`${CUSTOMER_URL}/search`, { params: params });
  }

  userNameExists(userName: string): Observable<boolean> {
    return this.httpClient.get<boolean>(`${CUSTOMER_URL}/username-exists?userName=${userName}`);
  }

  emailExists(email: string): Observable<boolean> {
    return this.httpClient.get<boolean>(`${CUSTOMER_URL}/email-exists?email=${email}`);
  }
}
