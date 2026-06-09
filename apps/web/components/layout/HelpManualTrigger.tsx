"use client";

import { helpManualHighlights, helpManualSteps, helpManualTitle } from "@/lib/help-manual";
import { Button } from "@/components/ui/Button";
import { Compass, Crosshair, ShieldCheck, Sparkles, Trophy, Users, X } from "lucide-react";
import { useEffect, useState, type ReactNode } from "react";

const stepIcons: Record<string, ReactNode> = {
  "join-crew": <Users size={18} />,
  "pick-event": <Sparkles size={18} />,
  "check-in": <Crosshair size={18} />,
  "earn-points": <Trophy size={18} />
};

export function HelpManualTrigger() {
  const [isOpen, setIsOpen] = useState(false);

  useEffect(() => {
    if (!isOpen) {
      return;
    }

    const previousOverflow = document.body.style.overflow;
    document.body.style.overflow = "hidden";

    const handleKeyDown = (event: KeyboardEvent) => {
      if (event.key === "Escape") {
        setIsOpen(false);
      }
    };

    window.addEventListener("keydown", handleKeyDown);

    return () => {
      document.body.style.overflow = previousOverflow;
      window.removeEventListener("keydown", handleKeyDown);
    };
  }, [isOpen]);

  return (
    <>
      <button
        className="icon-button"
        aria-label="Abrir manual de uso"
        aria-haspopup="dialog"
        aria-expanded={isOpen}
        type="button"
        onClick={() => setIsOpen(true)}
      >
        <Compass size={20} />
      </button>

      {isOpen ? (
        <div className="help-modal-backdrop" onClick={(event) => {
          if (event.target === event.currentTarget) {
            setIsOpen(false);
          }
        }}>
          <section
            className="help-modal surface-panel"
            role="dialog"
            aria-modal="true"
            aria-labelledby="help-manual-title"
          >
            <div className="help-modal-hero">
              <div className="between" style={{ alignItems: "flex-start" }}>
                <span className="badge badge-secondary">
                  <Compass size={14} /> Manual jugable
                </span>
                <button className="icon-button help-modal-close" aria-label="Cerrar manual" type="button" onClick={() => setIsOpen(false)}>
                  <X size={18} />
                </button>
              </div>
              <div className="stack-tight">
                <h2 className="section-title" id="help-manual-title">
                  {helpManualTitle}
                </h2>
                <p className="body-copy">
                  Organiza planes reales, demuestra que estuviste alli y convierte cada experiencia en puntos, validacion y posicion dentro de tu grupo.
                </p>
              </div>
            </div>

            <div className="help-steps">
              {helpManualSteps.map((step, index) => (
                <article className="help-step-card" key={step.id}>
                  <div className="between" style={{ alignItems: "flex-start" }}>
                    <span className="badge">{step.badge}</span>
                    <span className="help-step-index">0{index + 1}</span>
                  </div>
                  <div className="cluster" style={{ alignItems: "flex-start" }}>
                    <div className="help-step-icon">{stepIcons[step.id]}</div>
                    <div className="stack-tight">
                      <h3 className="section-title" style={{ fontSize: "1rem" }}>
                        {step.title}
                      </h3>
                      <p className="body-copy">{step.description}</p>
                    </div>
                  </div>
                </article>
              ))}
            </div>

            <section className="help-manual-summary">
              <span className="badge badge-primary">
                <ShieldCheck size={14} /> Regla maestra
              </span>
              <div className="stack-tight">
                {helpManualHighlights.map((highlight) => (
                  <p className="body-copy" key={highlight}>
                    {highlight}
                  </p>
                ))}
              </div>
            </section>

            <div className="help-manual-cta">
              <div className="stack-tight">
                <strong>Tu siguiente reto</strong>
                <p className="body-copy">Crea o encuentra un plan, haz tu check-in y empuja a tu crew para validar la aventura.</p>
              </div>
              <Button type="button" onClick={() => setIsOpen(false)}>
                <Sparkles size={18} /> Vamos a jugar
              </Button>
            </div>
          </section>
        </div>
      ) : null}
    </>
  );
}
