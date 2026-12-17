import { Component, OnInit, OnDestroy, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AppState, ngrxStore } from '@app/state/ngrx-store';
import { CompanyProfile } from '@app/types/customer';
import {
  LucideBuilding2,
  LucideSave,
  LucideCircleCheck,
  LucideLandmark,
} from '@lucide/angular';

@Component({
  selector: 'app-company-manager',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    LucideBuilding2,
    LucideSave,
    LucideCircleCheck,
    LucideLandmark,
  ],
  templateUrl: './company-manager.component.html',
  styleUrls: ['./company-manager.component.css'],
})
export class CompanyManagerComponent implements OnInit, OnDestroy {
  public state = signal<AppState>(ngrxStore.getState());
  public company: CompanyProfile = ngrxStore.getState().company;
  public savedSuccess = false;
  private unsubscribe?: () => void;

  ngOnInit(): void {
    this.unsubscribe = ngrxStore.subscribe((newState) => {
      this.state.set(newState);
      this.company = newState.company;
    });
  }

  ngOnDestroy(): void {
    if (this.unsubscribe) {
      this.unsubscribe();
    }
  }

  public isLight(): boolean {
    return this.state().theme === 'light';
  }

  public handleSave(): void {
    ngrxStore.dispatch({
      type: '[Settings] Update Invoice Settings',
      payload: {},
    });
    this.savedSuccess = true;
    setTimeout(() => (this.savedSuccess = false), 2500);
  }
}
