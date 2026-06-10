import assert from "node:assert/strict";
import test from "node:test";
import type { CheckInDto } from "../lib/api-shared.ts";
import { getFeedValidationAction } from "../lib/feed-validation.ts";

const baseCheckIn: CheckInDto = {
  id: "check-in-1",
  userId: "author-1",
  username: "adrian",
  eventId: "event-1",
  eventName: "Festival",
  groupId: "group-1",
  groupName: "Night Owls",
  imageUrl: "https://example.com/checkin.jpg",
  status: "Pending",
  createdAt: new Date().toISOString(),
  positiveVotes: 1,
  negativeVotes: 0,
  currentUserVote: null
};

test("shows vote actions when the user has not voted yet", () => {
  assert.equal(getFeedValidationAction(baseCheckIn, "validator-1"), "vote");
});

test("shows withdraw action when the user already voted", () => {
  assert.equal(getFeedValidationAction({ ...baseCheckIn, currentUserVote: true }, "validator-1"), "withdraw");
  assert.equal(getFeedValidationAction({ ...baseCheckIn, currentUserVote: false }, "validator-1"), "withdraw");
});

test("hides validation actions for own check-ins and resolved ones", () => {
  assert.equal(getFeedValidationAction(baseCheckIn, "author-1"), "none");
  assert.equal(getFeedValidationAction({ ...baseCheckIn, status: "Approved" }, "validator-1"), "none");
});
