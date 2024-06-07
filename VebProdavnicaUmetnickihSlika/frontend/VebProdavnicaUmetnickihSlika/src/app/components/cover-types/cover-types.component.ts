import { Component } from '@angular/core';
import { CoverType } from '../../models/CoverType';
import { Subscription } from 'rxjs';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { CoverTypeService } from '../../services/cover-type.service';
import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { RouterModule } from '@angular/router';
import { NgxPaginationModule } from 'ngx-pagination';
import { NgPipesModule } from 'ngx-pipes';
import { NavbarComponent } from '../navbar/navbar.component';
import { OrderByPipe } from '../../pipes/order-by.pipe';
import { CoverTypesDialogComponent } from '../../dialogs/cover-types-dialog/cover-types-dialog.component';

@Component({
  selector: 'app-cover-types',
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
  templateUrl: './cover-types.component.html',
  styleUrl: './cover-types.component.css'
})
export class CoverTypesComponent {
  coverTypes: CoverType[] = [];
  searchText: string = '';
  page: number = 1;
  pageSize: number = 3;
  sortField: string = 'name';
  ascending: boolean = true;
  alertMessage: string | null = null;
  private subscription: Subscription = new Subscription();
  private isDialogOpen = false;

  constructor(private coverTypeService: CoverTypeService, public dialog: MatDialog) { }

  ngOnInit(): void {
    this.loadCoverTypes();
  }

  loadCoverTypes(): void {
    this.subscription.add(
      this.coverTypeService.getAllCoverTypes().subscribe(coverTypes => {
        this.coverTypes = coverTypes;
        console.log('Cover types loaded: ', coverTypes);
      },
      error => {
        console.error('Error fetching cover types:', error); // Logovanje greške
      }
    )
  );
}

  ngOnChanges(): void {
    this.loadCoverTypes();
  }

  ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  searchCoverTypes(firstName?: string, lastName?: string, dateOfBirth?: Date): void {
    this.coverTypeService.searchCoverTypes(firstName, lastName, dateOfBirth).subscribe(
      (data: CoverType[]) => {
        this.coverTypes = data;
      },
      error => {
        console.error('Error fetching coverTypes', error);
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
    const dialogRef = this.dialog.open(CoverTypesDialogComponent, {
      data: { action: 'create' },
      width: '400px',
      disableClose: true,
      hasBackdrop: true,
      position: { top: "-25%", left:"35%" }
    });

    dialogRef.afterClosed().subscribe(result => {
      this.isDialogOpen = false;
      if (result) {
        this.alertMessage = 'Successfully created coverType.';
        this.loadCoverTypes();
        this.autoCloseAlert();
      }
    });
  }

  openEditDialog(coverTypeId: string): void {
    if (this.isDialogOpen) {
      return;
    }

    this.isDialogOpen = true;
    const dialogRef = this.dialog.open(CoverTypesDialogComponent, {
      data: { action: 'edit', id: coverTypeId },
      width: '400px',
      disableClose: true,
      hasBackdrop: true,
      position: { top: "-25%", left:"35%" }
    });

    dialogRef.afterClosed().subscribe(result => {
      this.isDialogOpen = false;
      if (result) {
        this.alertMessage = 'Successfully updated coverType.';
        this.loadCoverTypes();
        this.autoCloseAlert();
      }
    });
  }

  openDeleteDialog(coverTypeId: string): void {
    if (this.isDialogOpen) {
      return;
    }

    this.isDialogOpen = true;
    const dialogRef = this.dialog.open(CoverTypesDialogComponent, {
      data: { action: 'delete', id: coverTypeId },
      width: '400px',
      disableClose: true,
      hasBackdrop: true,
      position: { top: "-25%", left:"35%" }
    });

    dialogRef.afterClosed().subscribe(result => {
      this.isDialogOpen = false
      if (result) {
        this.alertMessage = 'Successfully deleted coverType.';
        this.loadCoverTypes();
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