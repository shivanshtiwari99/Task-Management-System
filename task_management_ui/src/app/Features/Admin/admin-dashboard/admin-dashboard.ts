import { Component, OnInit, AfterViewInit } from '@angular/core';
import { Dashcount } from '../../../Services/AdminServices/dashcount';
import { Router } from '@angular/router';
import { Chart } from 'chart.js/auto';
import { ChangeDetectorRef } from '@angular/core';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css',
})
export class AdminDashboard implements OnInit {

  data: any;
  overviewChart: any;

  constructor(private dash: Dashcount, private router: Router,private cdr:ChangeDetectorRef) {}

  ngOnInit(): void {
    this.getCount();
  }

  getCount() {
    this.dash.dashCount().subscribe({
      next: (res) => {
        this.data = res;
        this.cdr.detectChanges();
        this.loadCharts(); // 👈 yahi important hai
      },
      error: (err) => console.log(err)
    });
  }

  loadCharts() {

  // Employees vs Projects (BAR)
  new Chart("empChart", {
    type: 'bar',
    data: {
      labels: ['Employees', 'Projects','Tasks'],
      datasets: [{
        label: 'Count',
        data: [
          this.data?.totalEmployees || 0,
          this.data?.totalProjects || 0,
          this.data?.totalTasks || 0
        ],
        backgroundColor: ['#3498db', '#9b59b6','#a6e219']
      }]
    },
    options: {
      responsive: true,
      plugins: {
        legend: { display: false }
      }
    }
  });

  // Task Status (STACKED BAR)
  new Chart("taskChart", {
    type: 'bar',
    data: {
      labels: ['Tasks'],
      datasets: [
        {
          label: 'Pending',
          data: [this.data?.pendingTasks || 0],
          backgroundColor: '#e74c3c'
        },
        {
          label: 'Completed',
          data: [this.data?.completedTasks || 0],
          backgroundColor: '#2ecc71'
        }
      ]
    },
    options: {
      responsive: true,
      scales: {
        x: { stacked: true },
        y: { stacked: true }
      }
    }
  });
   if (this.overviewChart) {
    this.overviewChart.destroy();
  }

  this.overviewChart = new Chart("overviewChart", {
    type: 'line',
    data: {
      labels: ['Employees', 'Projects', 'Pending Tasks', 'Completed Tasks'],
      datasets: [{
        data: [
          this.data?.totalEmployees || 0,
          this.data?.totalProjects || 0,
          this.data?.pendingTasks || 0,
          this.data?.completedTasks || 0
        ],
        backgroundColor: [
          '#3498db',
          '#9b59b6',
          '#e74c3c',
          '#2ecc71'
        ]
      }]
    },
    options: {
      responsive: true,
      
      plugins: {
        legend: {
          position: 'bottom'
        }
      }
    }
  });

}
  navigate(type: string) {
    if (type === 'emp') this.router.navigate(['/admin/employees']);
    if (type === 'proj') this.router.navigate(['/admin/projects']);
    if (type === 'task') this.router.navigate(['/admin/tasks']);
    if (type === 'pendingtask') this.router.navigate(['/admin/pendingtasks']);
    if (type === 'completedtask') this.router.navigate(['/admin/completedtasks']);
  }
}