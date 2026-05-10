export type User = {
  id: string;
  name: string;
  username: string;
  city: string;
  avatarUrl?: string;
};

export type Crew = {
  id: string;
  name: string;
  description: string;
  imageUrl: string;
  role: "Creador" | "Administrador" | "Miembro";
  members: number;
  activeEvents: number;
  points: number;
  category: string;
};

export type EventItem = {
  id: string;
  crewId: string;
  crewName: string;
  name: string;
  description: string;
  imageUrl: string;
  location: string;
  when: string;
  points: number;
  participants: number;
};

export type FeedCheckIn = {
  id: string;
  crewName: string;
  userName: string;
  eventName: string;
  time: string;
  imageUrl: string;
  positiveVotes: number;
  negativeVotes: number;
};

export const me: User = {
  id: "11111111-1111-1111-1111-111111111111",
  name: "Marcos Almeria",
  username: "marcos_atx",
  city: "Madrid, ES",
  avatarUrl: "https://images.unsplash.com/photo-1500648767791-00dcc994a43e?auto=format&fit=crop&w=400&q=80"
};

export const crews: Crew[] = [
  {
    id: "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
    name: "Night Owls Madrid",
    description: "Exploradores de la noche urbana, eventos exclusivos y musica electronica.",
    imageUrl: "https://images.unsplash.com/photo-1514525253161-7a46d19cd819?auto=format&fit=crop&w=1200&q=80",
    role: "Creador",
    members: 342,
    activeEvents: 2,
    points: 4200,
    category: "Urban / Fiesta"
  },
  {
    id: "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb",
    name: "Senderistas",
    description: "Rutas, pueblos y naturaleza viva para sumar puntos fuera de casa.",
    imageUrl: "https://images.unsplash.com/photo-1500534314209-a25ddb2bd429?auto=format&fit=crop&w=1200&q=80",
    role: "Creador",
    members: 128,
    activeEvents: 1,
    points: 8250,
    category: "Outdoor / Aventura"
  },
  {
    id: "cccccccc-cccc-cccc-cccc-cccccccccccc",
    name: "Urban Explorers ATX",
    description: "Parkour, fotografia nocturna y azoteas con pulso de ciudad.",
    imageUrl: "https://images.unsplash.com/photo-1519501025264-65ba15a82390?auto=format&fit=crop&w=1200&q=80",
    role: "Miembro",
    members: 24,
    activeEvents: 1,
    points: 420,
    category: "Urban / Exploracion"
  }
];

export const events: EventItem[] = [
  {
    id: "dddddddd-dddd-dddd-dddd-dddddddddddd",
    crewId: crews[0].id,
    crewName: crews[0].name,
    name: "Festival Ortigueira",
    description: "Musica, costa y energia hasta el amanecer.",
    imageUrl: "https://images.unsplash.com/photo-1501281668745-f7f57925c3b4?auto=format&fit=crop&w=1200&q=80",
    location: "Ortigueira, Galicia",
    when: "Hoy, 22:00",
    points: 8,
    participants: 42
  },
  {
    id: "eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee",
    crewId: crews[1].id,
    crewName: crews[1].name,
    name: "Ribeira Sacra: Ruta Sil",
    description: "Miradores, senderismo y vistas panoramicas.",
    imageUrl: "https://images.unsplash.com/photo-1500534314209-a25ddb2bd429?auto=format&fit=crop&w=1200&q=80",
    location: "Ribeira Sacra",
    when: "Hoy, 10:00 - 18:00",
    points: 12,
    participants: 28
  },
  {
    id: "ffffffff-ffff-ffff-ffff-ffffffffffff",
    crewId: crews[2].id,
    crewName: crews[2].name,
    name: "Azoteas de Chueca",
    description: "Sesion de fotografia nocturna en puntos exclusivos.",
    imageUrl: "https://images.unsplash.com/photo-1480714378408-67cf0d13bc1f?auto=format&fit=crop&w=1200&q=80",
    location: "Madrid Central",
    when: "Sab, 21:00",
    points: 10,
    participants: 12
  }
];

export const feedCheckIns: FeedCheckIn[] = [
  {
    id: "12121212-1212-1212-1212-121212121212",
    crewName: "Night Owls",
    userName: "Adrian G.",
    eventName: "Festival Ortigueira",
    time: "Hoy, 22:45",
    imageUrl: "https://images.unsplash.com/photo-1492684223066-81342ee5ff30?auto=format&fit=crop&w=1000&q=80",
    positiveVotes: 0,
    negativeVotes: 0
  },
  {
    id: "34343434-3434-3434-3434-343434343434",
    crewName: "Urban Explorers",
    userName: "Marta R.",
    eventName: "Underground Session",
    time: "Ayer, 23:15",
    imageUrl: "https://images.unsplash.com/photo-1480714378408-67cf0d13bc1f?auto=format&fit=crop&w=1000&q=80",
    positiveVotes: 1,
    negativeVotes: 0
  },
  {
    id: "56565656-5656-5656-5656-565656565656",
    crewName: "Galician Vibes",
    userName: "Carlos P.",
    eventName: "Concierto Playa Club",
    time: "Hoy, 19:30",
    imageUrl: "https://images.unsplash.com/photo-1500534314209-a25ddb2bd429?auto=format&fit=crop&w=1000&q=80",
    positiveVotes: 2,
    negativeVotes: 0
  }
];

export const members = [
  { name: "Marcos Almeria", label: "Nivel 24 · Creador", points: 4200 },
  { name: "Elena S.", label: "Nivel 9 · Veterana", points: 980 },
  { name: "Dani Ortiz", label: "Nivel 7 · Explorador", points: 850 },
  { name: "Carla Jimenez", label: "Nivel 4 · Miembro", points: 420 }
];

export function findCrew(id: string) {
  return crews.find((crew) => crew.id === id) ?? crews[0];
}

export function findEvent(id: string) {
  return events.find((event) => event.id === id) ?? events[0];
}
