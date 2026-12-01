import { Skeleton } from "@wibeblock/ui";
import { accountSkeletonStyles } from "./accountStyles";

export function AccountSkeleton() {
  return (
    <div className={accountSkeletonStyles.root} aria-busy="true">
      <span className={accountSkeletonStyles.srOnly}>Loading account…</span>
      <Skeleton className={accountSkeletonStyles.email} />
      <Skeleton className={accountSkeletonStyles.heading} />
      <Skeleton className={accountSkeletonStyles.row} />
      <Skeleton className={accountSkeletonStyles.row} />

      <div className={accountSkeletonStyles.actions}>
        <Skeleton className={accountSkeletonStyles.action} />
        <Skeleton className={accountSkeletonStyles.action} />
        <Skeleton className={accountSkeletonStyles.action} />
      </div>
    </div>
  );
}
