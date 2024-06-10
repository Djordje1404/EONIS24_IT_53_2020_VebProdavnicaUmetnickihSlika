import { ComponentFixture, TestBed } from '@angular/core/testing';

import { OrderHeaderDialogComponent } from './order-header-dialog.component';

describe('OrderHeaderDialogComponent', () => {
  let component: OrderHeaderDialogComponent;
  let fixture: ComponentFixture<OrderHeaderDialogComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OrderHeaderDialogComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(OrderHeaderDialogComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
