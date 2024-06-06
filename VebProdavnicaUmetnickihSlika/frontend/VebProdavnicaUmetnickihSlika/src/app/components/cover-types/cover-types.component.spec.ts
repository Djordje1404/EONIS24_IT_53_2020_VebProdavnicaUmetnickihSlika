import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CoverTypesComponent } from './cover-types.component';

describe('CoverTypesComponent', () => {
  let component: CoverTypesComponent;
  let fixture: ComponentFixture<CoverTypesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CoverTypesComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(CoverTypesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
