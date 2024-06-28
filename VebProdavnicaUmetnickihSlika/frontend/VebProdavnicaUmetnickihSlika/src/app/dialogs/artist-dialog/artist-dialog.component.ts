import { Component, Inject, OnInit } from '@angular/core';
import { Artist } from '../../models/Artist';
import { ArtistService } from '../../services/artist.service';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-artist-dialog',
  standalone: true,
  imports: [
    CommonModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatIconModule,
    FormsModule,
    ReactiveFormsModule,
    MatDatepickerModule,
    MatNativeDateModule
  ],
  templateUrl: './artist-dialog.component.html',
  styleUrls: ['./artist-dialog.component.css']
})
export class ArtistDialogComponent implements OnInit {
  artistForm: FormGroup;
  action: string;
  artistId: string | undefined;

  constructor(
    public dialogRef: MatDialogRef<ArtistDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { action: string, id?: string },
    private artistService: ArtistService,
    private fb: FormBuilder
  ) {
    this.action = data.action;
    this.artistId = data.id;

    this.artistForm = this.fb.group({
      artistFirstName: ['', Validators.required],
      artistLastName: ['', Validators.required],
      dateOfBirth: ['', Validators.required],
      desc: ['', Validators.required],
      imageUrl: ['', Validators.required]
    });

    if (this.action === 'edit' && data.id) {
      this.artistService.getArtist(data.id).subscribe((artist: Artist) => {
        this.artistId = artist.artistId;
        this.artistForm.patchValue({
          artistFirstName: artist.artistFirstName,
          artistLastName: artist.artistLastName,
          dateOfBirth: this.formatDate(artist.dateOfBirth),
          desc: artist.desc,
          imageUrl: artist.imageUrl
        });
      });
    }
  }

  ngOnInit(): void {}

  formatDate(date: Date): string {
    const d = new Date(date);
    let month = '' + (d.getMonth() + 1);
    let day = '' + d.getDate();
    const year = d.getFullYear();

    if (month.length < 2) month = '0' + month;
    if (day.length < 2) day = '0' + day;

    return [year, month, day].join('-');
  }

  onSave(): void {
    if (this.artistForm.invalid) return;

    const formValue = this.artistForm.value;
    const artist: Artist = {
      ...formValue,
      artistId: this.artistId,
      dateOfBirth: new Date(formValue.dateOfBirth).toISOString()
    };

    if (this.action === 'create') {
      this.artistService.addArtist(artist).subscribe(() => {
        this.dialogRef.close(true);
      });
    } else if (this.action === 'edit') {
      this.artistService.updateArtist(artist).subscribe(() => {
        this.dialogRef.close(true);
      });
    }
  }

  onDelete(): void {
    if (this.action === 'delete' && this.artistId) {
      this.artistService.deleteArtist(this.artistId).subscribe(() => {
        this.dialogRef.close(true);
      });
    }
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}
