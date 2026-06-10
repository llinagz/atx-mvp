import test from "node:test";
import assert from "node:assert/strict";
import { imageUrlFromFormData } from "../lib/form-images.ts";

test("converts a selected image file into a data URL", async () => {
  const formData = new FormData();
  formData.set("imageFile", new File(["hello"], "cover.png", { type: "image/png" }));

  const imageUrl = await imageUrlFromFormData(formData, "imageFile");

  assert.equal(imageUrl, "data:image/png;base64,aGVsbG8=");
});

test("keeps the existing image URL when no new image is selected", async () => {
  const formData = new FormData();
  formData.set("currentImageUrl", "data:image/jpeg;base64,existing");

  const imageUrl = await imageUrlFromFormData(formData, "imageFile", "currentImageUrl");

  assert.equal(imageUrl, "data:image/jpeg;base64,existing");
});

test("keeps the existing avatar URL when no new profile image is selected", async () => {
  const formData = new FormData();
  formData.set("currentAvatarUrl", "data:image/jpeg;base64,avatar-existing");

  const imageUrl = await imageUrlFromFormData(formData, "imageFile", "currentAvatarUrl");

  assert.equal(imageUrl, "data:image/jpeg;base64,avatar-existing");
});

test("rejects non-image files", async () => {
  const formData = new FormData();
  formData.set("imageFile", new File(["not an image"], "notes.txt", { type: "text/plain" }));

  await assert.rejects(
    () => imageUrlFromFormData(formData, "imageFile"),
    /debe ser una imagen/
  );
});
