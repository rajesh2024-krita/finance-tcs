
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { User } from '../../core/models/auth.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="min-h-screen bg-gray-100">
      <!-- Navigation -->
      <nav class="bg-white shadow">
        <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div class="flex justify-between h-16">
            <div class="flex">
              <div class="flex-shrink-0 flex items-center">
                <h1 class="text-xl font-bold text-gray-900">Fintcs</h1>
              </div>
              <div class="hidden sm:ml-6 sm:flex sm:space-x-8">
                <a routerLink="/dashboard" 
                   class="border-indigo-500 text-gray-900 inline-flex items-center px-1 pt-1 border-b-2 text-sm font-medium">
                  Dashboard
                </a>
                <a *ngIf="canAccess(['SuperAdmin'])" 
                   routerLink="/societies" 
                   class="border-transparent text-gray-500 hover:border-gray-300 hover:text-gray-700 inline-flex items-center px-1 pt-1 border-b-2 text-sm font-medium">
                  Societies
                </a>
                <a *ngIf="canAccess(['SuperAdmin', 'SocietyAdmin'])" 
                   routerLink="/users" 
                   class="border-transparent text-gray-500 hover:border-gray-300 hover:text-gray-700 inline-flex items-center px-1 pt-1 border-b-2 text-sm font-medium">
                  Users
                </a>
                <a *ngIf="canAccess(['SuperAdmin', 'SocietyAdmin'])" 
                   routerLink="/members" 
                   class="border-transparent text-gray-500 hover:border-gray-300 hover:text-gray-700 inline-flex items-center px-1 pt-1 border-b-2 text-sm font-medium">
                  Members
                </a>
                <a *ngIf="canAccess(['SuperAdmin', 'SocietyAdmin', 'User'])" 
                   routerLink="/loans" 
                   class="border-transparent text-gray-500 hover:border-gray-300 hover:text-gray-700 inline-flex items-center px-1 pt-1 border-b-2 text-sm font-medium">
                  Loans
                </a>
                <a *ngIf="canAccess(['SuperAdmin', 'SocietyAdmin'])" 
                   routerLink="/monthly-demand" 
                   class="border-transparent text-gray-500 hover:border-gray-300 hover:text-gray-700 inline-flex items-center px-1 pt-1 border-b-2 text-sm font-medium">
                  Monthly Demand
                </a>
                <a *ngIf="canAccess(['SuperAdmin', 'SocietyAdmin'])" 
                   routerLink="/vouchers" 
                   class="border-transparent text-gray-500 hover:border-gray-300 hover:text-gray-700 inline-flex items-center px-1 pt-1 border-b-2 text-sm font-medium">
                  Vouchers
                </a>
                <a *ngIf="canAccess(['SuperAdmin', 'SocietyAdmin', 'User'])" 
                   routerLink="/reports/loans" 
                   class="border-transparent text-gray-500 hover:border-gray-300 hover:text-gray-700 inline-flex items-center px-1 pt-1 border-b-2 text-sm font-medium">
                  Reports
                </a>
              </div>
            </div>
            <div class="flex items-center">
              <div class="flex-shrink-0">
                <span class="text-gray-700 mr-4">Welcome, {{ currentUser?.name }}</span>
                <button (click)="logout()" 
                        class="bg-indigo-600 hover:bg-indigo-700 text-white px-4 py-2 rounded-md text-sm font-medium">
                  Logout
                </button>
              </div>
            </div>
          </div>
        </div>
      </nav>

      <!-- Main Content -->
      <main class="max-w-7xl mx-auto py-6 sm:px-6 lg:px-8">
        <div class="px-4 py-6 sm:px-0">
          <h2 class="text-2xl font-bold text-gray-900 mb-6">Dashboard</h2>
          
          <!-- Role-based Dashboard Content -->
          <div *ngIf="currentUser?.role === 'SuperAdmin'" class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
            <div class="card">
              <h3 class="text-lg font-medium text-gray-900 mb-2">System Overview</h3>
              <p class="text-gray-600">Manage all societies, users, and system settings</p>
              <a routerLink="/societies" class="btn btn-primary mt-4 inline-block">Manage Societies</a>
            </div>
            <div class="card">
              <h3 class="text-lg font-medium text-gray-900 mb-2">User Management</h3>
              <p class="text-gray-600">Create and manage system users</p>
              <a routerLink="/users" class="btn btn-primary mt-4 inline-block">Manage Users</a>
            </div>
            <div class="card">
              <h3 class="text-lg font-medium text-gray-900 mb-2">Reports</h3>
              <p class="text-gray-600">View system-wide reports and analytics</p>
              <a routerLink="/reports/loans" class="btn btn-primary mt-4 inline-block">View Reports</a>
            </div>
          </div>

          <div *ngIf="currentUser?.role === 'SocietyAdmin'" class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
            <div class="card">
              <h3 class="text-lg font-medium text-gray-900 mb-2">Society Management</h3>
              <p class="text-gray-600">Manage your society information and settings</p>
              <a routerLink="/societies/{{currentUser?.societyId}}/edit" class="btn btn-primary mt-4 inline-block">Edit Society</a>
            </div>
            <div class="card">
              <h3 class="text-lg font-medium text-gray-900 mb-2">Members</h3>
              <p class="text-gray-600">Manage society members</p>
              <a routerLink="/members" class="btn btn-primary mt-4 inline-block">Manage Members</a>
            </div>
            <div class="card">
              <h3 class="text-lg font-medium text-gray-900 mb-2">Loans</h3>
              <p class="text-gray-600">Process and manage loans</p>
              <a routerLink="/loans" class="btn btn-primary mt-4 inline-block">Manage Loans</a>
            </div>
            <div class="card">
              <h3 class="text-lg font-medium text-gray-900 mb-2">Monthly Demand</h3>
              <p class="text-gray-600">Process monthly demand calculations</p>
              <a routerLink="/monthly-demand" class="btn btn-primary mt-4 inline-block">Process Demand</a>
            </div>
            <div class="card">
              <h3 class="text-lg font-medium text-gray-900 mb-2">Vouchers</h3>
              <p class="text-gray-600">Create and manage vouchers</p>
              <a routerLink="/vouchers" class="btn btn-primary mt-4 inline-block">Manage Vouchers</a>
            </div>
          </div>

          <div *ngIf="currentUser?.role === 'User'" class="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div class="card">
              <h3 class="text-lg font-medium text-gray-900 mb-2">Society Information</h3>
              <p class="text-gray-600">View society details and information</p>
              <a routerLink="/societies/{{currentUser?.societyId}}" class="btn btn-primary mt-4 inline-block">View Society</a>
            </div>
            <div class="card">
              <h3 class="text-lg font-medium text-gray-900 mb-2">Loan Reports</h3>
              <p class="text-gray-600">View loan reports and status</p>
              <a routerLink="/reports/loans" class="btn btn-primary mt-4 inline-block">View Reports</a>
            </div>
          </div>

          <div *ngIf="currentUser?.role === 'Member'" class="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div class="card">
              <h3 class="text-lg font-medium text-gray-900 mb-2">My Profile</h3>
              <p class="text-gray-600">View and update your member profile</p>
              <button class="btn btn-primary mt-4">View Profile</button>
            </div>
            <div class="card">
              <h3 class="text-lg font-medium text-gray-900 mb-2">My Loans</h3>
              <p class="text-gray-600">View your loan history and status</p>
              <button class="btn btn-primary mt-4">View Loans</button>
            </div>
          </div>
        </div>
      </main>
    </div>
  `
})
export class DashboardComponent implements OnInit {
  currentUser: User | null = null;

  constructor(private authService: AuthService) {}

  ngOnInit(): void {
    this.authService.currentUser$.subscribe(user => {
      this.currentUser = user;
    });
  }

  canAccess(roles: string[]): boolean {
    return this.authService.hasRole(roles);
  }

  logout(): void {
    this.authService.logout();
  }
}
