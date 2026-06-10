import test from "node:test";
import assert from "node:assert/strict";
import { buildEmailInviteUrl, buildInviteShareMessage, buildWhatsAppInviteUrl } from "../lib/invite-share.ts";

test("builds a share message with group and absolute invite URL", () => {
  const message = buildInviteShareMessage("ATF", "https://atx.example/join/token");
  assert.equal(message, "Te invito a unirte a ATF en ATX: https://atx.example/join/token");
});

test("encodes WhatsApp and email invitation links", () => {
  const whatsapp = buildWhatsAppInviteUrl("ATF & Friends", "https://atx.example/join/a_b-c");
  const email = buildEmailInviteUrl("ATF & Friends", "https://atx.example/join/a_b-c");

  assert.match(whatsapp, /^https:\/\/wa\.me\/\?text=/);
  assert.match(decodeURIComponent(whatsapp), /ATF & Friends/);
  assert.match(email, /^mailto:\?subject=/);
  assert.match(decodeURIComponent(email), /https:\/\/atx\.example\/join\/a_b-c/);
});
