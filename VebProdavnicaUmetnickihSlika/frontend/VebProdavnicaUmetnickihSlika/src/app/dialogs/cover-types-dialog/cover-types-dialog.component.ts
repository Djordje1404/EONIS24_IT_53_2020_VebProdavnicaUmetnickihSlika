import { Component, Inject } from '@angular/core';
import { CoverType } from '../../models/CoverType';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { CoverTypeService } from '../../services/cover-type.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';

@Component({
  selector: 'app-cover-types-dialog',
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
  templateUrl: './cover-types-dialog.component.html',
  styleUrl: './cover-types-dialog.component.css'
})
export class CoverTypesDialogComponent {
  coverType: CoverType;
  action: string;

  constructor(
    public dialogRef: MatDialogRef<CoverTypesDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { action: string, id?: string },
    private coverTypeService: CoverTypeService
  ) {
    this.action = data.action;

    if (this.action === 'edit' && data.id) {
      this.coverTypeService.getCoverType(data.id).subscribe((coverType: CoverType) => {
        this.coverType = coverType;
      });
    } else {
      this.coverType = new CoverType();
    }
  }

  onSave(): void {
    if (this.action === 'create') {
      this.coverTypeService.addCoverType(this.coverType).subscribe(() => {
        this.dialogRef.close(true);
      });
    } else if (this.action === 'edit') {
      this.coverTypeService.updateCoverType(this.coverType).subscribe(() => {
        this.dialogRef.close(true);
      });
    }
  }

  onDelete(): void {
    if (this.action === 'delete' && this.data.id) {
      this.coverTypeService.deleteCoverType(this.data.id).subscribe(() => {
        this.dialogRef.close(true);
      });
    }
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}
