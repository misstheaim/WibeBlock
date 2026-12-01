import {
  Check,
  KeyRound,
  Link2,
  TriangleAlert,
  type LucideIcon,
} from "lucide-react";
import type { AuthProvider, IdentityAccount } from "~/lib/identity.server";
import { accountDetailsStyles, accountSectionStyles } from "./accountStyles";
import { Badge } from "@wibeblock/ui";
import { SecurityActions } from "./SecurityActions";

const signInMethods: Record<AuthProvider, { label: string; icon: LucideIcon }> =
  {
    password: { label: "Email and password", icon: KeyRound },
    github: { label: "GitHub", icon: Link2 },
  };

export function AccountDetails({ account }: { account: IdentityAccount }) {
  return (
    <div className={accountDetailsStyles.root}>
      <div className={accountDetailsStyles.emailRow}>
        <p className={accountDetailsStyles.email}>{account.email}</p>
        {account.emailVerified ? (
          <Badge tone="success">
            <Check /> Verified
          </Badge>
        ) : (
          <Badge tone="warning">
            <TriangleAlert /> Not Verified
          </Badge>
        )}
      </div>

      <section className={accountSectionStyles.section}>
        <h2 className={accountSectionStyles.heading}>Sign-in methods</h2>
        <ul className={accountDetailsStyles.list}>
          {account.logins.map((method) => {
            const Icon = signInMethods[method.provider].icon;
            return (
              <li className={accountDetailsStyles.item} key={method.provider}>
                <Icon className={accountDetailsStyles.itemIcon} aria-hidden />
                {signInMethods[method.provider].label}
              </li>
            );
          })}
        </ul>
      </section>
      <SecurityActions />
    </div>
  );
}
