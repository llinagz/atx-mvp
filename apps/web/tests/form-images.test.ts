import test from "node:test";
import assert from "node:assert/strict";
import { imageUrlFromFormData } from "../lib/form-images.ts";

test("uses an uploaded Storage reference", () => {
  const formData = new FormData();
  formData.set("imageFileKey", "storage://avatars/user/photo.png");

  const imageUrl = imageUrlFromFormData(formData, "imageFile");

  assert.equal(imageUrl, "storage://avatars/user/photo.png");
});

test("keeps the existing image URL when no new image is selected", async () => {
  const formData = new FormData();
  formData.set("currentImageUrl", "data:image/jpeg;base64,existing");

  const imageUrl = imageUrlFromFormData(formData, "imageFile", "currentImageUrl");

  assert.equal(imageUrl, "data:image/jpeg;base64,existing");
});

test("keeps the existing avatar URL when no new profile image is selected", async () => {
  const formData = new FormData();
  formData.set("currentAvatarUrl", "data:image/jpeg;base64,avatar-existing");

  const imageUrl = imageUrlFromFormData(formData, "imageFile", "currentAvatarUrl");

  assert.equal(imageUrl, "data:image/jpeg;base64,avatar-existing");
});

test("rejects a file that bypasses the client uploader", () => {
  const formData = new FormData();
  formData.set("imageFile", new File(["not an image"], "notes.txt", { type: "text/plain" }));

  assert.throws(() => imageUrlFromFormData(formData, "imageFile"), /debe subirse/);
});
