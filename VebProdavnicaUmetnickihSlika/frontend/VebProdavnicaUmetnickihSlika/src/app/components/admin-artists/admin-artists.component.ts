import { Component, NgModule } from '@angular/core';
import { Artist } from '../../models/Artist';
import { Subscription } from 'rxjs';
import { ArtistService } from '../../services/artist.service';
import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { RouterModule } from '@angular/router';
import { NavbarComponent } from '../navbar/navbar.component';
import { FormsModule } from '@angular/forms';
import { NgxPaginationModule } from 'ngx-pagination';
import { NgPipesModule} from 'ngx-pipes';
import { OrderByPipe } from '../../pipes/order-by.pipe';
import { ArtistDialogComponent } from '../../dialogs/artist-dialog/artist-dialog.component';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatFormField, MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button'
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker'

@Component({
  selector: 'app-admin-artists',
  standalone: true,
  imports: [
    CommonModule, 
    HttpClientModule, 
    RouterModule, 
    NavbarComponent, 
    NgxPaginationModule, 
    FormsModule, 
    NgPipesModule,
    OrderByPipe,
    MatDialogModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule

  ],
  templateUrl: './admin-artists.component.html',
  styleUrl: './admin-artists.component.css'
})
export class AdminArtistsComponent {
  artists: Artist[] = [];
  searchText: string = '';
  page: number = 1;
  pageSize: number = 3;
  sortField: string = 'artistFirstName';
  ascending: boolean = true;
  alertMessage: string | null = null;
  private subscription: Subscription = new Subscription();
  private isDialogOpen = false;

  constructor(private artistService: ArtistService, public dialog: MatDialog) { }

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

  ngOnDestroy(): void {
    this.subscription.unsubscribe();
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

  sort(field: string): void {
    if (this.sortField === field) {
      this.ascending = !this.ascending;
    } else {
      this.sortField = field;
      this.ascending = true;
    }
  }

  openCreateDialog(): void {
    if (this.isDialogOpen) {
      return;
    }

    this.isDialogOpen = true;
    const dialogRef = this.dialog.open(ArtistDialogComponent, {
      data: { action: 'create' },
      width: '400px',
      disableClose: true,
      hasBackdrop: true,
      position: { top: "-25%", left:"35%" }
    });

    dialogRef.afterClosed().subscribe(result => {
      this.isDialogOpen = false;
      if (result) {
        this.alertMessage = 'Successfully created artist.';
        this.loadArtists();
        this.autoCloseAlert();
      }
    });
  }

  openEditDialog(artistId: string): void {
    if (this.isDialogOpen) {
      return;
    }

    this.isDialogOpen = true;
    const dialogRef = this.dialog.open(ArtistDialogComponent, {
      data: { action: 'edit', id: artistId },
      width: '400px',
      disableClose: true,
      hasBackdrop: true,
      position: { top: "-25%", left:"35%" }
    });

    dialogRef.afterClosed().subscribe(result => {
      this.isDialogOpen = false;
      if (result) {
        this.alertMessage = 'Successfully updated artist.';
        this.loadArtists();
        this.autoCloseAlert();
      }
    });
  }

  openDeleteDialog(artistId: string): void {
    if (this.isDialogOpen) {
      return;
    }

    this.isDialogOpen = true;
    const dialogRef = this.dialog.open(ArtistDialogComponent, {
      data: { action: 'delete', id: artistId },
      width: '400px',
      disableClose: true,
      hasBackdrop: true,
      position: { top: "-25%", left:"35%" }
    });

    dialogRef.afterClosed().subscribe(result => {
      this.isDialogOpen = false
      if (result) {
        this.alertMessage = 'Successfully deleted artist.';
        this.loadArtists();
        this.autoCloseAlert();
      }
    });
  }

  closeAlert(): void {
    this.alertMessage = null;
  }

  autoCloseAlert(): void {
    setTimeout(() => this.closeAlert(), 3000); // 3 sekunde
  }
}
