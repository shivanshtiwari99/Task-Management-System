import { Component, OnInit } from '@angular/core';
import { DashcountService } from '../../../Services/UserServices/dashcount-service';
import { Chart } from 'chart.js/auto';
import { ChangeDetectorRef } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-employee-dashboard',
  standalone: true,
  imports: [],
  templateUrl: './emp-dashboard.html',
  styleUrl: './emp-dashboard.css'
})
export class EmployeeDashboard implements OnInit {

  data: any;

  constructor(
    private dash: DashcountService,
    private cdr: ChangeDetectorRef,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.getCount();
  }

  getCount() {
  const empId = this.dash.getEmpIdFromToken();

  this.dash.empdashCount(empId).subscribe({
    next: (res) => {
      this.data = res;
      this.cdr.detectChanges();
      this.loadCharts();
    },
    error: (err) => console.log(err)
  });
}

  loadCharts() {

    new Chart("taskBarChart", {
      type: 'bar',
      data: {
        labels: ['Total', 'Pending', 'Completed'],
        datasets: [{
          data: [
            this.data?.totalTasks || 0,
            this.data?.pendingTasks || 0,
            this.data?.completedTasks || 0
          ],
          backgroundColor: [
          '#3498db',
          '#f8e008ea',
          '#2ecc71',
        ]
        }]
      }
    });

    new Chart("taskLineChart", {
      type: 'line',
      data: {
        labels: ['Total Tasks','Completed Tasks' , 'Pending Tasks'],
        datasets: [{
          data: [
            this.data?.totalTasks || 0,
            this.data?.completedTasks || 0,
            this.data?.pendingTasks || 0,
          ]  ,
          backgroundColor: [
          '#3498db',
          '#f8e008ea',
          '#2ecc71'
        ]
          
        }],
        
        
      }
    });

    this.cdr.detectChanges();
  }

  navigate(type: string) {
    if (type === 'all') this.router.navigate(['/emp/assigned']);
    if (type === 'pending') this.router.navigate(['/emp/pending']);
    if (type === 'completed') this.router.navigate(['/emp/completed']);
    if (type === 'rejected') this.router.navigate(['/emp/rejected']);
  }
}