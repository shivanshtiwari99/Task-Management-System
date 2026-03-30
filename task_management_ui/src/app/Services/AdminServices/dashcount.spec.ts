import { TestBed } from '@angular/core/testing';

import { Dashcount } from './dashcount';

describe('Dashcount', () => {
  let service: Dashcount;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(Dashcount);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
