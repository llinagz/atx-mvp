import test from "node:test";
import assert from "node:assert/strict";
import { renderToStaticMarkup } from "react-dom/server";
import { Button } from "../components/ui/Button.tsx";
import { Spinner } from "../components/ui/Spinner.tsx";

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
