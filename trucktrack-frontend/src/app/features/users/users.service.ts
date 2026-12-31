import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { map } from 'rxjs';
import { environment } from '../../../environments/environment';
export interface RoleOption {
   id: number;
    name: string 
  }
export interface UserRow {
  id: number; 
  fullName: string; 
  email: string; 
  phoneNumber: string;
  roleId: number | null; 
  role: string; 
  isActive: boolean;
  licenceNumber: string | null;
   licenceExpiry: string | null;
}
export interface UsersPage { 
  items: UserRow[]; 
  totalCount: number | null
}
export interface UserQuery {
   page: number;
    pageSize: number; 
    search: string;
    roleId: string;
    isActive: string; 
    sortBy: string; 
    sortDir: string 
}
export interface CreateUserRequest {
  fullName: string; 
  email: string; 
  phoneNumber: string; 
  roleId: number;
  temporaryPassword: string; 
  licenceNumber?: string; 
  licenceExpiry?: string;
}

function object(value: unknown): Record<string, unknown> {
  if (!value || typeof value !== 'object' || Array.isArray(value)) throw new Error('Unexpected API response. Check Swagger.');
  return value as Record<string, unknown>;
}

function str(value: unknown): string {
  return typeof value === 'string' ? value : ''; 
}

function asUser(value: unknown): UserRow {
  const u = object(value);
  if (typeof u['id'] !== 'number' || typeof u['fullName'] !== 'string' || typeof u['email'] !== 'string' || typeof u['isActive'] !== 'boolean') throw new Error('Unexpected user response. Check the user DTO in Swagger.');
  const roleObject = u['role'] && typeof u['role'] === 'object' ? object(u['role']) : {};
  const roleId = u['roleId'] ?? roleObject['id'];
  return { id:u['id'], fullName:u['fullName'], email:u['email'], phoneNumber:str(u['phoneNumber']),
    roleId:typeof roleId === 'number' ? roleId : null,
    role:str(u['role']) || str(u['roleName']) || str(roleObject['name']), isActive:u['isActive'],
    licenceNumber:str(u['licenceNumber']) || null, licenceExpiry:str(u['licenceExpiry']) || null };
}
@Injectable({providedIn:'root'})
export class UsersService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  roles() { 
    return this.http.get<unknown>(`${this.apiUrl}/roles`).pipe(map(value => {
    const rows = Array.isArray(value) ? value : object(value)['items'];
    if (!Array.isArray(rows)) throw new Error('Unexpected roles response. Check Swagger.');
    return rows.map((value): RoleOption => {
      const r = object(value); const name = str(r['name']) || str(r['roleName']);
      if (typeof r['id'] !== 'number' || !name) throw new Error('Unexpected role DTO. Check Swagger.');
      return {id:r['id'], name};
    });
  }));
 }

  list(query: UserQuery) {
    let params = new HttpParams().set('page',query.page).set('pageSize',query.pageSize).set('sortBy',query.sortBy).set('sortDir',query.sortDir);
    if (query.search.trim()) params=params.set('search',query.search.trim());
    if (query.roleId) params=params.set('roleId',query.roleId);
    if (query.isActive) params=params.set('isActive',query.isActive);
    return this.http.get<unknown>(`${this.apiUrl}/users`,{params}).pipe(map(value => {
      const p=Array.isArray(value) ? {items:value,totalCount:value.length} : object(value);
      if (!Array.isArray(p['items'])) throw new Error('Unexpected users list. Check Swagger.');
      return {items:p['items'].map(asUser),totalCount:typeof p['totalCount']==='number' ? p['totalCount'] : null} as UsersPage;
    }));
  }

  get(id:number) { 
    return this.http.get<unknown>(`${this.apiUrl}/users/${id}`).pipe(map(asUser)); 
  }

create(request: CreateUserRequest) {
  return this.http.post<unknown>(
    `${this.apiUrl}/auth/create-account`,
    {
      fullName: request.fullName,
      email: request.email,
      phoneNumber: request.phoneNumber,
      password: request.temporaryPassword,
      roleId: request.roleId
    }
  );
}
  changeRole(id:number, roleId:number) { 
    return this.http.put<unknown>(`${this.apiUrl}/users/${id}/role`,{roleId}); 
  }

  changeActive(id:number,isActive:boolean) { 
    return this.http.put<unknown>(`${this.apiUrl}/users/${id}/active`,{isActive}); 
  }
}

export function usersError(error:unknown):string {
  if (error instanceof HttpErrorResponse) {
    const body=error.error;
    if (body && typeof body==='object') {
      if (typeof body.detail==='string') return body.detail;
      if (typeof body.message==='string') return body.message;
      if (body.errors && typeof body.errors==='object') { const messages=Object.values(body.errors).flat().filter(x=>typeof x==='string'); if(messages.length) return messages.join(' '); }
    }
    if(error.status===409) return 'Conflict: check duplicate email or an active driver trip.';
    if(error.status===403) return 'Administrator access is required.';
    if(error.status===0 || error.status===502) return 'Cannot connect to the API. Check that the backend is running.';
    return `Request failed (${error.status}). Check Swagger for the API contract.`;
  }
  return error instanceof Error ? error.message : 'Something went wrong.';
}
