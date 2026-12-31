import { Component, inject } from '@angular/core';
import { AuthService } from '../../../core/auth/auth.service';

@Component({
  selector: 'app-my-account',
  standalone: true,
  templateUrl: './my-account.html',
  styleUrls: ['../login/login.scss', './my-account.scss']
})
export class MyAccount {
  private readonly auth = inject(AuthService);
  readonly session = this.auth.session;

  logout(): void {
    this.auth.logout();
  }
}