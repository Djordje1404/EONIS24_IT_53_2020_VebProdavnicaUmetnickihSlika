import { Injectable } from '@angular/core';
import { COVERTYPE_URL } from '../app.constants';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CoverType } from '../models/CoverType';

@Injectable({
  providedIn: 'root'
})
export class CoverTypeService {

  constructor(private httpClient: HttpClient) { }

  public getAllCoverTypes(): Observable<any>{
    return this.httpClient.get(COVERTYPE_URL);
  }

  public getCoverType(coverTypeId : string): Observable<any>{
    return this.httpClient.get(COVERTYPE_URL + "/" + coverTypeId)
  }

  public addCoverType(coverType : CoverType): Observable<any>{
    return this.httpClient.post(COVERTYPE_URL, coverType);
  }

  public updateCoverType(coverType : CoverType): Observable<any>{
    return this.httpClient.put(COVERTYPE_URL, coverType);
  }

  public deleteCoverType(coverTypeId : string): Observable<any>{
    return this.httpClient.delete(COVERTYPE_URL + "/" + coverTypeId)
  }

  public searchCoverTypes(firstName?: string, lastName?: string, dateOfBirth?: Date): Observable<any> {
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

    return this.httpClient.get(`${COVERTYPE_URL}/search`, { params: params });
  }
}

