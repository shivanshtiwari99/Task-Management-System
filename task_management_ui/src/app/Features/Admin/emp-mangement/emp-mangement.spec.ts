import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EmpMangement } from './emp-mangement';

describe('EmpMangement', () => {
  let component: EmpMangement;
  let fixture: ComponentFixture<EmpMangement>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EmpMangement],
    }).compileComponents();

    fixture = TestBed.createComponent(EmpMangement);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
