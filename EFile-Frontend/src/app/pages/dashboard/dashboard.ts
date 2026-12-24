import { Component, OnInit, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { UserService } from '../../services/user';

@Component({
  selector: 'app-dashboard',
  imports: [RouterLink],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css'
})
export class Dashboard implements OnInit {

  // =========================
  // USER ROLE
  // =========================

  userRole = '';


  // =========================
  // DASHBOARD STATISTICS
  // =========================

  totalUsers = signal(0);
  totalTeams = signal(0);
  totalCustomers = signal(0);
  totalAudits = signal(0);


  constructor(
    private router: Router,
    private userService: UserService
  ) {}


  // =========================
  // INITIALIZE DASHBOARD
  // =========================

  ngOnInit(): void {

    this.loadUserRole();

    this.loadDashboardStatistics();

  }


  // =========================
  // LOAD USER ROLE
  // =========================

  loadUserRole(): void {

    const token = localStorage.getItem('token');

    if (!token) {
      return;
    }

    try {

      const payload = JSON.parse(
        atob(token.split('.')[1])
      );

      this.userRole =
        payload[
          'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'
        ];

      console.log(
        'Logged-in Role:',
        this.userRole
      );

    } catch (error) {

      console.error(
        'Failed to read user role:',
        error
      );

    }

  }


  // =========================
  // LOAD DASHBOARD STATISTICS
  // =========================

  loadDashboardStatistics(): void {

    // Users
    this.userService.getAllUsers().subscribe({

      next: (response) => {

        this.totalUsers.set(response.length);

        console.log(
          'Users count:',
          this.totalUsers()
        );

      },

      error: (error) => {

        console.error(
          'Users API failed:',
          error
        );

      }

    });


    // Teams
    this.userService.getAllTeams().subscribe({

      next: (response) => {

        this.totalTeams.set(response.length);

        console.log(
          'Teams count:',
          this.totalTeams()
        );

      },

      error: (error) => {

        console.error(
          'Teams API failed:',
          error
        );

      }

    });


    // Customers
    this.userService.getAllCustomers().subscribe({

      next: (response) => {

        this.totalCustomers.set(response.length);

        console.log(
          'Customers count:',
          this.totalCustomers()
        );

      },

      error: (error) => {

        console.error(
          'Customers API failed:',
          error
        );

      }

    });


    // Audits
    this.userService.getAllAudits().subscribe({

      next: (response) => {

        this.totalAudits.set(response.length);

        console.log(
          'Audits count:',
          this.totalAudits()
        );

      },

      error: (error) => {

        console.error(
          'Audits API failed:',
          error
        );

      }

    });

  }


  // =========================
  // NAVIGATION
  // =========================

  goToUsers(): void {

    this.router.navigate(['/users']);

  }


  goToRoles(): void {

    this.router.navigate(['/roles']);

  }


  goToTeams(): void {

    this.router.navigate(['/teams']);

  }


  goToCustomers(): void {

    this.router.navigate(['/customers']);

  }


  goToAudits(): void {

    this.router.navigate(['/audits']);

  }


  // =========================
  // LOGOUT
  // =========================

  logout(): void {

    localStorage.removeItem('token');

    this.router.navigate(['/login']);

  }

}