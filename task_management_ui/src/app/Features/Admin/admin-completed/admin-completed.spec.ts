import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AdminCompleted } from './admin-completed';

describe('AdminCompleted', () => {
  let component: AdminCompleted;
  let fixture: ComponentFixture<AdminCompleted>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminCompleted],
    }).compileComponents();

    fixture = TestBed.createComponent(AdminCompleted);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
