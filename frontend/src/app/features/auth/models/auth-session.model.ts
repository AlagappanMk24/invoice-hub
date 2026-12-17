import { AuthUserModel } from './auth-user.model';

export interface AuthSessionModel {
  accessToken: string;
  accessTokenExpiresAtUtc: string;
  user: AuthUserModel;
}
