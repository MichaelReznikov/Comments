import { Component, OnInit, signal } from '@angular/core';


@Component({
  selector: 'app-root',
  standalone: false,
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App implements OnInit {
  ngOnInit() {
    
  }
  protected readonly title = signal('comments.client');
}
