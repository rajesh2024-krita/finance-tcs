
export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  role: string;
  name: string;
  societyId?: number;
}

export interface User {
  username: string;
  role: string;
  name: string;
  societyId?: number;
}
