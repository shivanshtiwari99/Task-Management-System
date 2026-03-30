import { Component, OnInit } from '@angular/core';
import { EmptaskService } from '../../../Services/UserServices/emptask-service';
import { CommonModule } from '@angular/common';
import { ChangeDetectorRef } from '@angular/core';

@Component({
  selector: 'app-assigned-task',
  imports:[CommonModule],
  templateUrl: './assigned-tasks.html',
  styleUrls: ['./assigned-tasks.css']
})
export class AssignedTaskComponent implements OnInit {

  tasks: any[] = [];
  empId: number = 0;
  loading: boolean = true;

  constructor(private taskService: EmptaskService,private cdr:ChangeDetectorRef) {}

  ngOnInit(): void {
    this.empId = this.taskService.getEmpIdFromToken();
    this.loadTasks();
  }

  loadTasks() {
    this.taskService.getAllTasks(this.empId).subscribe({
      next: (res: any) => {
        this.tasks = res;
        this.loading = false;
         this.cdr.detectChanges();
      },
      error: (err) => {
        console.error(err);
        this.loading = false;
      }
    });
  }
}