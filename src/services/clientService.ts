import api from './api';
import type {
  Client,
  CreateClientDto,
  UpdateClientDto,
  ClientFilters,
  PaginatedResponse,
} from '../types';

export const clientService = {
  async getClients(filters: ClientFilters = {}): Promise<PaginatedResponse<Client>> {
    const params = new URLSearchParams();
    if (filters.search) params.append('search', filters.search);
    if (filters.status) params.append('status', filters.status);
    if (filters.page) params.append('page', filters.page.toString());
    if (filters.pageSize) params.append('pageSize', filters.pageSize.toString());

    const response = await api.get<PaginatedResponse<Client>>(`/clients?${params.toString()}`);
    return response.data;
  },

  async getClientById(id: string): Promise<Client> {
    const response = await api.get<Client>(`/clients/${id}`);
    return response.data;
  },

  async createClient(dto: CreateClientDto): Promise<Client> {
    const response = await api.post<Client>('/clients', dto);
    return response.data;
  },

  async updateClient(id: string, dto: UpdateClientDto): Promise<Client> {
    const response = await api.put<Client>(`/clients/${id}`, dto);
    return response.data;
  },

  async deleteClient(id: string): Promise<void> {
    await api.delete(`/clients/${id}`);
  },
};
