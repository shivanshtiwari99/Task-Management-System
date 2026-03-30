import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../Environment/environment';

@Injectable({
  providedIn: 'root'
})
export class TaskService {

  private apiUrl = environment.apiUrl + 'Task/';

  constructor(private http: HttpClient) {}

  // 🔹 Add Task
  addTask(data: any) {
    return this.http.post(this.apiUrl + 'add', data, {
      responseType: 'text'
    });
  }

  // 🔹 Update Task
  updateTask(data: any) {
    return this.http.put(this.apiUrl + 'update', data, {
      responseType: 'text'
    });
  }

  // 🔹 Get All Tasks
  getTasks() {
    return this.http.get<any[]>(this.apiUrl + 'list');
  }

  // 🔹 Get Task By ID
  getTaskById(id: number) {
    return this.http.get<any>(this.apiUrl + 'get/' + id);
  }

  // 🔹 Delete Task
  deleteTask(id: number) {
    return this.http.delete(this.apiUrl + 'delete/' + id, {
      responseType: 'text'
    });
  }
  updateTaskStatus(data: any) {
  return this.http.put<any>(this.apiUrl + 'ustatus', data);
  }
  addRejectedTask(data:any){
    return this.http.post<any>(this.apiUrl + 'addRejected', data);
  }
  // deleteRejectedTask(id:any){
  //   return this.http.delete<any>(this.apiUrl + 'deleteRejected',id);
  // }
  
}