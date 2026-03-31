import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { EmpService } from '../../../Services/AdminServices/emp-services';
import { Employee } from '../../../Models/empModels';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap'; 
import { ChangeDetectorRef } from '@angular/core';
import Swal from 'sweetalert2';
@Component({
  selector: 'app-emp-mangement',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './emp-mangement.html',
  styleUrl: './emp-mangement.css',
})
export class EmpMangement implements OnInit {

  employees: Employee[] = [];
  filteredEmployees: Employee[] = [];
  searchText: string = '';

  empForm: Employee = this.getEmptyEmployee();

  constructor(private empService: EmpService,private modalService: NgbModal,  private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.getEmployees();
  }

  selectedFile: File | null = null;

  // 🔹 Empty Form
  getEmptyEmployee(): Employee {
    return {
      emp_ID: 0,
      emp_Name: '',
      emp_Email: '',
      emp_DOB: '',
      emp_Mobile: '',
      emp_Gender: '',
      emp_Address: '',
      emp_ProfilePath: '',
      emp_Status: 1
    };
  }

  // 🔹 Get API
  getEmployees() {
    this.empService.getEmployees().subscribe((res: Employee[]) => {
      this.employees = res;
      this.filteredEmployees = res;
          this.cdr.detectChanges();

    });
  }

  // 🔍 Search
  filterEmployees() {
    this.filteredEmployees = this.employees.filter(e =>
      e.emp_Name.toLowerCase().includes(this.searchText.toLowerCase()) ||
      e.emp_Email.toLowerCase().includes(this.searchText.toLowerCase())
    );
  }


  deleteEmployee(id: number) {
    Swal.fire({
      title:'Are you sure?',
      text:'Do you really want to delete this employee?',
      icon:'warning',
      showCancelButton:true,
      confirmButtonText:'Yes Delete',
      cancelButtonText:'No'
    }).then((result)=>{
      if(result.isConfirmed){
        this.empService.deleteEmployee(id).subscribe(res => {
        Swal.fire({
    title:'success',
    text:'Employee Deleted',
    icon:'success'
  });
        this.getEmployees();
      });
      }
    });
  }


openEditModal(content: any, emp: any) {
  this.empForm = { ...emp };

  this.selectedFile = null; // 🔥 reset file

  if (this.empForm.emp_DOB) {
    this.empForm.emp_DOB = this.empForm.emp_DOB.split('T')[0];
  }

  this.modalService.open(content, { size: 'md' });
}

updateEmployee(modal: any) {

  let formData = new FormData();

  formData.append("Emp_ID", this.empForm.emp_ID.toString());
  formData.append("Emp_Name", this.empForm.emp_Name);
  formData.append("Emp_DOB", this.empForm.emp_DOB);
  formData.append("Emp_Mobile", this.empForm.emp_Mobile);
  formData.append("Emp_Gender", this.empForm.emp_Gender);
  formData.append("Emp_Address", this.empForm.emp_Address);
  formData.append("Emp_ProfilePath", this.empForm.emp_ProfilePath);


  if (this.selectedFile) {
    formData.append("Emp_Profile", this.selectedFile);
  }

  this.empService.updateEmployee(formData).subscribe(res => {
    Swal.fire({
    title:'success',
    text:'Employee Updated',
    icon:'success'
  });
    this.getEmployees();
    modal.close();
  });
}

openAddModal(content: any) {
  
  this.empForm = this.getEmptyEmployee();
  this.modalService.open(content, { size: 'md' });
}


saveEmployee(modal: any) {
  let formData = new FormData();

formData.append("Emp_Name", this.empForm.emp_Name);
formData.append("Emp_Email", this.empForm.emp_Email);
formData.append("Emp_DOB", this.empForm.emp_DOB);
formData.append("Emp_Mobile", this.empForm.emp_Mobile);
formData.append("Emp_Gender", this.empForm.emp_Gender);
formData.append("Emp_Address", this.empForm.emp_Address);

if (this.selectedFile) {
  formData.append("Emp_Profile", this.selectedFile);
}
this.empService.registerEmployee(formData).subscribe(res => {
  Swal.fire({
    title:'success',
    text:'Employee Registered',
    icon:'success'
  });
  this.getEmployees();
  modal.close();
  this.empForm = this.getEmptyEmployee();
});
}



onFileSelected(event: any) {
  this.selectedFile = event.target.files[0];
}


}