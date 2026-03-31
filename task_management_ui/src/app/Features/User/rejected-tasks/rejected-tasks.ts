import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { EmptaskService } from '../../../Services/UserServices/emptask-service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-rejected-task',
  standalone: true,
  imports: [CommonModule, FormsModule], // 👈 add
  templateUrl: './rejected-tasks.html',
  styleUrls: ['./rejected-tasks.css']
})
export class RejectedTaskComponent implements OnInit {

  tasks: any[] = [];
  Emp_Id: number = 0;
  loading: boolean = true;

  showModal: boolean = false;
  selectedTask: any = null;
  comment: string = '';

  constructor(
    private taskService: EmptaskService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.Emp_Id = this.taskService.getEmpIdFromToken();
    
    this.loadTasks();
  }

  loadTasks() {
    
    this.taskService.getRejectedTask(this.Emp_Id).subscribe({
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

  openModal(task: any) {
    this.selectedTask = task;
    this.comment = '';
    this.showModal = true;
  }

  closeModal() {
    this.showModal = false;
  }

completeTask() {
  if (!this.comment || this.comment.trim() === '') {
    Swal.fire({
      icon: 'warning',
      title: 'Oops...',
      text: 'Please enter comment'
    });
    return;
  }

  const payload = {
    T_Id: this.selectedTask.t_ID,
    T_Comment: this.comment
    
  };

  this.taskService.updateComment(payload).subscribe({
    next: () => {
      Swal.fire({
        icon: 'success',
        title: 'Done!',
        text: 'Task completed successfully',
        timer: 1500,
        showConfirmButton: false
      });
      console.log(payload);
      
      this.closeModal();
      this.loadTasks();
    },
    error: () => {
      Swal.fire({
        icon: 'error',
        title: 'Failed',
        text: 'Update failed'
      });
    }
  });
}
  
}