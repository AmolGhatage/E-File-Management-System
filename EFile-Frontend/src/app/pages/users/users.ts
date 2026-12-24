import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { UserService } from '../../services/user';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-users',
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './users.html',
  styleUrl: './users.css'
})
export class Users implements OnInit {

  users = signal<any[]>([]);
  roles = signal<any[]>([]);
  teams = signal<any[]>([]);

  showForm = false;
  editMode = false;

  selectedUserId = '';

  firstName = '';
  lastName = '';
  email = '';
  password = '';
  isActive = true;

  selectedRoleId = '';
  selectedTeamId = '';

  constructor(private userService: UserService) {}

  ngOnInit(): void {

    // Load Users
    this.userService.getAllUsers().subscribe({

      next: (response) => {
        this.users.set(response);
        console.log('Users loaded:', this.users());
      },

      error: (error) => {
        console.error('Failed to load users:', error);
      }

    });


    // Load Roles
    this.userService.getAllRoles().subscribe({

      next: (response) => {
        this.roles.set(response);
        console.log('Roles loaded:', this.roles());
      },

      error: (error) => {
        console.error('Failed to load roles:', error);
      }

    });


    // Load Teams
    this.userService.getAllTeams().subscribe({

      next: (response) => {
        this.teams.set(response);
        console.log('Teams loaded:', this.teams());
      },

      error: (error) => {
        console.error('Failed to load teams:', error);
      }

    });

  }


  // Open Add User Popup
  openAddUserForm(): void {

    this.editMode = false;
    this.selectedUserId = '';

    this.clearForm();

    this.showForm = true;
  }


  // Edit User
  editUser(user: any): void {

    this.editMode = true;
    this.showForm = true;

    this.selectedUserId = user.id;

    this.firstName = user.firstName;
    this.lastName = user.lastName;
    this.email = user.email;

    this.password = '';
    this.isActive = user.isActive;

    this.selectedRoleId = user.roleId;
    this.selectedTeamId = user.teamId;

  }


  // Save / Update User
  saveUser(): void {

    // Update User
    if (this.editMode) {

      const updatedUser = {

        firstName: this.firstName,
        lastName: this.lastName,
        email: this.email,

        roleId: this.selectedRoleId,
        teamId: this.selectedTeamId,
         isActive: this.isActive

      };

      console.log('Updating user:', updatedUser);


      this.userService.updateUser(
        this.selectedUserId,
        updatedUser
      ).subscribe({

        next: () => {

          alert('User updated successfully!');

          this.showForm = false;

          this.clearForm();

          this.loadUsers();

        },

        error: (error) => {

          console.error('Update user failed:', error);

          alert('Failed to update user.');

        }

      });

      return;
    }


    // Create New User
    const newUser = {

      firstName: this.firstName,
      lastName: this.lastName,
      email: this.email,
      password: this.password,

      roleId: this.selectedRoleId,
      teamId: this.selectedTeamId

    };

    console.log('Creating user:', newUser);


    this.userService.createUser(newUser).subscribe({

      next: () => {

        alert('User created successfully!');

        this.showForm = false;

        this.clearForm();

        this.loadUsers();

      },

      error: (error) => {

        console.error('Create user failed:', error);

        alert('Failed to create user.');

      }

    });

  }


  // Clear Form
  clearForm(): void {

    this.firstName = '';
    this.lastName = '';
    this.email = '';
    this.password = '';
    this.isActive = true;

    this.selectedRoleId = '';
    this.selectedTeamId = '';

  }


  // Load Users
  loadUsers(): void {

    this.userService.getAllUsers().subscribe({

      next: (users) => {
        this.users.set(users);
      },

      error: (error) => {
        console.error('Failed to refresh users:', error);
      }

    });

  }


  // Delete User
  deleteUser(userId: string): void {

    const confirmed = confirm(
      'Are you sure you want to delete this user?'
    );

    if (!confirmed) {
      return;
    }


    this.userService.deleteUser(userId).subscribe({

      next: () => {

        alert('User deleted successfully!');

        this.loadUsers();

      },

      error: (error) => {

        console.error('Delete user failed:', error);

        alert('Failed to delete user.');

      }

    });

  }

}