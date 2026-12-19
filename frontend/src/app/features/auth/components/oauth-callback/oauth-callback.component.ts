import {
  Component,
  OnDestroy,
  OnInit,
  inject,
  signal,
  computed,
} from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { RedirectOverlayService } from '@app/shared/services/redirect-overlay.service';

type OAuthProvider = 'microsoft' | 'google' | 'github';

@Component({
  selector: 'app-oauth-callback',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './oauth-callback.component.html',
  styleUrl: './oauth-callback.component.css',
})
export class OAuthCallbackComponent implements OnInit, OnDestroy {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly auth = inject(AuthService);
  private readonly overlay = inject(RedirectOverlayService);

  readonly message = signal('Completing secure sign-in…');
  readonly status = signal<'loading' | 'success' | 'error'>('loading');
  readonly provider = signal<OAuthProvider | null>(null);
  readonly redirectSecondsRemaining = signal(3);
  readonly hasNavigated = signal(false);

  readonly providerName = computed(() => {
    const p = this.provider();
    if (!p) return 'your provider';
    return p === 'microsoft'
      ? 'Microsoft'
      : p === 'google'
        ? 'Google'
        : 'GitHub';
  });

  private countdownTimer?: ReturnType<typeof setInterval>;
  private redirectTimeout?: ReturnType<typeof setTimeout>;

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
      selectedProvider === 'google' ||
      selectedProvider === 'microsoft' ||
      selectedProvider === 'github'
    ) {
      this.provider.set(selectedProvider);
    }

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
        oauthProviderError
          ? `Sign-in with ${this.providerName()} was cancelled. Please try again.`
          : `We couldn't complete sign-in with ${this.providerName()}. Please try again.`,
      );
      return;
    }

    this.auth
      .completeOAuth(selectedProvider, oauthAuthorizationCode, oauthState)
      .subscribe({
        next: () => {
          this.status.set('success');
          this.message.set(`You're signed in with ${this.providerName()}.`);
          this.startAutoRedirect();
        },
        error: (httpError: { message?: string }) => {
          this.status.set('error');
          this.message.set(
            httpError.message ||
              'This sign-in link is invalid or has expired. Please start again.',
          );
        },
      });
  }

  // ✅ FIXED: tick every 1 second instead of 6
  private startAutoRedirect(): void {
    const returnUrl = sessionStorage.getItem('auth-return-url');
    sessionStorage.removeItem('auth-return-url');

    const targetUrl =
      returnUrl?.startsWith('/') && !returnUrl.startsWith('//')
        ? returnUrl
        : '/dashboard';

    this.countdownTimer = setInterval(() => {
      const remaining = this.redirectSecondsRemaining();
      if (remaining <= 1) {
        if (this.countdownTimer) {
          clearInterval(this.countdownTimer);
          this.countdownTimer = undefined;
        }
        this.redirectSecondsRemaining.set(0);
        this.hasNavigated.set(true);
        void this.router.navigateByUrl(targetUrl);
      } else {
        this.redirectSecondsRemaining.set(remaining - 1);
      }
    }, 1000); 
  }

  // ✅ Skip the countdown
  skipCountdown(): void {
    if (this.countdownTimer) {
      clearInterval(this.countdownTimer);
      this.countdownTimer = undefined;
    }
    this.hasNavigated.set(true);
    const returnUrl = sessionStorage.getItem('auth-return-url');
    sessionStorage.removeItem('auth-return-url');
    const targetUrl =
      returnUrl?.startsWith('/') && !returnUrl.startsWith('//')
        ? returnUrl
        : '/dashboard';
    void this.router.navigateByUrl(targetUrl);
  }

  // ✅ NEW: smooth return to sign-in with overlay
  returnToSignIn(): void {
    if (this.countdownTimer) {
      clearInterval(this.countdownTimer);
      this.countdownTimer = undefined;
    }
    if (this.redirectTimeout) {
      clearTimeout(this.redirectTimeout);
      this.redirectTimeout = undefined;
    }

    this.overlay.show('Taking you back to sign in…');

    void this.router.navigate(['/login']).finally(() => {
      requestAnimationFrame(() => {
        requestAnimationFrame(() => this.overlay.hide());
      });
    });
  }

  ngOnDestroy(): void {
    if (this.countdownTimer) clearInterval(this.countdownTimer);
    if (this.redirectTimeout) clearTimeout(this.redirectTimeout);
  }
}
