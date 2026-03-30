import { Routes } from '@angular/router';
import { authGuard } from './guards/auth-guard';
import { LoginComponent } from './Features/Auth/login/login';
import { AdminDashboard } from './Features/Admin/admin-dashboard/admin-dashboard';
import { UserLayout } from './Layouts/user-layout/user-layout';
import { AdminLayout } from './Layouts/admin-layout/admin-layout';
import { EmpMangement } from './Features/Admin/emp-mangement/emp-mangement';
import { ProjectManagement } from './Features/Admin/project-mangement/project-mangement';
import { TaskManagement } from './Features/Admin/task-mangement/task-mangement';
import { EmployeeDashboard } from './Features/User/emp-dashboard/emp-dashboard';
import { AssignedTaskComponent } from './Features/User/assigned-tasks/assigned-tasks';
import { PendingTaskComponent } from './Features/User/pending-tasks/pending-tasks';
import { CompletedTaskComponent } from './Features/User/completed-tasks/completed-tasks';
import { AdminPending } from './Features/Admin/admin-pending/admin-pending';
import { AdminCompleted } from './Features/Admin/admin-completed/admin-completed';
import { RejectedTaskComponent } from './Features/User/rejected-tasks/rejected-tasks';
export const routes: Routes = [

  { path: '', redirectTo: 'login', pathMatch: 'full' },

  { path: 'login', component: LoginComponent },

  {
  path: 'admin',
  component: AdminLayout,
  canActivate: [authGuard],  
  data: { role: 'admin' },   
  children: [

    { path: '', redirectTo: 'dashboard', pathMatch: 'full' },

    { path: 'dashboard', component: AdminDashboard },
    { path: 'employees', component: EmpMangement },
    { path: 'projects', component: ProjectManagement },
    { path: 'tasks', component: TaskManagement },
    {path:'completedtasks',component:AdminCompleted},
    {path:'pendingtasks',component:AdminPending}

  ]
},
  {
  path:'emp',
  component:UserLayout,
  canActivate: [authGuard], 
  data: { role: 'employee' }, 
  children:[
    {path:'',redirectTo:'empdashboard',pathMatch:'full'},
    {path:'empdashboard',component:EmployeeDashboard},
    {path:'assigned',component:AssignedTaskComponent},
    {path:'pending',component:PendingTaskComponent},
    {path:'completed',component:CompletedTaskComponent},
    {path:'rejected',component:RejectedTaskComponent},
  ]
},

  { path: '**', redirectTo: 'login' }

];