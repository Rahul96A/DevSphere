import { clsx } from "clsx";

interface ButtonProps extends React.ButtonHTMLAttributes<HTMLButtonElement> {
  variant?: "primary" | "secondary" | "ghost" | "destructive";
  size?: "sm" | "md" | "lg";
}

export function Button({ variant = "primary", size = "md", className, children, ...props }: ButtonProps) {
  return (
    <button
      className={clsx(
        "inline-flex items-center justify-center rounded-lg font-medium transition-all disabled:opacity-50",
        {
          "bg-[var(--primary)] text-white hover:opacity-90": variant === "primary",
          "bg-[var(--secondary)] text-white border border-[var(--border)] hover:bg-[var(--card)]": variant === "secondary",
          "text-[var(--muted)] hover:text-white hover:bg-[var(--card)]": variant === "ghost",
          "bg-[var(--destructive)] text-white hover:opacity-90": variant === "destructive",
          "px-3 py-1.5 text-sm": size === "sm",
          "px-4 py-2 text-sm": size === "md",
          "px-6 py-2.5": size === "lg",
        },
        className
      )}
      {...props}
    >
      {children}
    </button>
  );
}
