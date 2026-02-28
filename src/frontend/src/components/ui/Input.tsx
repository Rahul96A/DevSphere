import { clsx } from "clsx";

interface InputProps extends React.InputHTMLAttributes<HTMLInputElement> {
  label?: string;
}

export function Input({ label, className, ...props }: InputProps) {
  return (
    <div>
      {label && <label className="block text-sm font-medium mb-1">{label}</label>}
      <input
        className={clsx(
          "w-full bg-[var(--card)] border border-[var(--border)] rounded-lg px-4 py-2.5 text-white",
          "focus:outline-none focus:border-[var(--primary)] transition-colors",
          className
        )}
        {...props}
      />
    </div>
  );
}
