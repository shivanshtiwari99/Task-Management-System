import { TestBed } from '@angular/core/testing';

import { EmptaskService } from './emptask-service';

describe('EmptaskService', () => {
  let service: EmptaskService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(EmptaskService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
