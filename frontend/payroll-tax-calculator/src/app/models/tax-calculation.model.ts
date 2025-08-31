export interface EmployeeInfo {
  name: string;
  cpf: string;
  numberOfDependents: number;
}

export interface IncomeTaxCalculation {
  employee: EmployeeInfo;
  grossSalary: number;
  inssDeduction: number;
  dependentsDeduction: number;
  taxableIncome: number;
  taxRate: number;
  taxDeduction: number;
  incomeTax: number;
  netSalary: number;
  calculatedAt: Date;
}

export interface CalculateTaxRequest {
  name: string;
  cpf: string;
  grossSalary: number;
  numberOfDependents: number;
}

export interface CalculateTaxResponse {
  calculation: IncomeTaxCalculation;
}