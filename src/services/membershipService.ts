import api from './api';
import type {
  Membership,
  CreateMembershipDto,
  RenewMembershipDto,
  MembershipFilters,
  PaginatedResponse,
} from '../types';

export const membershipService = {
  async getMemberships(filters: MembershipFilters = {}): Promise<PaginatedResponse<Membership>> {
    const params = new URLSearchParams();
    if (filters.clientId) params.append('clientId', filters.clientId);
    if (filters.status) params.append('status', filters.status);
    if (filters.page) params.append('page', filters.page.toString());
    if (filters.pageSize) params.append('pageSize', filters.pageSize.toString());

    const response = await api.get<PaginatedResponse<Membership>>(`/memberships?${params.toString()}`);
    return response.data;
  },

  async getMembershipById(id: string): Promise<Membership> {
    const response = await api.get<Membership>(`/memberships/${id}`);
    return response.data;
  },

  async createMembership(dto: CreateMembershipDto): Promise<Membership> {
    const response = await api.post<Membership>('/memberships', dto);
    return response.data;
  },

  async renewMembership(dto: RenewMembershipDto): Promise<Membership> {
    const response = await api.post<Membership>('/memberships/renew', dto);
    return response.data;
  },

  async freezeMembership(id: string): Promise<Membership> {
    const response = await api.post<Membership>(`/memberships/${id}/freeze`);
    return response.data;
  },

  async unfreezeMembership(id: string): Promise<Membership> {
    const response = await api.post<Membership>(`/memberships/${id}/unfreeze`);
    return response.data;
  },
};
