import { CommonModule } from '@angular/common';
import { Component, Inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { ArtPeriod } from '../../models/ArtPeriod';
import { ArtPeriodService } from '../../services/art-period.service';

@Component({
  selector: 'app-art-period-dialog',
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
  templateUrl: './art-period-dialog.component.html',
  styleUrl: './art-period-dialog.component.css'
})
export class ArtPeriodDialogComponent {

  artPeriod: ArtPeriod;
  action: string;

  constructor(
    public dialogRef: MatDialogRef<ArtPeriodDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { action: string, id?: string },
    private artPeriodService: ArtPeriodService
  ) {
    this.action = data.action;

    if (this.action === 'edit' && data.id) {
      this.artPeriodService.getArtPeriod(data.id).subscribe((artPeriod: ArtPeriod) => {
        this.artPeriod = artPeriod;
      });
    } else {
      this.artPeriod = new ArtPeriod();
    }
  }

  onSave(): void {
    if (this.action === 'create') {
      this.artPeriodService.addArtPeriod(this.artPeriod).subscribe(() => {
        this.dialogRef.close(true);
      });
    } else if (this.action === 'edit') {
      this.artPeriodService.updateArtPeriod(this.artPeriod).subscribe(() => {
        this.dialogRef.close(true);
      });
    }
  }

  onDelete(): void {
    if (this.action === 'delete' && this.data.id) {
      this.artPeriodService.deleteArtPeriod(this.data.id).subscribe(() => {
        this.dialogRef.close(true);
      });
    }
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}
