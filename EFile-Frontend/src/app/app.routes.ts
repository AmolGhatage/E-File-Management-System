import { Routes } from '@angular/router';

import { Login } from './pages/login/login';
import { Dashboard } from './pages/dashboard/dashboard';

import { authGuard } from './guards/auth-guard';
import { roleGuard } from './guards/role-guard';

import { Users } from './pages/users/users';
import { Roles } from './pages/roles/roles';
import { Teams } from './pages/teams/teams';
import { Customers } from './pages/customers/customers';
import { Audits } from './pages/audits/audits';

export const routes: Routes = [

  // =========================
  // LOGIN
  // =========================

  {
    path: 'login',
    component: Login
  },


  // =========================
  // DASHBOARD
  // =========================

  {
    path: 'dashboard',
    component: Dashboard,
    canActivate: [authGuard]
  },


  // =========================
  // USERS - ADMIN ONLY
  // =========================

  {
    path: 'users',
    component: Users,
    canActivate: [authGuard, roleGuard],
    data: {
      roles: ['Admin']
    }
  },


  // =========================
  // ROLES - ADMIN ONLY
  // =========================

  {
    path: 'roles',
    component: Roles,
    canActivate: [authGuard, roleGuard],
    data: {
      roles: ['Admin']
    }
  },


  // =========================
  // TEAMS - ADMIN ONLY
  // =========================

  {
    path: 'teams',
    component: Teams,
    canActivate: [authGuard, roleGuard],
    data: {
      roles: ['Admin']
    }
  },


  // =========================
  // CUSTOMERS - ADMIN + AUDITOR
  // =========================

  {
    path: 'customers',
    component: Customers,
    canActivate: [authGuard, roleGuard],
    data: {
      roles: ['Admin', 'Auditor']
    }
  },


  // =========================
  // AUDITS - ADMIN + AUDITOR
  // =========================

  {
    path: 'audits',
    component: Audits,
    canActivate: [authGuard, roleGuard],
    data: {
      roles: ['Admin', 'Auditor']
    }
  },


  // =========================
  // DEFAULT
  // =========================

  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  }

];