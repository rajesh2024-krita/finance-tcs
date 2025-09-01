
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-society-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  template: `
    <div class="container mx-auto px-4 py-8">
      <div class="max-w-4xl mx-auto">
        <h1 class="text-2xl font-bold text-gray-900 mb-6">Create Society</h1>
        
        <form [formGroup]="societyForm" class="space-y-6">
          <div class="card">
            <h2 class="text-lg font-medium text-gray-900 mb-4">Basic Information</h2>
            
            <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label class="form-label">Name *</label>
                <input type="text" formControlName="name" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Registration No</label>
                <input type="text" formControlName="regNo" class="form-input">
              </div>
              
              <div class="md:col-span-2">
                <label class="form-label">Address</label>
                <textarea formControlName="address" rows="3" class="form-input"></textarea>
              </div>
              
              <div>
                <label class="form-label">City</label>
                <input type="text" formControlName="city" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Phone</label>
                <input type="text" formControlName="phone" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Fax</label>
                <input type="text" formControlName="fax" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Email</label>
                <input type="email" formControlName="email" class="form-input">
              </div>
              
              <div class="md:col-span-2">
                <label class="form-label">Website</label>
                <input type="url" formControlName="website" class="form-input">
              </div>
            </div>
          </div>

          <div class="card">
            <h2 class="text-lg font-medium text-gray-900 mb-4">Interest Rates (%)</h2>
            
            <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
              <div>
                <label class="form-label">Dividend</label>
                <input type="number" step="0.01" formControlName="interestDividend" class="form-input">
              </div>
              
              <div>
                <label class="form-label">OD</label>
                <input type="number" step="0.01" formControlName="interestOD" class="form-input">
              </div>
              
              <div>
                <label class="form-label">CD</label>
                <input type="number" step="0.01" formControlName="interestCD" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Loan</label>
                <input type="number" step="0.01" formControlName="interestLoan" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Emergency Loan</label>
                <input type="number" step="0.01" formControlName="interestEmergencyLoan" class="form-input">
              </div>
              
              <div>
                <label class="form-label">LAS</label>
                <input type="number" step="0.01" formControlName="interestLAS" class="form-input">
              </div>
            </div>
          </div>

          <div class="card">
            <h2 class="text-lg font-medium text-gray-900 mb-4">Limits</h2>
            
            <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
              <div>
                <label class="form-label">Share</label>
                <input type="number" step="0.01" formControlName="limitShare" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Loan</label>
                <input type="number" step="0.01" formControlName="limitLoan" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Emergency Loan</label>
                <input type="number" step="0.01" formControlName="limitEmergencyLoan" class="form-input">
              </div>
            </div>
          </div>

          <div class="card">
            <h2 class="text-lg font-medium text-gray-900 mb-4">Ch Bounce Charge</h2>
            
            <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label class="form-label">Amount</label>
                <input type="number" step="0.01" formControlName="chBounceChargeAmount" class="form-input">
              </div>
              
              <div>
                <label class="form-label">Mode</label>
                <select formControlName="chBounceChargeMode" class="form-input">
                  <option value="">Select Mode</option>
                  <option value="Excess Provision">Excess Provision</option>
                  <option value="Cash">Cash</option>
                  <option value="HDFC Bank">HDFC Bank</option>
                  <option value="Inverter">Inverter</option>
                </select>
              </div>
            </div>
          </div>

          <div class="flex justify-end space-x-4">
            <a routerLink="/societies" class="btn btn-secondary">Cancel</a>
            <button type="submit" [disabled]="societyForm.invalid" class="btn btn-primary">Save Society</button>
          </div>
        </form>
      </div>
    </div>
  `
})
export class SocietyFormComponent {
  societyForm: FormGroup;

  constructor(private fb: FormBuilder) {
    this.societyForm = this.fb.group({
      name: ['', [Validators.required]],
      regNo: [''],
      address: [''],
      city: [''],
      phone: [''],
      fax: [''],
      email: ['', [Validators.email]],
      website: [''],
      interestDividend: [0, [Validators.min(0)]],
      interestOD: [0, [Validators.min(0)]],
      interestCD: [0, [Validators.min(0)]],
      interestLoan: [0, [Validators.min(0)]],
      interestEmergencyLoan: [0, [Validators.min(0)]],
      interestLAS: [0, [Validators.min(0)]],
      limitShare: [0, [Validators.min(0)]],
      limitLoan: [0, [Validators.min(0)]],
      limitEmergencyLoan: [0, [Validators.min(0)]],
      chBounceChargeAmount: [0, [Validators.min(0)]],
      chBounceChargeMode: ['']
    });
  }
}
