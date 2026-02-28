"use client";

import { Button } from "@/components/ui/Button";

const plans = [
  {
    name: "Free",
    price: "$0",
    period: "forever",
    features: [
      "3 workspaces",
      "500 AI messages/month",
      "500MB storage",
      "Community support",
    ],
    cta: "Current Plan",
    current: true,
  },
  {
    name: "Pro",
    price: "$20",
    period: "/month",
    features: [
      "Unlimited workspaces",
      "2,000 AI messages/month",
      "5GB storage",
      "Faster compute",
      "Private projects",
      "Priority support",
    ],
    cta: "Upgrade to Pro",
    current: false,
    highlighted: true,
  },
  {
    name: "Team",
    price: "$15",
    period: "/seat/month",
    features: [
      "Everything in Pro",
      "Shared workspaces",
      "Team permissions",
      "Admin dashboard",
      "SSO",
    ],
    cta: "Contact Sales",
    current: false,
  },
];

export function PricingTable() {
  return (
    <div className="grid md:grid-cols-3 gap-6">
      {plans.map((plan) => (
        <div
          key={plan.name}
          className={`rounded-xl p-6 border ${
            plan.highlighted
              ? "border-[var(--primary)] bg-[var(--primary)]/5"
              : "border-[var(--border)] bg-[var(--card)]"
          }`}
        >
          <h3 className="text-lg font-semibold">{plan.name}</h3>
          <div className="mt-2 mb-4">
            <span className="text-3xl font-bold">{plan.price}</span>
            <span className="text-[var(--muted)] text-sm">{plan.period}</span>
          </div>
          <ul className="space-y-2 mb-6">
            {plan.features.map((f) => (
              <li key={f} className="text-sm text-[var(--muted)] flex items-center gap-2">
                <span className="text-green-400">&#10003;</span> {f}
              </li>
            ))}
          </ul>
          <Button
            variant={plan.current ? "secondary" : "primary"}
            className="w-full"
            disabled={plan.current}
          >
            {plan.cta}
          </Button>
        </div>
      ))}
    </div>
  );
}
