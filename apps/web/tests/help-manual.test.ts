import test from "node:test";
import assert from "node:assert/strict";
import { helpManualHighlights, helpManualSteps, helpManualTitle } from "../lib/help-manual.ts";

test("defines the expected gamified manual title", () => {
  assert.equal(helpManualTitle, "Asi se juega en ATX");
});

test("includes the four core steps of the ATX game loop", () => {
  assert.deepEqual(
    helpManualSteps.map((step) => step.id),
    ["join-crew", "pick-event", "check-in", "earn-points"]
  );
});

test("keeps concise highlights that explain the scoring philosophy", () => {
  assert.equal(helpManualHighlights.length, 4);
  assert.ok(helpManualHighlights.every((highlight) => highlight.length > 20));
});

test("documents that creators can designate group administrators", () => {
  assert.ok(
    helpManualHighlights.some((highlight) => /nombrar administradores/i.test(highlight))
  );
});
