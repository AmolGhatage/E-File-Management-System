import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { UserService } from '../../services/user';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-customers',
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './customers.html',
  styleUrl: './customers.css'
})
export class Customers implements OnInit {

  customers = signal<any[]>([]);

  showForm = false;
  editMode = false;

  selectedCustomerId = '';

  companyName = '';
  contactPerson = '';
  email = '';
  phoneNumber = '';

  constructor(private userService: UserService) {}

  ngOnInit(): void {
    this.loadCustomers();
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

  openAddCustomerForm(): void {

    this.editMode = false;
    this.selectedCustomerId = '';

    this.clearForm();

    this.showForm = true;

  }

  editCustomer(customer: any): void {

    this.editMode = true;
    this.showForm = true;

    this.selectedCustomerId = customer.id;

    this.companyName = customer.companyName;
    this.contactPerson = customer.contactPerson;
    this.email = customer.email;
    this.phoneNumber = customer.phoneNumber;

  }

  saveCustomer(): void {

    if (this.editMode) {

      const updatedCustomer = {

        companyName: this.companyName,
        contactPerson: this.contactPerson,
        email: this.email,
        phoneNumber: this.phoneNumber

      };

      console.log('Updating customer:', updatedCustomer);

      this.userService.updateCustomer(
        this.selectedCustomerId,
        updatedCustomer
      ).subscribe({

        next: () => {

          alert('Customer updated successfully!');

          this.showForm = false;

          this.clearForm();

          this.loadCustomers();

        },

        error: (error) => {

          console.error('Update customer failed:', error);

          alert('Failed to update customer.');

        }

      });

      return;

    }

    const newCustomer = {

      companyName: this.companyName,
      contactPerson: this.contactPerson,
      email: this.email,
      phoneNumber: this.phoneNumber

    };

    console.log('Creating customer:', newCustomer);

    this.userService.createCustomer(newCustomer).subscribe({

      next: () => {

        alert('Customer created successfully!');

        this.showForm = false;

        this.clearForm();

        this.loadCustomers();

      },

      error: (error) => {

        console.error('Create customer failed:', error);

        alert('Failed to create customer.');

      }

    });

  }

  clearForm(): void {

    this.companyName = '';
    this.contactPerson = '';
    this.email = '';
    this.phoneNumber = '';

  }

  deleteCustomer(customerId: string): void {

    const confirmed = confirm(
      'Are you sure you want to delete this customer?'
    );

    if (!confirmed) {
      return;
    }

    this.userService.deleteCustomer(customerId).subscribe({

      next: () => {

        alert('Customer deleted successfully!');

        this.loadCustomers();

      },

      error: (error) => {

        console.error('Delete customer failed:', error);

        alert('Failed to delete customer.');

      }

    });

  }

}