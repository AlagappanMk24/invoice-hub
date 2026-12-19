import { ApplicationRef, Injectable, inject, signal } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class RedirectOverlayService {
  private readonly appRef = inject(ApplicationRef);

  readonly visible = signal(false);
  readonly closing = signal(false);
  readonly message = signal<string | null>(null);

  private closingTimeout?: ReturnType<typeof setTimeout>;
  private shownAt = 0;

  show(message: string | null = null): void {
    if (this.closingTimeout) {
      clearTimeout(this.closingTimeout);
      this.closingTimeout = undefined;
    }
    this.message.set(message);
    this.closing.set(false);
    this.visible.set(true);
    this.shownAt = Date.now();
    // Force CD so the root template's @if block renders immediately.
    this.appRef.tick();
  }

  hide(options?: { minDisplayMs?: number; fadeMs?: number }): void {
    // const minDisplayMs = options?.minDisplayMs ?? 900;
    const minDisplayMs = options?.minDisplayMs ?? 2200;
    const fadeMs = options?.fadeMs ?? 220;

    if (!this.visible()) return;

    const elapsed = Date.now() - this.shownAt;
    const wait = Math.max(0, minDisplayMs - elapsed);

    this.closingTimeout = setTimeout(() => {
      this.closing.set(true);
      this.appRef.tick();

      this.closingTimeout = setTimeout(() => {
        this.visible.set(false);
        this.closing.set(false);
        this.closingTimeout = undefined;
        this.appRef.tick();
      }, fadeMs);
    }, wait);
  }
}
