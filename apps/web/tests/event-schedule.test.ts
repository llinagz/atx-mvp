import assert from "node:assert/strict";
import test from "node:test";
import { eventCloseLabel, eventStatusLabel, formatEventDateRange } from "../lib/api-shared.ts";

test("formats single-day and ranged events", () => {
  assert.equal(formatEventDateRange("2026-07-03", "2026-07-03"), "03 jul");
  assert.equal(formatEventDateRange("2026-07-03", "2026-07-07"), "03 jul - 07 jul");
});

test("describes regular and overnight check-in closes", () => {
  assert.match(eventCloseLabel({ checkInCloseDayOffset: 0, checkInCloseTime: "23:59:59" }), /ultimo dia/);
  assert.match(eventCloseLabel({ checkInCloseDayOffset: 1, checkInCloseTime: "06:00:00" }), /06:00/);
});

test("translates event statuses", () => {
  assert.equal(eventStatusLabel("Upcoming"), "Proximo");
  assert.equal(eventStatusLabel("Ongoing"), "En curso");
  assert.equal(eventStatusLabel("Finished"), "Finalizado");
  assert.equal(eventStatusLabel("Paused"), "Pausado");
});
