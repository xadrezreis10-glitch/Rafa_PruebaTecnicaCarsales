import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Episode {
  id: number;
  name: string;
  air_date: string;
  episode: string;
  characters: string[];
  url: string;
  created: string;
}

export interface EpisodeResponse {
  info: {
    count: number;
    pages: number;
    next: string | null;
    prev: string | null;
  };
  results: Episode[];
}

@Injectable({
  providedIn: 'root'
})
export class EpisodeServiceTsService {

  private baseUrl = 'http://localhost:33409/api/Episodes?page=1';

  constructor(private http: HttpClient) { }

  getEpisodes(): Observable<EpisodeResponse> {
    return this.http.get<EpisodeResponse>(this.baseUrl);
  }
}
