import { AuthSessionModel } from '../models/auth-session.model';
import { AuthUserModel } from '../models/auth-user.model';

export type AuthUser = AuthUserModel;

export interface RegisterRequest {
  fullName: string;
  email: string;
  phoneNumber?: string;
  password: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}
export interface LoginChallenge {
  challengeToken: string;
  expiresAtUtc: string;
  resendAvailableAtUtc: string;
  maskedEmail: string;
}
export interface AuthTokenResponse extends AuthSessionModel {}
export interface AuthMessage {
  message: string;
}
export interface OAuthStart {
  authorizationUrl: string;
}
