import test from "node:test";
import assert from "node:assert/strict";
import { renderToStaticMarkup } from "react-dom/server";
import { Button } from "../components/ui/Button.tsx";
import { CrewCardContent } from "../components/crew/CrewCard.tsx";
import { Spinner } from "../components/ui/Spinner.tsx";
import type { GroupDto } from "../lib/api-shared.ts";

const crew: GroupDto = {
  id: "group-123",
  name: "Madrid Sunset Club",
  description: "Planazos al atardecer",
  imageUrl: null,
  creatorId: "user-1",
  role: "Creator",
  memberCount: 12,
  activeEventCount: 3,
  totalPoints: 4200,
  createdAt: "2026-06-15T12:00:00Z"
};

test("spinner exposes accessible loading semantics", () => {
  const markup = renderToStaticMarkup(<Spinner size="lg" label="Cargando ranking" />);

  assert.match(markup, /role="status"/);
  assert.match(markup, /aria-live="polite"/);
  assert.match(markup, /spinner spinner-lg/);
  assert.match(markup, /<span class="sr-only">Cargando ranking<\/span>/);
});

test("button renders spinner and loading text when loading", () => {
  const markup = renderToStaticMarkup(
    <Button loading loadingText="Guardando cambios" type="submit">
      Guardar
    </Button>
  );

  assert.match(markup, /disabled=""/);
  assert.match(markup, /spinner spinner-sm/);
  assert.match(markup, />Guardando cambios</);
  assert.doesNotMatch(markup, />Guardar</);
});

test("crew card content renders loading affordance and accessible text", () => {
  const markup = renderToStaticMarkup(
    <div aria-busy="true">
      <CrewCardContent crew={crew} loading />
      <span className="sr-only">Entrando en el grupo...</span>
    </div>
  );

  assert.match(markup, /aria-busy="true"/);
  assert.match(markup, /spinner spinner-sm/);
  assert.match(markup, /<span class="sr-only">Entrando en el grupo\.\.\.<\/span>/);
  assert.doesNotMatch(markup, /lucide-arrow-right/);
});
