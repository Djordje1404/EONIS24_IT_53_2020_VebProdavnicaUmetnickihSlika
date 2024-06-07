import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ARTPERIOD_URL } from '../app.constants';
import { ArtPeriod } from '../models/ArtPeriod';

@Injectable({
  providedIn: 'root'
})
export class ArtPeriodService {

  constructor(private httpClient: HttpClient) { }

  public getAllArtPeriods(): Observable<any>{
    return this.httpClient.get(ARTPERIOD_URL);
  }

  public getArtPeriod(artPeriodId : string): Observable<any>{
    return this.httpClient.get(ARTPERIOD_URL + "/" + artPeriodId)
  }

  public addArtPeriod(artPeriod : ArtPeriod): Observable<any>{
    return this.httpClient.post(ARTPERIOD_URL, artPeriod);
  }

  public updateArtPeriod(artPeriod : ArtPeriod): Observable<any>{
    return this.httpClient.put(ARTPERIOD_URL, artPeriod);
  }

  public deleteArtPeriod(artPeriodId : string): Observable<any>{
    return this.httpClient.delete(ARTPERIOD_URL + "/" + artPeriodId)
  }

  public searchArtPeriods(firstName?: string, lastName?: string, dateOfBirth?: Date): Observable<any> {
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

    return this.httpClient.get(`${ARTPERIOD_URL}/search`, { params: params });
  }
}
