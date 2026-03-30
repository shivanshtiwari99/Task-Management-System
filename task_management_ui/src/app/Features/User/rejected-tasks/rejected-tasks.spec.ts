import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RejectedTasks } from './rejected-tasks';

describe('RejectedTasks', () => {
  let component: RejectedTasks;
  let fixture: ComponentFixture<RejectedTasks>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RejectedTasks],
    }).compileComponents();

    fixture = TestBed.createComponent(RejectedTasks);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
