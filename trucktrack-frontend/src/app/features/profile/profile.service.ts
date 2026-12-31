import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../../../environments/environment';
export interface ProfileData {
  fullName: string;
  email: string;
  phoneNumber: string;
  photoUrl?: string | null;
  licenceNumber?: string | null;
  licenceExpiry?: string | null;
}
export interface UpdateProfileRequest {
  fullName: string;
  phoneNumber: string;
  licenceNumber?: string | null;
  licenceExpiry?: string | null;
}
@Injectable({ providedIn: 'root' })
export class ProfileService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/users/me`;

  get(){
     return this.http.get<ProfileData>(this.apiUrl);
   }

  update(request: UpdateProfileRequest) {
    return this.http.put<unknown>(this.apiUrl, request);
  }
  
  upload(file: File) {
    const body = new FormData();
    body.append('file', file); // Match the multipart field name in Swagger.
    return this.http.post<unknown>(`${this.apiUrl}/photo`, body);
  }
}
