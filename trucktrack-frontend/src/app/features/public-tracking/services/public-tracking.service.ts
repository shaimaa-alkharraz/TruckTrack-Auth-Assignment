import { HttpClient } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { Observable } from 'rxjs';
import { PublicTrackingInfo } from '../../driver/models/public-tracking.model';
import { environment } from '../../../../environments/environment';

@Service()
export class PublicTrackingService {
    private http = inject(HttpClient);

    getByToken(token: string): Observable<PublicTrackingInfo> {
    return this.http.get<PublicTrackingInfo>(
      `${environment.apiUrl}/trips/track/${encodeURIComponent(token)}`
    );
  }
}
//encodeURIComponent بتحمي الرابط لو الـ token فيه رموز غريبة.