
import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { EpisodesComponent } from './components/episodes/episodes.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, EpisodesComponent],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css'] // 👈 también aquí hay un pequeño error
})
export class AppComponent {
  title = 'rick-morty-frontend';
}
