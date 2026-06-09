"use client";

import { FormMessage } from "@/components/ui/FormMessage";
import { Button } from "@/components/ui/Button";
import { TextField } from "@/components/ui/TextField";
import { initialActionState } from "@/lib/action-state";
import { updateProfileAction } from "@/lib/actions";
import type { ProfileDto } from "@/lib/api";
import { useRouter } from "next/navigation";
import { useActionState, useEffect } from "react";

export function ProfileForm({ me }: { me: ProfileDto }) {
  const router = useRouter();
  const [state, formAction, pending] = useActionState(updateProfileAction, initialActionState);

  useEffect(() => {
    if (state.status !== "success") {
      return;
    }

    const refreshHandle = window.setTimeout(() => {
      router.refresh();
    }, 600);

    return () => window.clearTimeout(refreshHandle);
  }, [router, state.status]);

  return (
    <form action={formAction} className="form-card stack">
      <input name="fullName" type="hidden" value={me.fullName ?? ""} />
      <input name="avatarUrl" type="hidden" value={me.avatarUrl ?? ""} />
      <TextField
        label="Nombre de usuario"
        name="username"
        defaultValue={me.username}
        maxLength={24}
        minLength={3}
        required
      />
      <TextField
        label="Ciudad"
        name="city"
        defaultValue={me.city ?? ""}
        maxLength={80}
        placeholder="Madrid, ES"
      />
      <FormMessage
        message={state.message}
        tone={state.status === "success" ? "success" : state.status === "error" ? "error" : "info"}
      />
      <Button disabled={pending} type="submit">
        {pending ? "Guardando..." : "Guardar cambios"}
      </Button>
    </form>
  );
}
