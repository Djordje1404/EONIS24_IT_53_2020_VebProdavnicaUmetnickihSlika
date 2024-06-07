import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ArtPeriodDialogComponent } from './art-period-dialog.component';

describe('ArtPeriodDialogComponent', () => {
  let component: ArtPeriodDialogComponent;
  let fixture: ComponentFixture<ArtPeriodDialogComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ArtPeriodDialogComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ArtPeriodDialogComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
