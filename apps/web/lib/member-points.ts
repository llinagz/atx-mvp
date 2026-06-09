export function normalizeTotalPointsInput(value: string, fallback: number) {
  const parsed = Number.parseInt(value, 10);

  if (!Number.isFinite(parsed)) {
    return Math.max(0, fallback);
  }

  return Math.max(0, parsed);
}
