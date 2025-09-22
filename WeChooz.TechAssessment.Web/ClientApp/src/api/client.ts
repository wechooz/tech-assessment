import type {
  Course,
  Participant,
  Session,
  SessionParticipant,
  BulkEnrollResult,
  PaginatedResult,
  PaginationRequest,
  SessionSearchParams,
  SessionSearchResult
} from '../types';
import { handleAuthError } from '../utils/authErrorHandler';

const API_BASE_URL = window.location.origin;

class ApiClient {
  private baseUrl: string;

  constructor(baseUrl: string) {
    this.baseUrl = baseUrl;
  }

  async request<T>(endpoint: string, options: RequestInit = {}): Promise<T> {
    const url = `${this.baseUrl}${endpoint}`;

    const config: RequestInit = {
      headers: {
        'Content-Type': 'application/json',
        ...options.headers,
      },
      credentials: 'include',
      redirect: 'manual',
      ...options,
    };

    const response = await fetch(url, config);

    if (response.status === 302 || response.status === 301) {
      const location = response.headers.get('location');
      if (location && location.includes('/admin/login')) {
        const authError = new Error('Authentication required - please login');
        handleAuthError(authError);
        throw authError;
      }
      if (location) {
        return this.request<T>(location.replace(this.baseUrl, ''), options);
      }
    }

    if (!response.ok) {
      let errorMessage = `API Error: ${response.status} ${response.statusText}`;

      try {
        const contentType = response.headers.get('content-type');
        if (contentType && contentType.includes('application/json')) {
          const errorData = await response.json();
          if (errorData.message) {
            errorMessage = errorData.message;
          }
        }
      } catch (parseError) {

      }

      if (response.status === 401) {
        errorMessage = 'Unauthorized - please login';
        const authError = new Error(errorMessage);
        handleAuthError(authError);
      } else if (response.status === 403) {
        errorMessage = 'Forbidden - insufficient permissions';
      }
      throw new Error(errorMessage);
    }

    if (response.status === 204 || response.headers.get('content-length') === '0') {
      return undefined as T;
    }

    const contentType = response.headers.get('content-type');
    if (!contentType || !contentType.includes('application/json')) {
      const text = await response.text();
      if (!text.trim()) {
        return undefined as T;
      }
      throw new Error(`Expected JSON response but received ${contentType || 'unknown content type'}. Response: ${text.substring(0, 100)}...`);
    }

    try {
      return await response.json();
    } catch (parseError) {
      throw new Error(`Failed to parse JSON response: ${parseError instanceof Error ? parseError.message : 'Unknown error'}`);
    }
  }

  get<T>(endpoint: string): Promise<T> {
    return this.request<T>(endpoint, { method: 'GET' });
  }

  post<T>(endpoint: string, data?: unknown): Promise<T> {
    const options: RequestInit = { method: 'POST' };
    if (data) options.body = JSON.stringify(data);
    return this.request<T>(endpoint, options);
  }

  put<T>(endpoint: string, data?: unknown): Promise<T> {
    const options: RequestInit = { method: 'PUT' };
    if (data) options.body = JSON.stringify(data);
    return this.request<T>(endpoint, options);
  }

  delete<T>(endpoint: string): Promise<T> {
    return this.request<T>(endpoint, { method: 'DELETE' });
  }
}

export const apiClient = new ApiClient(API_BASE_URL);

export const coursesApi = {
  getAll: () => apiClient.get<Course[]>('/api/Course'),
  getById: (id: string) => apiClient.get<Course>(`/api/Course/${id}`),
  create: (course: Omit<Course, 'id'>) => apiClient.post<Course>('/api/Course', course),
  update: (id: string, course: Partial<Course>) => apiClient.put<Course>(`/api/Course/${id}`, course),
  delete: (id: string) => apiClient.delete<void>(`/api/Course/${id}`),
};

