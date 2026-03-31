import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { TaskService } from '../../../Services/AdminServices/task-service';
import { Dashcount } from '../../../Services/AdminServices/dashcount';
import { ChangeDetectorRef } from '@angular/core';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-admin-pending',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-pending.html',
  styleUrl: './admin-pending.css'
})
export class AdminPending implements OnInit {

  tasks: any[] = [];
  filteredTasks: any[] = [];
  searchText: string = '';

  

  taskForm: any = this.getEmptyTask();

  constructor(
    private taskService: TaskService,
    private dash:Dashcount,
    private modalService: NgbModal,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.getCount();
    // this.getEmployees();
    // this.getProjects();
  }

  // 🔹 Empty Form
  getEmptyTask() {
    return {
      t_ID: 0,
      t_TaskTitle: '',
      t_Emp_Id: '',
      t_P_ID: '',
      t_StartDate: '',
      t_CompletionDate: '',
      t_Status: true,
      t_TaskStatus: ''
    };
  }

 
  getCount() {
    this.dash.dashCount().subscribe({
      next: (res) => {
        console.log(res.pendingTasksList);
        this.tasks = res.pendingTasksList;
        this.filteredTasks = res.pendingTasksList;
        this.cdr.detectChanges();
        
      },  
      error: (err) => console.log(err)
    });
  }
   // 🔍 Search
  filterTasks() {
    this.filteredTasks = this.tasks.filter(p =>
      p.t_TaskTitle.toLowerCase().includes(this.searchText.toLowerCase())
    );
  }

  openReviewModal(content: any, t_id: number) {
  this.getTaskById(t_id); // API call
  this.modalService.open(content, { size: 'lg', backdrop: 'static' });
}

getTaskById(t_id: number) {
  this.taskService.getTaskById(t_id).subscribe({
    next: (res) => {
      this.taskForm = res;
      this.cdr.detectChanges();
    },
    error: () => {
      Swal.fire('Error', 'Task fetch failed', 'error');
    }
  });
}

// 🔹 Future use
reassignTask() {
  Swal.fire({
    title: 'Are you sure?',
    text: 'Do you want to Reassign this task?',
    icon: 'warning',
    showCancelButton: true,
    confirmButtonText: 'Yes, Reassign',
    cancelButtonText: 'No'
  }).then((result)=>{
    if(result.isConfirmed){
      const payload = {
        T_ID:this.taskForm.t_ID,
        T_EMP_ID:this.taskForm.t_Emp_Id,
        Comment:this.taskForm.Comment
      };
      this.taskService.addRejectedTask(payload).subscribe({
        next:(res)=>{
        Swal.fire('Success', 'Task Reassign Successfully', 'success')
        .then(()=>{
              this.getCount();
          this.modalService.dismissAll();
        })
        },
        error: () => {
          Swal.fire('Error', 'Already Exists', 'error');
        }
      });
    }
  })
}
completeTaskAdmin() {

  Swal.fire({
    title: 'Are you sure?',
    text: 'Do you want to complete this task?',
    icon: 'warning',
    showCancelButton: true,
    confirmButtonText: 'Yes, Complete',
    cancelButtonText: 'No'
  }).then((result) => {

    if (result.isConfirmed) {

      const T_ID = this.taskForm.t_ID;  
      const payload = {
        T_ID: T_ID
      };

      this.taskService.updateTaskStatus(payload).subscribe({
        next: (res) => {
              
              Swal.fire('Success','Task Completed Successfully', 'success')
              .then(()=>{
                this.getCount();
                this.modalService.dismissAll();
              });
            
         

        },
        error: () => {
          Swal.fire('Error', 'Update Failed', 'error');
        }
      });

    }

  });

}

}