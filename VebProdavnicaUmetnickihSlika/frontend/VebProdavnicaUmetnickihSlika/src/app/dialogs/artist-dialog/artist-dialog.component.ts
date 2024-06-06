import { Component, Inject } from '@angular/core';
import { Artist } from '../../models/Artist';
import { ArtistService } from '../../services/artist.service';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field'
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';

@Component({
  selector: 'app-artist-dialog',
  standalone: true,
  imports: [
    CommonModule, 
    MatDialogModule, 
    MatFormFieldModule, 
    MatInputModule, 
    FormsModule,
    MatDatepickerModule,
    MatNativeDateModule
  ],
  templateUrl: './artist-dialog.component.html',
  styleUrl: './artist-dialog.component.css'
})
export class ArtistDialogComponent {

  artist: Artist;
  action: string;

  constructor(
    public dialogRef: MatDialogRef<ArtistDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { action: string, id?: string },
    private artistService: ArtistService
  ) {
    this.action = data.action;

    if (this.action === 'edit' && data.id) {
      this.artistService.getArtist(data.id).subscribe((artist: Artist) => {
        this.artist = artist;
      });
    } else {
      this.artist = new Artist();
    }
  }

  onSave(): void {
    if (this.action === 'create') {
      this.artistService.addArtist(this.artist).subscribe(() => {
        this.dialogRef.close(true);
      });
    } else if (this.action === 'edit') {
      this.artistService.updateArtist(this.artist).subscribe(() => {
        this.dialogRef.close(true);
      });
    }
  }

  onDelete(): void {
    if (this.action === 'delete' && this.data.id) {
      this.artistService.deleteArtist(this.data.id).subscribe(() => {
        this.dialogRef.close(true);
      });
    }
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}
