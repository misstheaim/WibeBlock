import { apiRequest } from "./api.server";

export type AuthProvider = "password" | "github";

export type IdentityAccount = {
  email: string;
  emailVerified: boolean;
  logins: { provider: AuthProvider }[];
};

export async function getIdentityAccount(): Promise<IdentityAccount> {
  const identityPath = "/identity/account";
  return await apiRequest<IdentityAccount>(identityPath);
}
