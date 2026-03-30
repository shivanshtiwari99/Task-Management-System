import { Component } from '@angular/core';
import { RouterOutlet, RouterLink, Router } from '@angular/router';
import { AuthService } from '../../Services/AuthServices/authservices';

@Component({
  selector: 'app-admin-layout',
  imports: [RouterLink, RouterOutlet],
  templateUrl: './admin-layout.html',
  styleUrl: './admin-layout.css',
})
export class AdminLayout {

  constructor(private auth: AuthService, private router: Router) {}

  logout(){
    this.auth.logout();
    this.router.navigate(['/login']); 
  }
}