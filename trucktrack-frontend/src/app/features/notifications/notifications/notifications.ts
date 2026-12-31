import { Component, computed, inject, signal } from '@angular/core';
import { NotificationsService } from '../services/notifications.service';
import { AppNotification } from '../models/notification.model';
import { DatePipe } from '@angular/common';

@Component({
  imports: [DatePipe],
  selector: 'app-notifications',
  templateUrl: './notifications.html',
   styles: [`
    .filters { display: flex; gap: 8px; }
    .filters button.active { border-color: #19e5ca; color: #19e5ca; }
    .note { display: flex; align-items: flex-start; gap: 12px; padding: 14px 18px; border-top: 1px solid #223647; }
    .note.unread { background: #112a3a; }
    .note .body { flex: 1; min-width: 0; }
    .note p { margin: 4px 0; color: #b6c7d6; }
    .unreaddot { width: 8px; height: 8px; margin-top: 7px; border-radius: 50%; background: transparent; flex: none; }
    .note.unread .unreaddot { background: #19e5ca; box-shadow: 0 0 8px #19e5ca; }
    .err { color: #ff6a79; display: block; padding: 0 18px 12px; }
  `],
})
export class Notifications {
  private service= inject(NotificationsService);


  items = signal<AppNotification[]>([]);
  loading = signal(true);
  error = signal<string | null>(null);
  actionError = signal<string | null>(null);
  filter = signal<'all' | 'unread'>('all');

  unreadCount = computed(() => this.items().filter((n) => !n.isRead).length);

  visible = computed(() =>
    this.filter() === 'unread' ? this.items().filter((n) => !n.isRead) : this.items()
  );

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);

    this.service.getAll().subscribe({
      next: (list) => {
        // newest first
        const sorted = [...list].sort(
          (a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime()
        );
        this.items.set(sorted);
        this.loading.set(false);
        this.service.refreshUnReadCount();
      },
      error: () => {
        this.error.set('Could not load notifications. Please try again.');
        this.loading.set(false);
      },
    });
  }

  markRead(n: AppNotification): void {
    if (n.isRead) return;
    this.actionError.set(null);

    this.service.markAsRead(n.id).subscribe({
      next: () =>
        // update the one item locally instead of reloading the whole list
        this.items.update((list) =>
          list.map((x) => (x.id === n.id ? { ...x, isRead: true } : x))
        ),
      error: () => this.actionError.set('Could not mark the notification as read.'),
    });
  }
}
