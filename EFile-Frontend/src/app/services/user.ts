import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class UserService {

  // =========================
  // API URLS
  // =========================

  private usersApiUrl = 'https://localhost:7121/api/Users';
  private rolesApiUrl = 'https://localhost:7121/api/Roles';
  private teamsApiUrl = 'https://localhost:7121/api/Teams';
  private customersApiUrl = 'https://localhost:7121/api/Customers';
  private auditsApiUrl = 'https://localhost:7121/api/Audits';


  constructor(private http: HttpClient) {}


  // =========================
  // USERS
  // =========================

  getAllUsers(): Observable<any> {
    return this.http.get<any>(this.usersApiUrl);
  }

  createUser(user: any): Observable<string> {
    return this.http.post(
      this.usersApiUrl,
      user,
      {
        responseType: 'text'
      }
    );
  }

  updateUser(id: string, user: any): Observable<string> {
    return this.http.put(
      `${this.usersApiUrl}/${id}`,
      user,
      {
        responseType: 'text'
      }
    );
  }

  deleteUser(id: string): Observable<string> {
    return this.http.delete(
      `${this.usersApiUrl}/${id}`,
      {
        responseType: 'text'
      }
    );
  }


  // =========================
  // ROLES
  // =========================

  getAllRoles(): Observable<any> {
    return this.http.get<any>(this.rolesApiUrl);
  }

  createRole(role: any): Observable<string> {
    return this.http.post(
      this.rolesApiUrl,
      role,
      {
        responseType: 'text'
      }
    );
  }

  updateRole(id: string, role: any): Observable<string> {
    return this.http.put(
      `${this.rolesApiUrl}/${id}`,
      role,
      {
        responseType: 'text'
      }
    );
  }

  deleteRole(id: string): Observable<string> {
    return this.http.delete(
      `${this.rolesApiUrl}/${id}`,
      {
        responseType: 'text'
      }
    );
  }


  // =========================
  // TEAMS
  // =========================

  getAllTeams(): Observable<any> {
    return this.http.get<any>(this.teamsApiUrl);
  }

  createTeam(team: any): Observable<string> {
    return this.http.post(
      this.teamsApiUrl,
      team,
      {
        responseType: 'text'
      }
    );
  }

  updateTeam(id: string, team: any): Observable<string> {
    return this.http.put(
      `${this.teamsApiUrl}/${id}`,
      team,
      {
        responseType: 'text'
      }
    );
  }

  deleteTeam(id: string): Observable<string> {
    return this.http.delete(
      `${this.teamsApiUrl}/${id}`,
      {
        responseType: 'text'
      }
    );
  }


  // =========================
  // CUSTOMERS
  // =========================

  getAllCustomers(): Observable<any> {
    return this.http.get<any>(this.customersApiUrl);
  }

  createCustomer(customer: any): Observable<string> {
    return this.http.post(
      this.customersApiUrl,
      customer,
      {
        responseType: 'text'
      }
    );
  }

  updateCustomer(
    id: string,
    customer: any
  ): Observable<string> {
    return this.http.put(
      `${this.customersApiUrl}/${id}`,
      customer,
      {
        responseType: 'text'
      }
    );
  }

  deleteCustomer(id: string): Observable<string> {
    return this.http.delete(
      `${this.customersApiUrl}/${id}`,
      {
        responseType: 'text'
      }
    );
  }


  // =========================
  // AUDITS
  // =========================

  getAllAudits(): Observable<any> {
    return this.http.get<any>(this.auditsApiUrl);
  }

  createAudit(audit: any): Observable<string> {
    return this.http.post(
      this.auditsApiUrl,
      audit,
      {
        responseType: 'text'
      }
    );
  }

  updateAudit(
    id: string,
    audit: any
  ): Observable<string> {
    return this.http.put(
      `${this.auditsApiUrl}/${id}`,
      audit,
      {
        responseType: 'text'
      }
    );
  }

  deleteAudit(id: string): Observable<string> {
    return this.http.delete(
      `${this.auditsApiUrl}/${id}`,
      {
        responseType: 'text'
      }
    );
  }

}