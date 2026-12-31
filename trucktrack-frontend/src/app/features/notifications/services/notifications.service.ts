import { HttpClient } from '@angular/common/http';
import { inject, Service, signal } from '@angular/core';
import { environment } from '../../../../environments/environment';
import { map, Observable, tap } from 'rxjs';
import { AppNotification } from '../models/notification.model';

@Service()
export class NotificationsService {
    private http= inject(HttpClient);
    private readonly baseUrl= `${environment.apiUrl}/notifications`;
    readonly unreadCount = signal(0);

    getAll(): Observable<AppNotification[]> {
        return this.http.get<AppNotification[]>(this.baseUrl);
    }

    getUnReadCount(): Observable<number> {
        return this.http.get<{unreadCount:number}>(`${this.baseUrl}/unread-count`)
        .pipe(map(response=> response.unreadCount));
    }

    markAsRead(id: number): Observable<unknown> {
        return this.http.patch(`${this.baseUrl}/${id}/read`, {})
        .pipe(tap(() => this.refreshUnReadCount()));
    }

    refreshUnReadCount(): void {
       this.getUnReadCount().subscribe({
           next: (n) => this.unreadCount.set(n),
           error: () => {}, // keep the last known value
        });
    }
}
