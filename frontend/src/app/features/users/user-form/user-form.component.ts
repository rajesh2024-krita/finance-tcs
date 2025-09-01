
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-user-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  template: `
    <div class="container mx-auto px-4 py-8">
      <div class="max-w-4xl mx-auto">
        <h1 class="text-2xl font-bold text-gray-900 mb-6">Create User</h1>
        
        <form [formGroup]="userForm" class="space-y-6">
          <div class="card">
            <h2 class="text-lg font-medium text-gray-900 mb-4">Basic Information</h2>
            
            <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label class="form-label">EDP No</label>
                <input type="text" formControlName="edpNo" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Name *</label>
                <input type="text" formControlName="name" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Role *</label>
                <select formControlName="role" class="form-input">
                  <option value="">Select Role</option>
                  <option value="SocietyAdmin">Society Admin</option>
                  <option value="User">User</option>
                  <option value="Member">Member</option>
                </select>
              </div>
              
              <div>
                <label class="form-label">Designation</label>
                <input type="text" formControlName="designation" class="form-input">
              </div>
              
              <div class="md:col-span-2">
                <label class="form-label">Office Address</label>
                <textarea formControlName="addressO" rows="2" class="form-input"></textarea>
              </div>
              
              <div class="md:col-span-2">
                <label class="form-label">Residential Address</label>
                <textarea formControlName="addressR" rows="2" class="form-input"></textarea>
              </div>
              
              <div>
                <label class="form-label">Office Phone</label>
                <input type="text" formControlName="phoneO" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Residential Phone</label>
                <input type="text" formControlName="phoneR" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Mobile</label>
                <input type="text" formControlName="mobile" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Email</label>
                <input type="email" formControlName="email" class="form-input">
              </div>
            </div>
          </div>

          <div class="card">
            <h2 class="text-lg font-medium text-gray-900 mb-4">Login Credentials</h2>
            
            <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label class="form-label">Username *</label>
                <input type="text" formControlName="username" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Password *</label>
                <input type="password" formControlName="password" class="form-input">
              </div>
              
              <div class="md:col-span-2">
                <label class="form-label">Confirm Password *</label>
                <input type="password" formControlName="confirmPassword" class="form-input">
              </div>
            </div>
          </div>

          <div class="flex justify-end space-x-4">
            <a routerLink="/users" class="btn btn-secondary">Cancel</a>
            <button type="submit" [disabled]="userForm.invalid" class="btn btn-primary">Save User</button>
          </div>
        </form>
      </div>
    </div>
  `
})
export class UserFormComponent {
  userForm: FormGroup;

  constructor(private fb: FormBuilder) {
    this.userForm = this.fb.group({
      edpNo: [''],
      name: ['', [Validators.required]],
      role: ['', [Validators.required]],
      designation: [''],
      addressO: [''],
      addressR: [''],
      phoneO: [''],
      phoneR: [''],
      mobile: [''],
      email: ['', [Validators.email]],
      username: ['', [Validators.required]],
      password: ['', [Validators.required, Validators.minLength(6)]],
      confirmPassword: ['', [Validators.required]]
    });
  }
}
