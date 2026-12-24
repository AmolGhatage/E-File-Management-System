import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { UserService } from '../../services/user';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-teams',
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './teams.html',
  styleUrl: './teams.css'
})
export class Teams implements OnInit {

  teams = signal<any[]>([]);

  showForm = false;
  editMode = false;

  selectedTeamId = '';

  teamName = '';
  description = '';

  constructor(private userService: UserService) {}

  ngOnInit(): void {
    this.loadTeams();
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

  openAddTeamForm(): void {
    this.editMode = false;
    this.selectedTeamId = '';

    this.clearForm();

    this.showForm = true;
  }

  editTeam(team: any): void {
    this.editMode = true;
    this.showForm = true;

    this.selectedTeamId = team.id;

    this.teamName = team.teamName;
    this.description = team.description;
  }

  saveTeam(): void {

    if (this.editMode) {

      const updatedTeam = {
        teamName: this.teamName,
        description: this.description
      };

      console.log('Updating team:', updatedTeam);

      this.userService.updateTeam(
        this.selectedTeamId,
        updatedTeam
      ).subscribe({
        next: () => {

          alert('Team updated successfully!');

          this.showForm = false;

          this.clearForm();

          this.loadTeams();
        },

        error: (error) => {

          console.error('Update team failed:', error);

          alert('Failed to update team.');

        }
      });

      return;
    }

    const newTeam = {
      teamName: this.teamName,
      description: this.description
    };

    console.log('Creating team:', newTeam);

    this.userService.createTeam(newTeam).subscribe({
      next: () => {

        alert('Team created successfully!');

        this.showForm = false;

        this.clearForm();

        this.loadTeams();
      },

      error: (error) => {

        console.error('Create team failed:', error);

        alert('Failed to create team.');

      }
    });
  }

  clearForm(): void {

    this.teamName = '';
    this.description = '';

  }

  deleteTeam(teamId: string): void {

    const confirmed = confirm(
      'Are you sure you want to delete this team?'
    );

    if (!confirmed) {
      return;
    }

    this.userService.deleteTeam(teamId).subscribe({
      next: () => {

        alert('Team deleted successfully!');

        this.loadTeams();
      },

      error: (error) => {

        console.error('Delete team failed:', error);

        alert('Failed to delete team.');

      }
    });
  }

}