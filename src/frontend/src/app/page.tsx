import Link from "next/link";

export default function Home() {
  return (
    <div className="min-h-screen flex flex-col">
      {/* Header */}
      <header className="border-b border-[var(--border)] px-6 py-4 flex items-center justify-between">
        <div className="flex items-center gap-2">
          <div className="w-8 h-8 rounded-lg bg-[var(--primary)] flex items-center justify-center font-bold text-white">
            D
          </div>
          <span className="text-xl font-semibold">DevSphere</span>
        </div>
        <nav className="flex items-center gap-4">
          <Link
            href="/login"
            className="text-[var(--muted)] hover:text-white transition-colors"
          >
            Log in
          </Link>
          <Link
            href="/register"
            className="bg-[var(--primary)] text-white px-4 py-2 rounded-lg hover:opacity-90 transition-opacity"
          >
            Get Started
          </Link>
        </nav>
      </header>

      {/* Hero */}
      <main className="flex-1 flex flex-col items-center justify-center px-6 text-center">
        <h1 className="text-5xl md:text-7xl font-bold mb-6 bg-gradient-to-r from-blue-500 to-indigo-500 bg-clip-text text-transparent">
          Code. Build. Deploy.
        </h1>
        <p className="text-xl text-[var(--muted)] mb-8 max-w-2xl">
          A cloud IDE with AI-powered coding assistance. Write code, get
          intelligent suggestions, and deploy instantly — all from your browser.
        </p>
        <div className="flex gap-4">
          <Link
            href="/register"
            className="bg-[var(--primary)] text-white px-8 py-3 rounded-lg text-lg hover:opacity-90 transition-opacity"
          >
            Start Coding for Free
          </Link>
          <Link
            href="/dashboard"
            className="border border-[var(--border)] text-white px-8 py-3 rounded-lg text-lg hover:bg-[var(--card)] transition-colors"
          >
            View Demo
          </Link>
        </div>

        {/* Feature cards */}
        <div className="grid md:grid-cols-3 gap-6 mt-20 max-w-5xl w-full">
          <div className="bg-[var(--card)] border border-[var(--border)] rounded-xl p-6 text-left">
            <div className="text-3xl mb-3">&#9889;</div>
            <h3 className="text-lg font-semibold mb-2">Instant Environment</h3>
            <p className="text-[var(--muted)] text-sm">
              Spin up development environments in seconds. No local setup required.
            </p>
          </div>
          <div className="bg-[var(--card)] border border-[var(--border)] rounded-xl p-6 text-left">
            <div className="text-3xl mb-3">&#129302;</div>
            <h3 className="text-lg font-semibold mb-2">AI Assistant</h3>
            <p className="text-[var(--muted)] text-sm">
              Multi-provider AI with Claude, GPT, and open-source models for code generation and debugging.
            </p>
          </div>
          <div className="bg-[var(--card)] border border-[var(--border)] rounded-xl p-6 text-left">
            <div className="text-3xl mb-3">&#128640;</div>
            <h3 className="text-lg font-semibold mb-2">One-Click Deploy</h3>
            <p className="text-[var(--muted)] text-sm">
              Deploy your projects instantly with built-in hosting and custom domains.
            </p>
          </div>
        </div>
      </main>

      {/* Footer */}
      <footer className="border-t border-[var(--border)] px-6 py-4 text-center text-[var(--muted)] text-sm">
        DevSphere &copy; {new Date().getFullYear()}. Built for developers.
      </footer>
    </div>
  );
}
