import { Component } from '@angular/core';
import { AuthService } from '../../../Services/AuthServices/authservices';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-login',
  standalone: true,
  imports:[FormsModule],
  templateUrl: './login.html',
  styleUrls: ['./login.css']
})
export class LoginComponent {

  loginData = {
    email: '',
    password: ''
  };

  constructor(private auth:AuthService, private router:Router){}

  login(){

    // 🔥 Loader start
    Swal.fire({
      title: 'Checking Credentials...',
      text: 'Please wait',
      allowOutsideClick: false,
      didOpen: () => {
        Swal.showLoading();
      }
    });

    this.auth.login(this.loginData).subscribe((res:any)=>{

      this.auth.saveToken(res.token);
      this.auth.saveRole(res.role);

      // ✅ success alert
      Swal.fire({
        icon: 'success',
        title: 'Login Successful',
        didClose : () =>{
          if(res.role === 'admin'){
          this.router.navigate(['/admin']);
        } else {
          this.router.navigate(['/emp']);
        }
        }
      });
    },err=>{
      Swal.fire({
        icon: 'error',
        title: 'Invalid Credentials',
        text: 'Please check email & password'
      });
    })
  }
}