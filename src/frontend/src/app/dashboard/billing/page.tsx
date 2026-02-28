"use client";

import { Sidebar } from "@/components/layout/Sidebar";
import { PricingTable } from "@/components/billing/PricingTable";

export default function BillingPage() {
  return (
    <div className="flex h-screen">
      <Sidebar />
      <main className="flex-1 overflow-auto">
        <div className="p-8 max-w-5xl">
          <h1 className="text-2xl font-bold mb-2">Billing & Plans</h1>
          <p className="text-[var(--muted)] mb-8">Manage your subscription and usage</p>

          {/* Usage */}
          <div className="grid md:grid-cols-3 gap-4 mb-10">
            <div className="bg-[var(--card)] border border-[var(--border)] rounded-xl p-5">
              <div className="text-sm text-[var(--muted)]">AI Messages</div>
              <div className="text-2xl font-bold mt-1">0 / 500</div>
              <div className="w-full bg-[var(--secondary)] rounded-full h-1.5 mt-3">
                <div className="bg-[var(--primary)] h-1.5 rounded-full" style={{ width: "0%" }} />
              </div>
            </div>
            <div className="bg-[var(--card)] border border-[var(--border)] rounded-xl p-5">
              <div className="text-sm text-[var(--muted)]">Compute</div>
              <div className="text-2xl font-bold mt-1">0 / 600 min</div>
              <div className="w-full bg-[var(--secondary)] rounded-full h-1.5 mt-3">
                <div className="bg-[var(--primary)] h-1.5 rounded-full" style={{ width: "0%" }} />
              </div>
            </div>
            <div className="bg-[var(--card)] border border-[var(--border)] rounded-xl p-5">
              <div className="text-sm text-[var(--muted)]">Storage</div>
              <div className="text-2xl font-bold mt-1">0 / 500 MB</div>
              <div className="w-full bg-[var(--secondary)] rounded-full h-1.5 mt-3">
                <div className="bg-[var(--primary)] h-1.5 rounded-full" style={{ width: "0%" }} />
              </div>
            </div>
          </div>

          <h2 className="text-xl font-semibold mb-6">Plans</h2>
          <PricingTable />
        </div>
      </main>
    </div>
  );
}
