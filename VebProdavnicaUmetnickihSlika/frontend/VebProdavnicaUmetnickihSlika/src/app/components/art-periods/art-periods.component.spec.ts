import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ArtPeriodsComponent } from './art-periods.component';

describe('ArtPeriodsComponent', () => {
  let component: ArtPeriodsComponent;
  let fixture: ComponentFixture<ArtPeriodsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ArtPeriodsComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ArtPeriodsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
