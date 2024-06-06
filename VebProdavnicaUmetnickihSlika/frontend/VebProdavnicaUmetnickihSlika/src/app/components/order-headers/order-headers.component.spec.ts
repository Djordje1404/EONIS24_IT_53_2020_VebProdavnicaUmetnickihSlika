import { ComponentFixture, TestBed } from '@angular/core/testing';

import { OrderHeadersComponent } from './order-headers.component';

describe('OrderHeadersComponent', () => {
  let component: OrderHeadersComponent;
  let fixture: ComponentFixture<OrderHeadersComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OrderHeadersComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(OrderHeadersComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
