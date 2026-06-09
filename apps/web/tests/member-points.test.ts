import test from "node:test";
import assert from "node:assert/strict";
import { normalizeTotalPointsInput } from "../lib/member-points.ts";

test("keeps valid non-negative totals", () => {
  assert.equal(normalizeTotalPointsInput("42", 9), 42);
});

test("clamps negative totals to zero", () => {
  assert.equal(normalizeTotalPointsInput("-8", 9), 0);
});

test("falls back to the current total when input is invalid", () => {
  assert.equal(normalizeTotalPointsInput("abc", 9), 9);
});
