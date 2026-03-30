import { TestBed } from '@angular/core/testing';

import { DashcountService } from './dashcount-service';

describe('DashcountService', () => {
  let service: DashcountService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(DashcountService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
