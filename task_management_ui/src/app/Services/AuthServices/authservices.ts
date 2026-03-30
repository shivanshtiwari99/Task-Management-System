import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../Environment/environment';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private baseUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  login(data:any){
    return this.http.post(`${this.baseUrl}Auth/Login`, data);
  }

  saveToken(token:string){
    localStorage.setItem('token', token);
  }

  saveRole(role:string){
    localStorage.setItem('role', role);
  }

  getRole(){
    return localStorage.getItem('role');
  }
  logout(){
  localStorage.removeItem('token');
  localStorage.removeItem('role');
  }
}