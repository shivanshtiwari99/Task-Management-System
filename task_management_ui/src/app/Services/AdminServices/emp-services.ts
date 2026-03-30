import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../Environment/environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class EmpService {

  private apiUrl = environment.apiUrl + 'Employee/';

  constructor(private http: HttpClient) {}

  // 🔹 Register Employee
  registerEmployee(data: any): Observable<any> {
    return this.http.post(this.apiUrl + 'register', data);
  }

  // 🔹 Get All Employees
  getEmployees(): Observable<any> {
    return this.http.get(this.apiUrl + 'list');
  }

  // 🔹 Update Employee
  updateEmployee(data: any): Observable<any> {
    return this.http.put(this.apiUrl + 'update', data);
  }

  // 🔹 Delete Employee
  deleteEmployee(id: number): Observable<any> {
    return this.http.delete(this.apiUrl + 'delete/' + id);
  }

}