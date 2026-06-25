export type HelpManualStep = {
  id: string;
  badge: string;
  title: string;
  description: string;
};

export const helpManualTitle = "Asi se juega en ATX";

export const helpManualSteps: HelpManualStep[] = [
  {
    id: "join-crew",
    badge: "Mision 01",
    title: "Entra en tu crew",
    description: "Crea tu grupo o unete con invitacion. El juego empieza cuando tienes gente real con la que compartir planes."
  },
  {
    id: "pick-event",
    badge: "Mision 02",
    title: "Elige una experiencia",
    description: "Explora eventos activos de tus grupos y sumate a los planes que quieras convertir en recuerdos y puntos."
  },
  {
    id: "check-in",
    badge: "Mision 03",
    title: "Haz check-in con prueba",
    description: "Sube tu foto en el momento y registra tu presencia para que la experiencia cuente de verdad dentro de ATX."
  },
  {
    id: "earn-points",
    badge: "Mision 04",
    title: "Valida y sube en el ranking",
    description: "El creador y/o los administradores validan el check-in y, cuando se aprueba, desbloqueas puntos, presencia y posicion en la clasificacion."
  }
];

export const helpManualHighlights = [
  "Los puntos solo cuentan cuando hay validacion por parte del creador o administradores.",
  "Cuanto mas actives a tu grupo, mas se mueve el ranking.",
  "El creador puede nombrar administradores para gestionar eventos, invitaciones y ajustes del grupo.",
  "Piensa ATX como un juego de planes reales, no de likes."
];
