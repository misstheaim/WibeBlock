export const errorViewStyles = {
  root: "mx-auto flex w-full max-w-xl flex-col items-start gap-4 px-6 py-16",
  title: "text-2xl font-semibold",
  message: "text-muted-foreground",
  actions: "flex flex-wrap items-center gap-3",
  details:
    "w-full overflow-x-auto rounded-md border border-border bg-muted p-4 text-xs text-muted-foreground",
};

export const errorPageStyles = {
  page: "flex min-h-screen flex-col",
};

export const loadErrorStyles = {
  root: "flex flex-col items-start gap-3 rounded-lg border border-border p-4",
  message: "text-sm text-muted-foreground",
};
