import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { Subscription } from 'rxjs';
import { ArtistService } from '../../services/artist.service';
import { Artist } from '../../models/Artist';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { RouterModule } from '@angular/router';
import { NavbarComponent } from "../navbar/navbar.component";
import { ArtistDialogComponent } from '../../dialogs/artist-dialog/artist-dialog.component';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';

@Component({
    selector: 'app-artists',
    standalone: true,
    templateUrl: './artists.component.html',
    styleUrl: './artists.component.css',
    imports: [CommonModule, HttpClientModule, RouterModule, NavbarComponent, MatDialogModule]
})
export class ArtistsComponent {
  artists: Artist[] = [];
  private subscription: Subscription = new Subscription();

  constructor(private artistService: ArtistService, public dialog: MatDialog, private http: HttpClient) { }

  

  ngOnInit(): void {
     this.loadArtists();
   }

  loadArtists(): void {
    this.subscription.add(
      this.artistService.getAllArtists().subscribe(artists => {
        this.artists = artists;
      })
    );
  }

  ngOnChanges(): void {
    this.loadArtists();
  }

  ngOnDestroy(): void{
    this.subscription.unsubscribe;
  }

  searchArtists(firstName?: string, lastName?: string, dateOfBirth?: Date): void {
    this.artistService.searchArtists(firstName, lastName, dateOfBirth).subscribe(
      (data: Artist[]) => {
        this.artists = data;
      },
      error => {
        console.error('Error fetching artists', error);
      }
    );
  }

  // openCreateDialog(): void {
  //   const dialogRef = this.dialog.open(ArtistDialogComponent, {
  //     data: { action: 'create' }
  //   });

  //   dialogRef.afterClosed().subscribe(result => {
  //     if (result) {
  //       this.loadArtists();
  //     }
  //   });
  // }

  // openEditDialog(artistId: string): void {
  //   const dialogRef = this.dialog.open(ArtistDialogComponent, {
  //     data: { action: 'edit', id: artistId }
  //   });

  //   dialogRef.afterClosed().subscribe(result => {
  //     if (result) {
  //       this.loadArtists();
  //     }
  //   });
  // }

  // openDeleteDialog(artistId: string): void {
  //   const dialogRef = this.dialog.open(ArtistDialogComponent, {
  //     data: { action: 'delete', id: artistId }
  //   });

  //   dialogRef.afterClosed().subscribe(result => {
  //     if (result) {
  //       this.loadArtists();
  //     }
  //   });
  // }
}
