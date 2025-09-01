
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-member-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  template: `
    <div class="container mx-auto px-4 py-8">
      <div class="max-w-6xl mx-auto">
        <h1 class="text-2xl font-bold text-gray-900 mb-6">Create Member</h1>
        
        <form [formGroup]="memberForm" class="space-y-6">
          <div class="card">
            <h2 class="text-lg font-medium text-gray-900 mb-4">Personal Information</h2>
            
            <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
              <div>
                <label class="form-label">Member No (Auto-generated)</label>
                <input type="text" readonly class="form-input bg-gray-100" placeholder="MEM_001">
              </div>
              
              <div>
                <label class="form-label">Name *</label>
                <input type="text" formControlName="name" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Father/Husband Name</label>
                <input type="text" formControlName="fatherHusbandName" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Date of Birth</label>
                <input type="date" formControlName="dob" class="form-input">
              </div>
              
              <div>
                <label class="form-label">DOJ Society</label>
                <input type="date" formControlName="dojSociety" class="form-input">
              </div>
              
              <div>
                <label class="form-label">DOJ Organization</label>
                <input type="date" formControlName="dojOrg" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Email</label>
                <input type="email" formControlName="email" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Mobile</label>
                <input type="text" formControlName="mobile" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Office Phone</label>
                <input type="text" formControlName="phoneOffice" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Residential Phone</label>
                <input type="text" formControlName="phoneRes" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Designation</label>
                <input type="text" formControlName="designation" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Branch</label>
                <input type="text" formControlName="branch" class="form-input">
              </div>
            </div>
          </div>

          <div class="card">
            <h2 class="text-lg font-medium text-gray-900 mb-4">Address Information</h2>
            
            <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label class="form-label">Office Address</label>
                <textarea formControlName="officeAddress" rows="3" class="form-input"></textarea>
              </div>
              
              <div>
                <label class="form-label">Residence Address</label>
                <textarea formControlName="residenceAddress" rows="3" class="form-input"></textarea>
              </div>
              
              <div>
                <label class="form-label">City</label>
                <input type="text" formControlName="city" class="form-input">
              </div>
            </div>
          </div>

          <div class="card">
            <h2 class="text-lg font-medium text-gray-900 mb-4">Nominee & Financial Information</h2>
            
            <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
              <div>
                <label class="form-label">Nominee</label>
                <input type="text" formControlName="nominee" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Nominee Relation</label>
                <input type="text" formControlName="nomineeRelation" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Opening Balance</label>
                <input type="number" step="0.01" formControlName="openingBalanceValue" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Balance Type</label>
                <select formControlName="openingBalanceType" class="form-input">
                  <option value="">Select Type</option>
                  <option value="Cr">Credit (Cr)</option>
                  <option value="Dr">Debit (Dr)</option>
                  <option value="CD">CD</option>
                </select>
              </div>
            </div>
          </div>

          <div class="card">
            <h2 class="text-lg font-medium text-gray-900 mb-4">Bank Details</h2>
            
            <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
              <div>
                <label class="form-label">Bank Name</label>
                <input type="text" formControlName="bankName" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Payable At</label>
                <input type="text" formControlName="payableAt" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Account No</label>
                <input type="text" formControlName="accountNo" class="form-input">
              </div>
            </div>
          </div>

          <div class="card">
            <h2 class="text-lg font-medium text-gray-900 mb-4">Status & Deductions</h2>
            
            <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label class="form-label">Status</label>
                <select formControlName="status" class="form-input">
                  <option value="Active">Active</option>
                  <option value="Deactive">Deactive</option>
                </select>
              </div>
              
              <div>
                <label class="form-label">Status Date</label>
                <input type="date" formControlName="statusDate" class="form-input">
              </div>
              
              <div class="md:col-span-2">
                <label class="form-label">Deductions (Multi-select)</label>
                <div class="grid grid-cols-2 md:grid-cols-4 gap-2 mt-2">
                  <label class="flex items-center">
                    <input type="checkbox" value="Share" class="mr-2">
                    Share
                  </label>
                  <label class="flex items-center">
                    <input type="checkbox" value="Withdrawal" class="mr-2">
                    Withdrawal
                  </label>
                  <label class="flex items-center">
                    <input type="checkbox" value="G Loan Instalment" class="mr-2">
                    G Loan Instalment
                  </label>
                  <label class="flex items-center">
                    <input type="checkbox" value="E Loan Instalment" class="mr-2">
                    E Loan Instalment
                  </label>
                </div>
              </div>
            </div>
          </div>

          <div class="card">
            <h2 class="text-lg font-medium text-gray-900 mb-4">File Uploads</h2>
            
            <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label class="form-label">Photo Upload</label>
                <input type="file" accept="image/*" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Signature Upload</label>
                <input type="file" accept="image/*" class="form-input">
              </div>
            </div>
          </div>

          <div class="flex justify-end space-x-4">
            <a routerLink="/members" class="btn btn-secondary">Cancel</a>
            <button type="submit" [disabled]="memberForm.invalid" class="btn btn-primary">Save Member</button>
          </div>
        </form>
      </div>
    </div>
  `
})
export class MemberFormComponent {
  memberForm: FormGroup;

  constructor(private fb: FormBuilder) {
    this.memberForm = this.fb.group({
      name: ['', [Validators.required]],
      fatherHusbandName: [''],
      dob: [''],
      dojSociety: [''],
      dojOrg: [''],
      email: ['', [Validators.email]],
      mobile: [''],
      phoneOffice: [''],
      phoneRes: [''],
      designation: [''],
      branch: [''],
      officeAddress: [''],
      residenceAddress: [''],
      city: [''],
      nominee: [''],
      nomineeRelation: [''],
      openingBalanceValue: [0, [Validators.min(0)]],
      openingBalanceType: [''],
      bankName: [''],
      payableAt: [''],
      accountNo: [''],
      status: ['Active'],
      statusDate: ['']
    });
  }
}
