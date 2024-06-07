import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CoverTypesDialogComponent } from './cover-types-dialog.component';

describe('CoverTypesDialogComponent', () => {
  let component: CoverTypesDialogComponent;
  let fixture: ComponentFixture<CoverTypesDialogComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CoverTypesDialogComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(CoverTypesDialogComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
