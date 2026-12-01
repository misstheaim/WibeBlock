import { Suspense } from "react";
import { Await } from "react-router";
import { AccountSkeleton } from "~/features/account/AccountSkeleton";
import { getIdentityAccount } from "~/lib/identity.server";
import type { Route } from "./+types/account";
import { LoadError } from "~/features/errors/LoadError";
import { accountPageStyles } from "~/features/account/accountStyles";
import { AccountDetails } from "~/features/account/AccountDetails";

export function meta() {
  return [{ title: "Account - WibeBlock" }];
}

export function loader() {
  const account = getIdentityAccount();
  return { account };
}

export default function Account({ loaderData }: Route.ComponentProps) {
  return (
    <div className={accountPageStyles.page}>
      <h1 className={accountPageStyles.title}>Account</h1>
      <Suspense fallback={<AccountSkeleton />}>
        <Await
          resolve={loaderData.account}
          errorElement={<LoadError message="We couldn't load your account(" />}
        >
          {(account) => <AccountDetails account={account} />}
        </Await>
      </Suspense>
    </div>
  );
}
