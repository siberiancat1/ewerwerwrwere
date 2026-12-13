import api from './api';
import type {
  Visit,
  CreateVisitDto,
  VisitFilters,
  PaginatedResponse,
} from '../types';

export const visitService = {
  async getVisits(filters: VisitFilters = {}): Promise<PaginatedResponse<Visit>> {
    const params = new URLSearchParams();
    if (filters.membershipId) params.append('membershipId', filters.membershipId);
    if (filters.clientId) params.append('clientId', filters.clientId);
    if (filters.dateFrom) params.append('dateFrom', filters.dateFrom);
    if (filters.dateTo) params.append('dateTo', filters.dateTo);
    if (filters.page) params.append('page', filters.page.toString());
    if (filters.pageSize) params.append('pageSize', filters.pageSize.toString());

    const response = await api.get<PaginatedResponse<Visit>>(`/visits?${params.toString()}`);
    return response.data;
  },

  async createVisit(dto: CreateVisitDto): Promise<Visit> {
    const response = await api.post<Visit>('/visits', dto);
    return response.data;
  },

  async deleteVisit(id: string): Promise<void> {
    await api.delete(`/visits/${id}`);
  },
};
