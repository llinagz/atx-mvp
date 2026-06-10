import type { CheckInDto } from "./api-shared";

export type FeedValidationAction = "none" | "vote" | "withdraw";

export function getFeedValidationAction(item: CheckInDto, currentUserId: string): FeedValidationAction {
  if (item.userId === currentUserId || item.status !== "Pending") {
    return "none";
  }

  return item.currentUserVote === null ? "vote" : "withdraw";
}
