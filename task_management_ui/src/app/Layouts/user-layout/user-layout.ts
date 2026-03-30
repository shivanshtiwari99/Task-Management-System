import { Component } from '@angular/core';
import { RouterOutlet, RouterLink, Router } from '@angular/router';
import { AuthService } from '../../Services/AuthServices/authservices';

@Component({
  selector: 'app-user-layout',
  imports: [RouterOutlet, RouterLink],
  templateUrl: './user-layout.html',
  styleUrl: './user-layout.css',
})
export class UserLayout {

  constructor(private auth: AuthService, private router: Router) {}

  logout(){
    this.auth.logout(); // 🔥 token remove
    this.router.navigate(['/login']); // 🔥 redirect
  }
}