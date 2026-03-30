import { Injectable } from '@angular/core';
import { environment } from '../../../Environment/environment';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class DashcountService {

  private apiUrl = environment.apiUrl + 'empCount/';
  constructor(private http:HttpClient){}

  getEmpIdFromToken(): number {
  const token = localStorage.getItem('token');
  if (!token) return 0;

  const payload = JSON.parse(atob(token.split('.')[1]));
  console.log(payload);
  return payload.Emp_ID; 
}

  empdashCount(empId: number): Observable<any> {
  return this.http.get(this.apiUrl + 'empdashcount?Emp_Id=' + empId);
}

}