export const participantsApi = {
  getAll: () => apiClient.get<Participant[]>('/api/Participant'),
  getPaginated: (params: PaginationRequest) => {
    const query = new URLSearchParams({
      page: params.page.toString(),
      pageSize: params.pageSize.toString(),
      ...(params.search && { search: params.search }),
      ...(params.sortBy && { sortBy: params.sortBy }),
      ...(params.sortDirection && { sortDirection: params.sortDirection }),
      ...(params.companyFilter && { companyFilter: params.companyFilter }),
    });
    return apiClient.get<PaginatedResult<Participant>>(`/api/Participant/paginated?${query}`);
  },
  getById: (id: string) => apiClient.get<Participant>(`/api/Participant/${id}`),
  create: (participant: Omit<Participant, 'id'>) => apiClient.post<Participant>('/api/Participant', participant),
  update: (id: string, participant: Partial<Participant>) => apiClient.put<Participant>(`/api/Participant/${id}`, participant),
  checkHasSessions: (id: string) => apiClient.get<boolean>(`/api/Participant/${id}/has-sessions`),
  delete: (id: string) => apiClient.delete<void>(`/api/Participant/${id}`),
};

export const sessionsApi = {
  getAll: () => apiClient.get<Session[]>('/api/Session'),
  getById: (id: string) => apiClient.get<Session>(`/api/Session/${id}`),
  getByCourse: (courseId: string) => apiClient.get<Session[]>(`/api/Course/${courseId}/sessions`),
  create: (session: Omit<Session, 'id' | 'participantCount' | 'remainingCapacity' | 'participants' | 'availableSpots'>) => apiClient.post<Session>('/api/Session', session),
  update: (id: string, session: Partial<Session>) => apiClient.put<Session>(`/api/Session/${id}`, session),
  delete: (id: string) => apiClient.delete<void>(`/api/Session/${id}`),
  getParticipants: (sessionId: string) => apiClient.get<SessionParticipant[]>(`/api/Session/${sessionId}/participants`),
  getEnrollments: (sessionId: string) => apiClient.get<SessionParticipant[]>(`/api/Session/${sessionId}/enrollments`),
  enrollParticipant: (sessionId: string, participantId: string) => apiClient.post<void>(`/api/Session/${sessionId}/participants/${participantId}/enroll`),
  unenrollParticipant: (sessionId: string, participantId: string) => apiClient.post<void>(`/api/Session/${sessionId}/participants/${participantId}/unenroll`),
  updateParticipantStatus: (sessionId: string, participantId: string, status: string) => apiClient.put<void>(`/api/Session/${sessionId}/participants/${participantId}/status`, { status }),
  bulkEnrollParticipants: (sessionId: string, participantIds: string[]) => apiClient.post<BulkEnrollResult>(`/api/Session/${sessionId}/participants/bulk-enroll`, { participantIds }),
  getMaximumPlaces: (sessionId: string) => apiClient.get<number>(`/api/Session/${sessionId}/maximum-places`),
  getParticipantCount: (sessionId: string) => apiClient.get<number>(`/api/Session/${sessionId}/participant-count`),
  search: (params: SessionSearchParams) => {
    const queryParams = new URLSearchParams();
    if (params.searchQuery) queryParams.append('searchQuery', params.searchQuery);
    if (params.targetAudience) queryParams.append('targetAudience', params.targetAudience);
    if (params.deliveryMode) queryParams.append('deliveryMode', params.deliveryMode);
    if (params.dateFilter) queryParams.append('dateFilter', params.dateFilter);
    if (params.dateValue) queryParams.append('dateValue', params.dateValue.toISOString());
    if (params.startDate) queryParams.append('startDate', params.startDate.toISOString());
    if (params.endDate) queryParams.append('endDate', params.endDate.toISOString());
    queryParams.append('page', params.page.toString());
    queryParams.append('pageSize', params.pageSize.toString());
    return apiClient.get<SessionSearchResult>(`/api/Session/search?${queryParams}`);
  },
};