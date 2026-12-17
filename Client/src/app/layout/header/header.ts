import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-header',
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './header.html',
  styleUrl: './header.scss',
})
export class Header {
  protected readonly links = [
    { path: '/deliveries/new', label: 'Register delivery' },
    { path: '/returns/new', label: 'Register return' },
    { path: '/rentals', label: 'Find rental' },
  ];
}
