import { Component } from '@angular/core';
import { Admin } from '../../models/Admin';
import { Subscription } from 'rxjs';
import { AdminService } from '../../services/admin.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-admins',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './admins.component.html',
  styleUrl: './admins.component.css'
})
export class AdminsComponent {
  admins: Admin[] = [];
  private subscription: Subscription = new Subscription();

  constructor(private adminService: AdminService) { }

  ngOnInit(): void {
    this.loadAdmins();
  }

  loadAdmins(): void {
    this.subscription.add(
      this.adminService.getAllAdmins().subscribe(admins => {
        this.admins = admins;
      })
    );
  }

  ngOnChanges(): void {
    this.loadAdmins();
  }

  ngOnDestroy(): void{
    this.subscription.unsubscribe;
  }
}
