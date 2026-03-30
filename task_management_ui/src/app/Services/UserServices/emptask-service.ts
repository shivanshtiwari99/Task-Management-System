import { Injectable } from '@angular/core';
import { environment } from '../../../Environment/environment';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class EmptaskService {

  private apiUrl = environment.apiUrl + 'empTask/';

  constructor(private http: HttpClient) {}

  getEmpIdFromToken(): number {
    const token = localStorage.getItem('token');
    if (!token) return 0;

    const payload = JSON.parse(atob(token.split('.')[1]));
    return payload.Emp_ID;
  }

  getAllTasks(empId: number): Observable<any> {
    return this.http.get(this.apiUrl + 'empassigned?Emp_Id=' + empId);
  }

  getPendingTasks(empId: number): Observable<any> {
    return this.http.get(this.apiUrl + 'emppending?Emp_Id=' + empId);
  }

  getCompletedTasks(empId: number): Observable<any> {
    return this.http.get(this.apiUrl + 'empcompleted?Emp_Id=' + empId);
  }

  updateComment(data: any): Observable<any> {
  return this.http.put(this.apiUrl + 'comment', data);
  }
  getRejectedTask(T_EMP_ID:any){
    return this.http.get<any>(this.apiUrl + 'rejected',T_EMP_ID);
  }

}