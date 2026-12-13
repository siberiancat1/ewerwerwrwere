// Enums
export enum ClientStatus {
  Active = 'Active',
  Inactive = 'Inactive',
  Blocked = 'Blocked',
}

export enum MembershipType {
  Monthly = 'Monthly',
  Quarterly = 'Quarterly',
  HalfYearly = 'HalfYearly',
  Yearly = 'Yearly',
  Single = 'Single',
}

export enum MembershipStatus {
  Active = 'Active',
  Expired = 'Expired',
  Completed = 'Completed',
  Frozen = 'Frozen',
}

// Entities
export interface Client {
  id: string;
  fullName: string;
  phone: string;
  email: string;
  registrationDate: string;
  status: ClientStatus;
  memberships?: Membership[];
}

export interface Membership {
  id: string;
  type: MembershipType;
  startDate: string;
  endDate: string;
  totalVisits: number;
  usedVisits: number;
  status: MembershipStatus;
  clientId: string;
  client?: Client;
  visits?: Visit[];
}

export interface Visit {
  id: string;
  membershipId: string;
  dateTime: string;
  trainer: string | null;
  userId: string;
  membership?: Membership;
}

// DTOs
export interface CreateClientDto {
  fullName: string;
  phone: string;
  email: string;
  status: ClientStatus;
}

export interface UpdateClientDto {
  fullName: string;
  phone: string;
  email: string;
  status: ClientStatus;
}

export interface CreateMembershipDto {
  type: MembershipType;
  startDate: string;
  totalVisits: number;
  clientId: string;
}

export interface RenewMembershipDto {
  membershipId: string;
  newEndDate: string;
  additionalVisits: number;
}

export interface CreateVisitDto {
  membershipId: string;
  trainer: string | null;
  userId: string;
}

// API Response types
export interface PaginatedResponse<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
}

export interface ApiResponse<T> {
  success: boolean;
  data: T;
  message?: string;
  errors?: string[];
}

export interface ClientFilters {
  search?: string;
  status?: ClientStatus | null;
  page?: number;
  pageSize?: number;
}

export interface MembershipFilters {
  clientId?: string;
  status?: MembershipStatus | null;
  page?: number;
  pageSize?: number;
}

export interface VisitFilters {
  membershipId?: string;
  clientId?: string;
  dateFrom?: string;
  dateTo?: string;
  page?: number;
  pageSize?: number;
}
