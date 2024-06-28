import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ADMIN_URL } from '../app.constants';
import { Admin } from '../models/Admin';

@Injectable({
  providedIn: 'root'
})
export class AdminService {

  constructor(private httpClient: HttpClient) { }

  public getAllAdmins(): Observable<any>{
    return this.httpClient.get(ADMIN_URL);
  }

  public getAdmin(adminId : string): Observable<any>{
    return this.httpClient.get(ADMIN_URL + "/" + adminId)
  }

  public addAdmin(admin : Admin): Observable<any>{
    console.log('Adding Admin:', admin);
    return this.httpClient.post(ADMIN_URL, admin);
  }

  public updateAdmin(admin : Admin): Observable<any>{
    console.log('Updating Admin:', admin);
    return this.httpClient.put(ADMIN_URL, admin);
  }

  public deleteAdmin(adminId : string): Observable<any>{
    return this.httpClient.delete(ADMIN_URL + "/" + adminId)
  }

  public searchAdmins(firstName?: string, lastName?: string, dateOfBirth?: Date): Observable<any> {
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

    return this.httpClient.get(`${ADMIN_URL}/search`, { params: params });
  }

  userNameExists(userName: string): Observable<boolean> {
    return this.httpClient.get<boolean>(`${ADMIN_URL}/username-exists?userName=${userName}`);
  }

  emailExists(email: string): Observable<boolean> {
    return this.httpClient.get<boolean>(`${ADMIN_URL}/email-exists?email=${email}`);
  }
}

