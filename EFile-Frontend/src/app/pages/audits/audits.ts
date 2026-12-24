import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { UserService } from '../../services/user';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-audits',
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './audits.html',
  styleUrl: './audits.css'
})
export class Audits implements OnInit {

  audits = signal<any[]>([]);
  customers = signal<any[]>([]);
  teams = signal<any[]>([]);

  showForm = false;
  editMode = false;

  selectedAuditId = '';

  auditName = '';
  auditDate = '';
  status = 'Open';

  selectedCustomerId = '';
  selectedTeamId = '';

  constructor(private userService: UserService) {}

  ngOnInit(): void {
    this.loadAudits();
    this.loadCustomers();
    this.loadTeams();
  }

  loadAudits(): void {

    this.userService.getAllAudits().subscribe({

      next: (response) => {

        this.audits.set(response);

        console.log('Audits loaded:', this.audits());

      },

      error: (error) => {

        console.error('Failed to load audits:', error);

      }

    });

  }

  loadCustomers(): void {

    this.userService.getAllCustomers().subscribe({

      next: (response) => {

        this.customers.set(response);

        console.log('Customers loaded:', this.customers());

      },

      error: (error) => {

        console.error('Failed to load customers:', error);

      }

    });

  }

  loadTeams(): void {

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

  openAddAuditForm(): void {

    this.editMode = false;
    this.selectedAuditId = '';

    this.clearForm();

    this.showForm = true;

  }

  editAudit(audit: any): void {

    this.editMode = true;
    this.showForm = true;

    this.selectedAuditId = audit.id;

    this.auditName = audit.auditName;
    this.auditDate = audit.auditDate;
    this.auditDate = audit.auditDate
  ? audit.auditDate.substring(0, 10)
  : '';

    this.status = audit.status;

    this.selectedCustomerId = audit.customerId;
    this.selectedTeamId = audit.teamId;

  }

  saveAudit(): void {
    if (
  !this.auditName.trim() ||
  !this.auditDate ||
  !this.selectedCustomerId ||
  !this.selectedTeamId
) {
  alert('Please fill in all required fields.');
  return;
}

    if (this.editMode) {

      const updatedAudit = {

        auditName: this.auditName,
        auditDate: this.auditDate,
        status: this.status,
        customerId: this.selectedCustomerId,
        teamId: this.selectedTeamId

      };

      console.log('Updating audit:', updatedAudit);

      this.userService.updateAudit(
        this.selectedAuditId,
        updatedAudit
      ).subscribe({

        next: () => {

          alert('Audit updated successfully!');

          this.showForm = false;

          this.clearForm();

          this.loadAudits();

        },

        error: (error) => {

          console.error('Update audit failed:', error);

          alert('Failed to update audit.');

        }

      });

      return;
    }

    const newAudit = {

      auditName: this.auditName,
      auditDate: this.auditDate,
      status: this.status,
      customerId: this.selectedCustomerId,
      teamId: this.selectedTeamId

    };

    console.log('Creating audit:', newAudit);

    this.userService.createAudit(newAudit).subscribe({

      next: () => {

        alert('Audit created successfully!');

        this.showForm = false;

        this.clearForm();

        this.loadAudits();

      },

      error: (error) => {

        console.error('Create audit failed:', error);

        alert('Failed to create audit.');

      }

    });

  }

  clearForm(): void {

    this.auditName = '';
    this.auditDate = '';
    this.status = 'Open';
    this.selectedCustomerId = '';
    this.selectedTeamId = '';

  }

  deleteAudit(auditId: string): void {

    const confirmed = confirm(
      'Are you sure you want to delete this audit?'
    );

    if (!confirmed) {
      return;
    }

    this.userService.deleteAudit(auditId).subscribe({

      next: () => {

        alert('Audit deleted successfully!');

        this.loadAudits();

      },

      error: (error) => {

        console.error('Delete audit failed:', error);

        alert('Failed to delete audit.');

      }

    });

  }

}