export function buildInviteShareMessage(groupName: string, joinUrl: string) {
  return `Te invito a unirte a ${groupName} en ATX: ${joinUrl}`;
}

export function buildWhatsAppInviteUrl(groupName: string, joinUrl: string) {
  return `https://wa.me/?text=${encodeURIComponent(buildInviteShareMessage(groupName, joinUrl))}`;
}

export function buildEmailInviteUrl(groupName: string, joinUrl: string) {
  const subject = `Invitacion al grupo ${groupName} en ATX`;
  return `mailto:?subject=${encodeURIComponent(subject)}&body=${encodeURIComponent(buildInviteShareMessage(groupName, joinUrl))}`;
}
