
export interface Society {
  id: number;
  name: string;
  address: string;
  city: string;
  phone: string;
  fax: string;
  email: string;
  website: string;
  regNo: string;
  interestDividend: number;
  interestOD: number;
  interestCD: number;
  interestLoan: number;
  interestEmergencyLoan: number;
  interestLAS: number;
  limitShare: number;
  limitLoan: number;
  limitEmergencyLoan: number;
  chBounceChargeAmount: number;
  chBounceChargeMode: string;
  createdAt: Date;
}

export interface CreateSociety {
  name: string;
  address: string;
  city: string;
  phone: string;
  fax: string;
  email: string;
  website: string;
  regNo: string;
  interestDividend: number;
  interestOD: number;
  interestCD: number;
  interestLoan: number;
  interestEmergencyLoan: number;
  interestLAS: number;
  limitShare: number;
  limitLoan: number;
  limitEmergencyLoan: number;
  chBounceChargeAmount: number;
  chBounceChargeMode: string;
}
