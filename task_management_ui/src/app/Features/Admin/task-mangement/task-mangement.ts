import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { TaskService } from '../../../Services/AdminServices/task-service';
import { EmpService } from '../../../Services/AdminServices/emp-services';
import { ProjectService } from '../../../Services/AdminServices/project-services';
import { ChangeDetectorRef } from '@angular/core';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-task-management',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './task-mangement.html',
  styleUrl: './task-mangement.css'
})
export class TaskManagement implements OnInit {

  tasks: any[] = [];
  filteredTasks: any[] = [];
  searchText: string = '';

  employees: any[] = [];
  projects: any[] = [];

  taskForm: any = this.getEmptyTask();

  constructor(
    private taskService: TaskService,
    private empService: EmpService,
    private projectService: ProjectService,
    private modalService: NgbModal,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.getTasks();
    this.getEmployees();
    this.getProjects();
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
      t_TaskStatus: '',
      Comment:''
    };
  }

  // 🔹 Get Tasks
  getTasks() {
    this.taskService.getTasks().subscribe(res => {
      this.tasks = res;
      this.filteredTasks = res;
      this.cdr.detectChanges();
    });
  }

  // 🔹 Get Employees
  getEmployees() {
    this.empService.getEmployees().subscribe(res => {
      this.employees = res;
    });
  }

  // 🔹 Get Projects
  getProjects() {
    this.projectService.getProjects().subscribe(res => {
      this.projects = res;
    });
  }

  // 🔍 Search
  filterTasks() {
    this.filteredTasks = this.tasks.filter(t =>
      t.t_TaskTitle.toLowerCase().includes(this.searchText.toLowerCase())
    );
  }

  // 🔹 Delete
  deleteTask(id: number) {
    Swal.fire({
    title: 'Are you sure?',
    text: 'Do you want to Delete this task?',
    icon: 'warning',
    showCancelButton: true,
    confirmButtonText: 'Yes, Complete',
    cancelButtonText: 'No'
  }).then((result) => {

    if (result.isConfirmed) {
      this.taskService.deleteTask(id).subscribe(res => {
        Swal.fire({
    title:'success',
    text:'Task Deleted Successfully',
    icon:'success'
  });
        this.getTasks();
      });
    }
  }
)}

  // 🔹 Open Add
  openAddModal(content: any) {
    this.taskForm = this.getEmptyTask();
    this.modalService.open(content, { size: 'lg' });
  }

  // 🔹 Save
  saveTask(modal: any) {

    this.taskService.addTask(this.taskForm).subscribe(res => {
      Swal.fire({
    title:'success',
    text:'Task Added Successfully',
    icon:'success'
  });
      this.getTasks();
      modal.close();
    });
  }

  // 🔹 Open Edit
  openEditModal(content: any, t: any) {
    this.taskForm = { ...t };

    if (this.taskForm.t_StartDate) {
      this.taskForm.t_StartDate = this.taskForm.t_StartDate.split('T')[0];
    }

    if (this.taskForm.t_CompletionDate) {
      this.taskForm.t_CompletionDate = this.taskForm.t_CompletionDate.split('T')[0];
    }

    this.modalService.open(content, { size: 'lg' });
  }

  // 🔹 Update
  updateTask(modal: any) {

    this.taskService.updateTask(this.taskForm).subscribe(res => {
     Swal.fire({
    title:'success',
    text:'Task Updated Successfully',
    icon:'success'
  });
      this.getTasks();
      modal.close();
    });
  }

  openReviewModal(content: any, t_id: number) {
  this.getTaskById(t_id); // API call
  this.modalService.open(content, { size: 'lg', backdrop: 'static' });
}

// Already banaya tha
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
  console.log('Reassign clicked', this.taskForm);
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
              this.getTasks();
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
                this.getTasks();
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