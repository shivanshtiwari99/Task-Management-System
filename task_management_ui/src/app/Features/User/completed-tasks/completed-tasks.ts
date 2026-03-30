import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { EmptaskService } from '../../../Services/UserServices/emptask-service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-completed-task',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './completed-tasks.html',
  styleUrls: ['./completed-tasks.css']
})
export class CompletedTaskComponent implements OnInit {

  tasks: any[] = [];
  empId: number = 0;
  loading: boolean = true;

  constructor(
    private taskService: EmptaskService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.empId = this.taskService.getEmpIdFromToken();
    this.loadTasks();
  }

  loadTasks() {
    this.taskService.getCompletedTasks(this.empId).subscribe({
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