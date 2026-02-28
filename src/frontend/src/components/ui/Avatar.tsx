interface AvatarProps {
  src?: string | null;
  name: string;
  size?: "sm" | "md" | "lg";
}

export function Avatar({ src, name, size = "md" }: AvatarProps) {
  const sizeClasses = { sm: "w-6 h-6 text-xs", md: "w-8 h-8 text-sm", lg: "w-12 h-12 text-lg" };

  if (src) {
    return <img src={src} alt={name} className={`${sizeClasses[size]} rounded-full object-cover`} />;
  }

  return (
    <div className={`${sizeClasses[size]} rounded-full bg-[var(--primary)] flex items-center justify-center font-medium text-white`}>
      {name.charAt(0).toUpperCase()}
    </div>
  );
}
