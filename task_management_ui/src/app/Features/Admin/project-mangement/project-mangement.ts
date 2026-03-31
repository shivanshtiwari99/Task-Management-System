import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { ProjectService } from '../../../Services/AdminServices/project-services';
import { ChangeDetectorRef } from '@angular/core';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-project-management',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './project-mangement.html',
  styleUrl: './project-mangement.css'
})
export class ProjectManagement implements OnInit {

  projects: any[] = [];
  filteredProjects: any[] = [];
  searchText: string = '';

  projectForm: any = this.getEmptyProject();

  selectedFile: File | null = null;

  constructor(private projectService: ProjectService,
              private modalService: NgbModal,private cdr :ChangeDetectorRef) {}

  ngOnInit(): void {
    this.getProjects();
  }

  // 🔹 Empty Form
  getEmptyProject() {
    return {
      p_ID: 0,
      p_Title: '',
      p_Description: '',
      p_StartDate: '',
      p_CompletionDate: '',
      p_FilePath: ''
    };
  }

  // 🔹 Get API
  getProjects() {
    this.projectService.getProjects().subscribe(res => {
      this.projects = res;
      this.filteredProjects = res;
      this.cdr.detectChanges();
    });
  }

  // 🔍 Search
  filterProjects() {
    this.filteredProjects = this.projects.filter(p =>
      p.p_Title.toLowerCase().includes(this.searchText.toLowerCase())
    );
  }
  // 🔹 Delete
  deleteProject(id: number) {
    Swal.fire({
      title:'Are you sure?',
      text:'Do you want to delete this project?',
      icon:'warning',
      showCancelButton:true,
      confirmButtonText:'Yes,Delete',
      cancelButtonText:'No'
    }).then((result)=>{
      if(result.isConfirmed){
        this.projectService.deleteProject(id).subscribe(res => {
        Swal.fire({
    title:'success',
    text:'Project Deleted Successfully',
    icon:'success'
  });
        this.getProjects();
      });
      }
    });
  }

  // 🔹 Open Add
  openAddModal(content: any) {
    this.projectForm = this.getEmptyProject();
    this.selectedFile = null;
    this.modalService.open(content, { size: 'md' });
  }

  // 🔹 Save
  saveProject(modal: any) {
    let formData = new FormData();

    formData.append("P_Title", this.projectForm.p_Title);
    formData.append("P_Description", this.projectForm.p_Description);
    formData.append("P_StartDate", this.projectForm.p_StartDate);
    formData.append("P_CompletionDate", this.projectForm.p_CompletionDate);

    if (this.selectedFile) {
      formData.append("File", this.selectedFile);
    }

    this.projectService.addProject(formData).subscribe(res => {
      Swal.fire({
    title:'success',
    text:'Project Added Successfully',
    icon:'success'
  });
      this.getProjects();
      modal.close();
    });
  }

  // 🔹 Open Edit
  openEditModal(content: any, p: any) {
    this.projectForm = { ...p };
    this.selectedFile = null;

    if (this.projectForm.p_StartDate) {
      this.projectForm.p_StartDate = this.projectForm.p_StartDate.split('T')[0];
    }

    if (this.projectForm.p_CompletionDate) {
      this.projectForm.p_CompletionDate = this.projectForm.p_CompletionDate.split('T')[0];
    }

    this.modalService.open(content, { size: 'md' });
  }

  // 🔹 Update
  updateProject(modal: any) {
    let formData = new FormData();
    
    formData.append("P_ID", this.projectForm.p_ID);
    formData.append("P_Title", this.projectForm.p_Title);
    formData.append("P_Description", this.projectForm.p_Description);
    formData.append("P_StartDate", this.projectForm.p_StartDate);
    formData.append("P_CompletionDate", this.projectForm.p_CompletionDate);
    formData.append("P_FilePath", this.projectForm.p_FilePath || '');

    if (this.selectedFile) {
      formData.append("File", this.selectedFile);
    }
    console.log(this.projectForm);
    
    this.projectService.updateProject(formData).subscribe(res => {
     Swal.fire({
    title:'success',
    text:'Project Updated Successfully',
    icon:'success'
  });
      this.getProjects();
      modal.close();
    });
  }

  // 🔹 File Select
  onFileSelected(event: any) {
    this.selectedFile = event.target.files[0];
  }

}