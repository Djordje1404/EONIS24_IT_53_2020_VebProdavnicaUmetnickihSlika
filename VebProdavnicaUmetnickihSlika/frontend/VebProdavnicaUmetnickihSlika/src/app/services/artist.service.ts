import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ARTIST_URL } from '../app.constants';
import { Artist } from '../models/Artist';

@Injectable({
  providedIn: 'root'
})
export class ArtistService {

  constructor(private httpClient: HttpClient) { }

  public getAllArtists(): Observable<any>{
    return this.httpClient.get(ARTIST_URL);
  }

  public getArtist(artistId : string): Observable<any>{
    return this.httpClient.get(ARTIST_URL + "/" + artistId)
  }

  public addArtist(artist : Artist): Observable<any>{
    return this.httpClient.post(ARTIST_URL, artist);
  }

  public updateArtist(artist : Artist): Observable<any>{
    return this.httpClient.put(ARTIST_URL, artist);
  }

  public deleteArtist(artistId : string): Observable<any>{
    return this.httpClient.delete(ARTIST_URL + "/" + artistId)
  }

  public searchArtists(firstName?: string, lastName?: string, dateOfBirth?: Date): Observable<any> {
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

    return this.httpClient.get(`${ARTIST_URL}/search`, { params: params });
  }
}
