import { CommonModule } from '@angular/common';
import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { CoverType } from '../../models/CoverType';
import { CoverTypeService } from '../../services/cover-type.service';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-cover-types-dialog',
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
  templateUrl: './cover-types-dialog.component.html',
  styleUrls: ['./cover-types-dialog.component.css']
})
export class CoverTypesDialogComponent implements OnInit {
  coverTypeForm: FormGroup;
  action: string;
  coverTypeId: string | undefined;

  constructor(
    public dialogRef: MatDialogRef<CoverTypesDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { action: string, id?: string },
    private coverTypeService: CoverTypeService,
    private fb: FormBuilder
  ) {
    this.action = data.action;
    this.coverTypeId = data.id;

    this.coverTypeForm = this.fb.group({
      name: ['', Validators.required],
      description: ['', Validators.required]
    });

    if (this.action === 'edit' && data.id) {
      this.coverTypeService.getCoverType(data.id).subscribe((coverType: CoverType) => {
        this.coverTypeId = coverType.coverTypeId;
        this.coverTypeForm.patchValue({
          name: coverType.name,
          description: coverType.description
        });
      });
    }
  }

  ngOnInit(): void {}

  onSave(): void {
    if (this.coverTypeForm.invalid) return;

    const formValue = this.coverTypeForm.value;
    const coverType: CoverType = {
      ...formValue,
      coverTypeId: this.coverTypeId
    };

    if (this.action === 'create') {
      this.coverTypeService.addCoverType(coverType).subscribe(() => {
        this.dialogRef.close(true);
      });
    } else if (this.action === 'edit') {
      this.coverTypeService.updateCoverType(coverType).subscribe(() => {
        this.dialogRef.close(true);
      });
    }
  }

  onDelete(): void {
    if (this.action === 'delete' && this.coverTypeId) {
      this.coverTypeService.deleteCoverType(this.coverTypeId).subscribe(() => {
        this.dialogRef.close(true);
      });
    }
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}
