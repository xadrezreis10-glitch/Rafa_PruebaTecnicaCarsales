import { Component, OnChanges, OnInit, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AsyncPipe, NgFor } from '@angular/common';
import { EpisodeServiceTsService, Episode } from '../../services/episode.service.ts.service';

@Component({
  selector: 'app-episodes',
  standalone: true,
  imports: [CommonModule, NgFor, AsyncPipe],
  templateUrl: './episodes.component.html',
  styleUrls: ['./episodes.component.css']
})
export class EpisodesComponent implements OnInit {

  episodes: Episode[] = [];
  loading: boolean = false;
  error: string | null = null;

  constructor(private episodeService: EpisodeServiceTsService) {}

  ngOnInit(): void {
    this.fetchEpisodes();
  }


  fetchEpisodes(): void {
    this.loading = true;
    this.error = null;

    this.episodeService.getEpisodes().subscribe({
      next: (data) => {
        this.episodes = data.results; // ✅ usar results
        this.loading = false;
      },
      error: (err) => {
        console.error(err);
        this.error = 'No se pudieron cargar los episodios';
        this.loading = false;
      }
    });
  }
}
