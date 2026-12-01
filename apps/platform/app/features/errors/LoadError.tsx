import { Button } from "@wibeblock/ui";
import { useAsyncError, useRevalidator } from "react-router";
import { loadErrorStyles } from "./errorStyles";

export function LoadError({ message }: { message: string }) {
  const { revalidate, state } = useRevalidator();
  const error = useAsyncError();
  console.error(error);

  return (
    <div className={loadErrorStyles.root} role="alert">
      <p className={loadErrorStyles.message}>{message}</p>
      <Button
        intent="secondary"
        onClick={() => revalidate()}
        loading={state === "loading"}
      >
        Try again
      </Button>
    </div>
  );
}
