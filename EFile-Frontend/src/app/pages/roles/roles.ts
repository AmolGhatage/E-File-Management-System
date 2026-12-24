import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { UserService } from '../../services/user';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-roles',
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './roles.html',
  styleUrl: './roles.css'
})
export class Roles implements OnInit {

  roles = signal<any[]>([]);

  showForm = false;
  editMode = false;

  selectedRoleId = '';

  roleName = '';
  description = '';

  constructor(private userService: UserService) {}


  ngOnInit(): void {

    this.loadRoles();

  }


  // =========================
  // LOAD ROLES
  // =========================

  loadRoles(): void {

    this.userService.getAllRoles().subscribe({

      next: (response) => {

        this.roles.set(response);

        console.log('Roles loaded:', this.roles());

      },

      error: (error: any) => {

        console.error('Failed to load roles:', error);

      }

    });

  }


  // =========================
  // OPEN ADD ROLE FORM
  // =========================

  openAddRoleForm(): void {

    this.editMode = false;

    this.selectedRoleId = '';

    this.clearForm();

    this.showForm = true;

  }


  // =========================
  // EDIT ROLE
  // =========================

  editRole(role: any): void {

    this.editMode = true;

    this.showForm = true;

    this.selectedRoleId = role.id;

    this.roleName = role.name;

    this.description = role.description;

  }


  // =========================
  // SAVE / UPDATE ROLE
  // =========================

  saveRole(): void {


    // UPDATE ROLE
    if (this.editMode) {

      const updatedRole = {

        name: this.roleName,

        description: this.description

      };


      console.log('Updating role:', updatedRole);


      this.userService.updateRole(
        this.selectedRoleId,
        updatedRole
      ).subscribe({

        next: () => {

          alert('Role updated successfully!');

          this.showForm = false;

          this.clearForm();

          this.loadRoles();

        },

        error: (error: any) => {

          console.error('Update role failed:', error);

          alert('Failed to update role.');

        }

      });

      return;

    }


    // CREATE ROLE

    const newRole = {

      name: this.roleName,

      description: this.description

    };


    console.log('Creating role:', newRole);


    this.userService.createRole(newRole).subscribe({

      next: () => {

        alert('Role created successfully!');

        this.showForm = false;

        this.clearForm();

        this.loadRoles();

      },

      error: (error: any) => {

        console.error('Create role failed:', error);

        alert('Failed to create role.');

      }

    });

  }


  // =========================
  // CLEAR FORM
  // =========================

  clearForm(): void {

    this.roleName = '';

    this.description = '';

  }


  // =========================
  // DELETE ROLE
  // =========================

  deleteRole(roleId: string): void {

    const confirmed = confirm(
      'Are you sure you want to delete this role?'
    );


    if (!confirmed) {

      return;

    }


    this.userService.deleteRole(roleId).subscribe({

      next: () => {

        alert('Role deleted successfully!');

        this.loadRoles();

      },

      error: (error: any) => {

        console.error('Delete role failed:', error);

        alert('Failed to delete role.');

      }

    });

  }

}