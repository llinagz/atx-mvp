type FormMessageProps = {
  message: string | null;
  tone?: "info" | "success" | "error";
};

export function FormMessage({ message, tone = "info" }: FormMessageProps) {
  if (!message) {
    return null;
  }

  const className = tone === "success"
    ? "auth-message auth-message-success"
    : tone === "error"
      ? "auth-message auth-message-error"
      : "auth-message";

  return <p className={className}>{message}</p>;
}
