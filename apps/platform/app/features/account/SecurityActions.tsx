import { Button } from "@wibeblock/ui";
import { accountSectionStyles, securityActionsStyles } from "./accountStyles";
import { useId } from "react";

export function SecurityActions() {
  const hintId = useId();

  return (
    <section className={accountSectionStyles.section}>
      <h2 className={accountSectionStyles.heading}>Security</h2>
      <div className={securityActionsStyles.actions}>
        <Button intent="secondary" disabled aria-describedby={hintId}>
          Change password
        </Button>
        <Button intent="secondary" disabled aria-describedby={hintId}>
          Manage linked accounts
        </Button>
        <Button intent="secondary" disabled aria-describedby={hintId}>
          Sign out everywhere
        </Button>
      </div>
      <p className={securityActionsStyles.note} id={hintId}>
        These open WibeBlock's sign-in service, which isn't connected yet.
      </p>
    </section>
  );
}
