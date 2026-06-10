"use client";

import { Button } from "@/components/ui/Button";
import { createInviteAction, type InviteActionState } from "@/lib/actions";
import { buildEmailInviteUrl, buildInviteShareMessage, buildWhatsAppInviteUrl } from "@/lib/invite-share";
import { Check, Copy, Mail, Send, Share2, X } from "lucide-react";
import { useActionState, useEffect, useState } from "react";

const initialState: InviteActionState = { status: "idle" };

export function InviteShareDialog({ groupId, groupName }: { groupId: string; groupName: string }) {
  const [isOpen, setIsOpen] = useState(false);
  const [copied, setCopied] = useState(false);
  const [state, action, pending] = useActionState(createInviteAction.bind(null, groupId), initialState);

  useEffect(() => {
    if (!isOpen) {
      return;
    }

    const previousOverflow = document.body.style.overflow;
    document.body.style.overflow = "hidden";
    return () => {
      document.body.style.overflow = previousOverflow;
    };
  }, [isOpen]);

  async function shareInvite() {
    if (!state.joinUrl || !navigator.share) {
      return;
    }

    try {
      await navigator.share({
        title: `Invitacion a ${groupName}`,
        text: buildInviteShareMessage(groupName, state.joinUrl),
        url: state.joinUrl
      });
    } catch {
      // Closing the native share sheet is not an application error.
    }
  }

  async function copyInvite() {
    if (!state.joinUrl) {
      return;
    }

    if (navigator.clipboard) {
      await navigator.clipboard.writeText(state.joinUrl);
    } else {
      const textarea = document.createElement("textarea");
      textarea.value = state.joinUrl;
      textarea.style.position = "fixed";
      textarea.style.opacity = "0";
      document.body.appendChild(textarea);
      textarea.select();
      document.execCommand("copy");
      textarea.remove();
    }

    setCopied(true);
  }

  return (
    <>
      <Button variant="secondary" style={{ width: "100%" }} type="button" onClick={() => setIsOpen(true)}>
        <Send size={18} /> Invitar amigos
      </Button>

      {isOpen ? (
        <div className="help-modal-backdrop" onClick={(event) => event.target === event.currentTarget && setIsOpen(false)}>
          <section className="help-modal surface-panel stack" role="dialog" aria-modal="true" aria-labelledby="invite-dialog-title">
            <div className="between">
              <div className="stack-tight">
                <span className="badge badge-secondary">Invitacion individual</span>
                <h2 className="section-title" id="invite-dialog-title">Invita a una persona</h2>
              </div>
              <button className="icon-button help-modal-close" aria-label="Cerrar" type="button" onClick={() => setIsOpen(false)}>
                <X size={18} />
              </button>
            </div>

            <p className="body-copy">El enlace caduca en 7 dias y deja de funcionar en cuanto una persona entra en {groupName}.</p>

            {!state.joinUrl ? (
              <form action={action}>
                <Button style={{ width: "100%" }} disabled={pending}>
                  <Share2 size={18} /> {pending ? "Creando enlace..." : "Crear enlace privado"}
                </Button>
              </form>
            ) : (
              <div className="stack">
                <input className="input" value={state.joinUrl} aria-label="Enlace de invitacion" readOnly />
                <div className="invite-share-grid">
                  {typeof navigator !== "undefined" && "share" in navigator ? (
                    <Button type="button" onClick={shareInvite}>
                      <Share2 size={18} /> Compartir
                    </Button>
                  ) : null}
                  <a className="btn btn-secondary" href={buildWhatsAppInviteUrl(groupName, state.joinUrl)} target="_blank" rel="noreferrer">
                    WhatsApp
                  </a>
                  <a className="btn btn-secondary" href={buildEmailInviteUrl(groupName, state.joinUrl)}>
                    <Mail size={18} /> Correo
                  </a>
                  <Button variant="ghost" type="button" onClick={copyInvite}>
                    {copied ? <Check size={18} /> : <Copy size={18} />} {copied ? "Copiado" : "Copiar"}
                  </Button>
                </div>
              </div>
            )}

            {state.status === "error" ? <p className="auth-message">{state.message}</p> : null}
          </section>
        </div>
      ) : null}
    </>
  );
}
