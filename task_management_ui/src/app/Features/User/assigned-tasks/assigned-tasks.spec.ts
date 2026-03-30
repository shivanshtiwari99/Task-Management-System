import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AssignedTaskComponent } from './assigned-tasks';

describe('AssignedTasks', () => {
  let component: AssignedTaskComponent;
  let fixture: ComponentFixture<AssignedTaskComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AssignedTaskComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(AssignedTaskComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
