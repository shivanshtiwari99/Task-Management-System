import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../Environment/environment';

@Injectable({
  providedIn: 'root'
})
export class ProjectService {

  private apiUrl = environment.apiUrl + 'Project/';

  constructor(private http: HttpClient) {}

  // 🔹 Add Project
  addProject(data: FormData) {
    return this.http.post(this.apiUrl + 'add', data, {
      responseType: 'text'
    });
  }

  // 🔹 Update Project
  updateProject(data: FormData) {
    return this.http.put(this.apiUrl + 'update', data, {
      responseType: 'text'
    });
  }

  // 🔹 Get All Projects
  getProjects() {
    return this.http.get<any[]>(this.apiUrl + 'list');
  }

  // 🔹 Delete Project
  deleteProject(id: number) {
    return this.http.delete(this.apiUrl + 'delete/' + id, {
      responseType: 'text'
    });
  }
}