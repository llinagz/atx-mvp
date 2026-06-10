"use client";

import { Button } from "@/components/ui/Button";
import { joinInviteAction, type JoinInviteState } from "@/lib/actions";
import { useRouter } from "next/navigation";
import { useActionState, useEffect, useRef } from "react";

const initialState: JoinInviteState = { status: "idle" };

export function AutoJoinInvite({ token }: { token: string }) {
  const router = useRouter();
  const formRef = useRef<HTMLFormElement>(null);
  const [state, action, pending] = useActionState(joinInviteAction.bind(null, token), initialState);

  useEffect(() => {
    formRef.current?.requestSubmit();
  }, []);

  useEffect(() => {
    if (state.status === "success" && state.groupId) {
      router.replace(`/groups/${state.groupId}`);
    }
  }, [router, state]);

  return (
    <form action={action} ref={formRef} className="stack-tight">
      <Button loading={pending} loadingText="Entrando en el grupo..." style={{ width: "100%" }}>
        Volver a intentar
      </Button>
      {state.status === "error" ? <p className="auth-message">{state.message}</p> : null}
    </form>
  );
}
