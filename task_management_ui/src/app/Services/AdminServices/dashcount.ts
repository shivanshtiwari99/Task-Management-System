import { Injectable } from '@angular/core';
import { environment } from '../../../Environment/environment';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class Dashcount {

  private apiUrl = environment.apiUrl + 'Count/';
  constructor(private http:HttpClient){}


  dashCount():Observable<any>{
    return this.http.get(this.apiUrl+'dashcount');
  }
  
}
