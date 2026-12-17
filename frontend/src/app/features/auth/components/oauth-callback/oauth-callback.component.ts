import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-oauth-callback',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './oauth-callback.component.html',
  styleUrl: './oauth-callback.component.css',
})

export class OAuthCallbackComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly auth = inject(AuthService);
  readonly message = signal('Completing secure sign-in…');
  readonly status = signal<'loading' | 'success' | 'error'>('loading');
  ngOnInit(): void {
    const oauthCallbackParameters = this.route.snapshot.queryParamMap;
    const selectedProvider = sessionStorage.getItem('oauth-provider') ?? '';
    const expectedOAuthState = sessionStorage.getItem('oauth-state') ?? '';
    const oauthAuthorizationCode = oauthCallbackParameters.get('code') ?? '';
    const oauthState = oauthCallbackParameters.get('state') ?? '';
    window.history.replaceState({}, document.title, '/auth/callback');
    const oauthProviderError = oauthCallbackParameters.get('error');
    sessionStorage.removeItem('oauth-provider');
    sessionStorage.removeItem('oauth-state');
    if (
      oauthProviderError ||
      !selectedProvider ||
      !oauthAuthorizationCode ||
      !oauthState ||
      !expectedOAuthState ||
      oauthState !== expectedOAuthState
    ) {
      this.status.set('error');
      this.message.set(
        'Provider sign-in could not be completed. Please try again.',
      );
      return;
    }
    this.auth
      .completeOAuth(selectedProvider, oauthAuthorizationCode, oauthState)
      .subscribe({
        next: () => {
          this.status.set('success');
          this.message.set('Signed in successfully.');
          const returnUrl = sessionStorage.getItem('auth-return-url');
          sessionStorage.removeItem('auth-return-url');
          void this.router.navigateByUrl(
            returnUrl?.startsWith('/') && !returnUrl.startsWith('//')
              ? returnUrl
              : '/dashboard',
          );
        },
        error: () => {
          this.status.set('error');
          this.message.set(
            'This sign-in link is invalid or has expired. Please start again.',
          );
        },
      });
  }
}