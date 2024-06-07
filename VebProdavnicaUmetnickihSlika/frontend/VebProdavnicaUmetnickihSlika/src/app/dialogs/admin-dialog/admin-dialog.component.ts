import { CommonModule } from '@angular/common';
import { Component, Inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { Admin, roleEnum } from '../../models/Admin';
import { AdminService } from '../../services/admin.service';
import { MatSelectModule } from '@angular/material/select';

@Component({
  selector: 'app-admin-dialog',
  standalone: true,
  imports: [
    CommonModule, 
    MatDialogModule, 
    MatFormFieldModule, 
    MatInputModule, 
    FormsModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatSelectModule
  ],
  templateUrl: './admin-dialog.component.html',
  styleUrl: './admin-dialog.component.css'
})
export class AdminDialogComponent implements OnInit {
  admin: Admin;
  action: string;
  roles = Object.keys(roleEnum).filter(key => isNaN(Number(key))); // Filter the role names

  constructor(
    public dialogRef: MatDialogRef<AdminDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { action: string, id?: string },
    private adminService: AdminService
  ) {
    this.action = data.action;

    if (this.action === 'edit' && data.id) {
      this.adminService.getAdmin(data.id).subscribe((admin: Admin) => {
        this.admin = admin;
        this.admin.role = roleEnum.Admin; // Ensure the role is set to Admin on edit
      });
    } else {
      this.admin = new Admin();
      this.admin.role = roleEnum.Admin; // Ensure the role is set to Admin on create
    }
  }

  ngOnInit(): void { }

  onSave(): void {
    if (this.action === 'create') {
      this.adminService.addAdmin(this.admin).subscribe(() => {
        this.dialogRef.close(true);
      });
    } else if (this.action === 'edit') {
      this.adminService.updateAdmin(this.admin).subscribe(() => {
        this.dialogRef.close(true);
      });
    }
  }

  onDelete(): void {
    if (this.action === 'delete' && this.data.id) {
      this.adminService.deleteAdmin(this.data.id).subscribe(() => {
        this.dialogRef.close(true);
      });
    }
  }

  onCancel(): void {
    this.dialogRef.close();
  }

  getRoleValue(roleName: string): roleEnum {
    return roleEnum[roleName as keyof typeof roleEnum];
  }
}