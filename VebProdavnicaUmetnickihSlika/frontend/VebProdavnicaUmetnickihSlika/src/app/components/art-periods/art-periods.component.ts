import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { RouterModule } from '@angular/router';
import { NgxPaginationModule } from 'ngx-pagination';
import { NgPipesModule } from 'ngx-pipes';
import { NavbarComponent } from '../navbar/navbar.component';
import { OrderByPipe } from '../../pipes/order-by.pipe';
import { Subscription } from 'rxjs';
import { ArtPeriod } from '../../models/ArtPeriod';
import { ArtPeriodService } from '../../services/art-period.service';
import { ArtPeriodDialogComponent } from '../../dialogs/art-period-dialog/art-period-dialog.component';

@Component({
  selector: 'app-art-periods',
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
  templateUrl: './art-periods.component.html',
  styleUrl: './art-periods.component.css'
})
export class ArtPeriodsComponent {
  artPeriods: ArtPeriod[] = [];
  searchText: string = '';
  page: number = 1;
  pageSize: number = 3;
  sortField: string = 'artPeriodFirstName';
  ascending: boolean = true;
  alertMessage: string | null = null;
  private subscription: Subscription = new Subscription();
  private isDialogOpen = false;

  constructor(private artPeriodService: ArtPeriodService, public dialog: MatDialog) { }

  ngOnInit(): void {
    this.loadArtPeriods();
  }

  loadArtPeriods(): void {
    this.subscription.add(
      this.artPeriodService.getAllArtPeriods().subscribe(artPeriods => {
        this.artPeriods = artPeriods;
      })
    );
  }

  ngOnChanges(): void {
    this.loadArtPeriods();
  }

  ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  searchArtPeriods(firstName?: string, lastName?: string, dateOfBirth?: Date): void {
    this.artPeriodService.searchArtPeriods(firstName, lastName, dateOfBirth).subscribe(
      (data: ArtPeriod[]) => {
        this.artPeriods = data;
      },
      error => {
        console.error('Error fetching artPeriods', error);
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
    const dialogRef = this.dialog.open(ArtPeriodDialogComponent, {
      data: { action: 'create' },
      width: '400px',
      disableClose: true,
      hasBackdrop: true,
      position: { top: "-25%", left:"35%" }
    });

    dialogRef.afterClosed().subscribe(result => {
      this.isDialogOpen = false;
      if (result) {
        this.alertMessage = 'Successfully created artPeriod.';
        this.loadArtPeriods();
        this.autoCloseAlert();
      }
    });
  }

  openEditDialog(artPeriodId: string): void {
    if (this.isDialogOpen) {
      return;
    }

    this.isDialogOpen = true;
    const dialogRef = this.dialog.open(ArtPeriodDialogComponent, {
      data: { action: 'edit', id: artPeriodId },
      width: '400px',
      disableClose: true,
      hasBackdrop: true,
      position: { top: "-25%", left:"35%" }
    });

    dialogRef.afterClosed().subscribe(result => {
      this.isDialogOpen = false;
      if (result) {
        this.alertMessage = 'Successfully updated artPeriod.';
        this.loadArtPeriods();
        this.autoCloseAlert();
      }
    });
  }

  openDeleteDialog(artPeriodId: string): void {
    if (this.isDialogOpen) {
      return;
    }

    this.isDialogOpen = true;
    const dialogRef = this.dialog.open(ArtPeriodDialogComponent, {
      data: { action: 'delete', id: artPeriodId },
      width: '400px',
      disableClose: true,
      hasBackdrop: true,
      position: { top: "-25%", left:"35%" }
    });

    dialogRef.afterClosed().subscribe(result => {
      this.isDialogOpen = false
      if (result) {
        this.alertMessage = 'Successfully deleted artPeriod.';
        this.loadArtPeriods();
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