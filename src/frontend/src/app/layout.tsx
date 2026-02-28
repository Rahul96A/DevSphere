import type { Metadata } from "next";
import "./globals.css";

export const metadata: Metadata = {
  title: "DevSphere - Cloud IDE with AI",
  description: "Build, run, and deploy code with AI-powered assistance",
};

export default function RootLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return (
    <html lang="en">
      <body className="antialiased">{children}</body>
    </html>
  );
}
