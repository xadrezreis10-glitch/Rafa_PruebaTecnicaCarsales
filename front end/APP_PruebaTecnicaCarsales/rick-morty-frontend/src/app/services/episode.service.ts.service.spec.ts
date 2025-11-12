import { TestBed } from '@angular/core/testing';

import { EpisodeServiceTsService } from './episode.service.ts.service';

describe('EpisodeServiceTsService', () => {
  let service: EpisodeServiceTsService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(EpisodeServiceTsService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
