import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatDividerModule } from '@angular/material/divider';
import { TaxCalculatorService } from './services/tax-calculator.service';
import { IncomeTaxCalculation } from './models/tax-calculation.model';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatProgressSpinnerModule,
    MatSnackBarModule,
    MatDividerModule
  ],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class AppComponent implements OnInit {
  private fb = inject(FormBuilder);
  private taxService = inject(TaxCalculatorService);
  private snackBar = inject(MatSnackBar);

  title = 'Calculadora de Imposto de Renda';
  form!: FormGroup;
  loading = false;
  result: IncomeTaxCalculation | null = null;

  ngOnInit(): void {
    this.createForm();
  }

  private createForm(): void {
    this.form = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(3)]],
      cpf: ['', [Validators.required, Validators.pattern(/^\d{11}$/)]],
      grossSalary: ['', [Validators.required, Validators.min(0.01)]],
      numberOfDependents: [0, [Validators.required, Validators.min(0)]]
    });
  }

  formatCpf(event: Event): void {
    const input = event.target as HTMLInputElement;
    let value = input.value.replace(/\D/g, '');
    
    if (value.length > 11) {
      value = value.substring(0, 11);
    }
    
    this.form.get('cpf')?.setValue(value, { emitEvent: false });
  }

  formatCurrency(event: Event): void {
    const input = event.target as HTMLInputElement;
    const value = input.value.replace(/\D/g, '');
    const number = parseFloat(value) / 100;
    
    if (!isNaN(number)) {
      this.form.get('grossSalary')?.setValue(number, { emitEvent: false });
      input.value = this.formatToCurrency(number);
    }
  }

  formatToCurrency(value: number): string {
    return new Intl.NumberFormat('pt-BR', {
      style: 'currency',
      currency: 'BRL'
    }).format(value);
  }

  formatCpfDisplay(cpf: string): string {
    if (cpf.length !== 11) return cpf;
    return `${cpf.substring(0, 3)}.${cpf.substring(3, 6)}.${cpf.substring(6, 9)}-${cpf.substring(9, 11)}`;
  }

  calculate(): void {
    if (this.form.invalid) {
      this.snackBar.open('Por favor, preencha todos os campos corretamente', 'Fechar', {
        duration: 3000
      });
      return;
    }

    this.loading = true;
    this.result = null;

    this.taxService.calculateTax(this.form.value).subscribe({
      next: (response) => {
        this.result = response.calculation;
        this.loading = false;
      },
      error: (error) => {
        this.loading = false;
        this.snackBar.open(
          error.error?.detail || 'Erro ao calcular imposto',
          'Fechar',
          { duration: 5000 }
        );
      }
    });
  }

  reset(): void {
    this.form.reset({ numberOfDependents: 0 });
    this.result = null;
  }
}