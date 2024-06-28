import { CommonModule } from '@angular/common';
import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { ArtPeriod } from '../../models/ArtPeriod';
import { ArtPeriodService } from '../../services/art-period.service';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-art-period-dialog',
  standalone: true,
  imports: [
    CommonModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatIconModule,
    FormsModule,
    ReactiveFormsModule
  ],
  templateUrl: './art-period-dialog.component.html',
  styleUrls: ['./art-period-dialog.component.css']
})
export class ArtPeriodDialogComponent implements OnInit {
  artPeriodForm: FormGroup;
  action: string;
  artPeriodId: string | undefined;

  constructor(
    public dialogRef: MatDialogRef<ArtPeriodDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { action: string, id?: string },
    private artPeriodService: ArtPeriodService,
    private fb: FormBuilder
  ) {
    this.action = data.action;
    this.artPeriodId = data.id;
    console.log('Constructor - artPeriodId:', this.artPeriodId); // Log initial ID

    this.artPeriodForm = this.fb.group({
      artPeriodName: ['', Validators.required],
      startDate: ['', Validators.required],
      endDate: ['', Validators.required]
    });

    if (this.action === 'edit' && data.id) {
      this.artPeriodService.getArtPeriod(data.id).subscribe((artPeriod: ArtPeriod) => {
        this.artPeriodId = artPeriod.artPeriodId; // Ensure artPeriodId is set
        console.log('Edit action - artPeriodId:', this.artPeriodId); // Log ID after fetching from service
        this.artPeriodForm.patchValue({
          artPeriodName: artPeriod.artPeriodName,
          startDate: this.formatDate(artPeriod.startDate),
          endDate: this.formatDate(artPeriod.endDate)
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
    if (this.artPeriodForm.invalid) return;

    const formValue = this.artPeriodForm.value;
    const artPeriod: ArtPeriod = {
      ...formValue,
      artPeriodId: this.artPeriodId,
      startDate: new Date(formValue.startDate).toISOString(),
      endDate: new Date(formValue.endDate).toISOString()
    };

    console.log('onSave - artPeriod:', artPeriod); // Log artPeriod object before save

    if (this.action === 'create') {
      this.artPeriodService.addArtPeriod(artPeriod).subscribe(() => {
        this.dialogRef.close(true);
      });
    } else if (this.action === 'edit') {
      this.artPeriodService.updateArtPeriod(artPeriod).subscribe(() => {
        this.dialogRef.close(true);
      });
    }
  }

  onDelete(): void {
    console.log('onDelete - artPeriodId:', this.artPeriodId); // Log ID before delete
    if (this.action === 'delete' && this.artPeriodId) {
      this.artPeriodService.deleteArtPeriod(this.artPeriodId).subscribe(() => {
        this.dialogRef.close(true);
      });
    }
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}
