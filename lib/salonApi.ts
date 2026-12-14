import { apiRequest } from "./authApi";
import { Appointment, Barber, Client, Service, SalonInfo } from "./mockData";

// ---- Wire formats (match the .NET API) ----
export interface ApiService {
  id: string; name: string; category: Service["category"]; price: number;
  duration: number; description: string; popular: boolean; iconName: string;
}
export interface ApiAppointment {
  id: string; clientName: string; clientPhone: string; clientEmail: string;
  serviceId: string; serviceName: string; barberId: string; barberName: string;
  date: string; time: string; price: number; duration: number;
  status: "pending" | "confirmed" | "completed" | "cancelled";
}
export interface ApiClient {
  id: string; name: string; phone: string; email: string;
  appointmentsCount: number; lastVisit: string | null; notes: string | null;
}

const STATUS_FROM_API: Record<ApiAppointment["status"], Appointment["status"]> = {
  pending: "En attente",
  confirmed: "Confirmé",
  completed: "Terminé",
  cancelled: "Annulé",
};
const STATUS_TO_API: Record<Appointment["status"], ApiAppointment["status"]> = {
  "En attente": "pending",
  "Confirmé": "confirmed",
  "Terminé": "completed",
  "Annulé": "cancelled",
};

const WEEKDAYS = ["dimanche", "lundi", "mardi", "mercredi", "jeudi", "vendredi", "samedi"];

function isoDate(date: Date): string {
  const m = String(date.getMonth() + 1).padStart(2, "0");
  const d = String(date.getDate()).padStart(2, "0");
  return `${date.getFullYear()}-${m}-${d}`;
}

function startOfToday(): Date {
  const now = new Date();
  return new Date(now.getFullYear(), now.getMonth(), now.getDate());
}

/** Turns an ISO date into the UI label ("Aujourd'hui", "Demain" or "23 Nov 2026"). */
export function formatDateLabel(iso: string): string {
  const today = startOfToday();
  const [y, m, d] = iso.split("-").map(Number);
  const target = new Date(y, m - 1, d);
  const diff = Math.round((target.getTime() - today.getTime()) / 86400000);
  if (diff === 0) return "Aujourd'hui";
  if (diff === 1) return "Demain";
  return target.toLocaleDateString("fr-FR", { day: "numeric", month: "short", year: "numeric" });
}

/** Turns a UI label ("Aujourd'hui", "Demain", "Samedi"…) into an ISO date. */
export function labelToIsoDate(label: string): string {
  const today = startOfToday();
  const lower = label.trim().toLowerCase();
  const offsets: Record<string, number> = { "aujourd'hui": 0, "demain": 1, "après-demain": 2 };
  if (lower in offsets) {
    today.setDate(today.getDate() + offsets[lower]);
    return isoDate(today);
  }
  const weekday = WEEKDAYS.indexOf(lower);
  if (weekday >= 0) {
    const delta = (weekday - today.getDay() + 7) % 7;
    today.setDate(today.getDate() + delta);
    return isoDate(today);
  }
  if (/^\d{4}-\d{2}-\d{2}$/.test(lower)) return lower;
  throw new Error(`Date non reconnue : ${label}`);
}

export const mapAppointment = (a: ApiAppointment): Appointment => ({
  id: a.id,
  clientName: a.clientName,
  clientPhone: a.clientPhone,
  clientEmail: a.clientEmail,
  serviceName: a.serviceName,
  barberName: a.barberName,
  date: formatDateLabel(a.date),
  time: a.time,
  price: a.price,
  status: STATUS_FROM_API[a.status],
});

export const mapClient = (c: ApiClient): Client => ({
  id: c.id,
  name: c.name,
  phone: c.phone,
  email: c.email,
  appointmentsCount: c.appointmentsCount,
  lastVisit: c.lastVisit ? formatDateLabel(c.lastVisit) : "Nouveau",
  notes: c.notes ?? undefined,
});

export const salonApi = {
  services: () => apiRequest<ApiService[]>("services"),
  barbers: () => apiRequest<Barber[]>("barbers"),
  salon: () => apiRequest<SalonInfo>("salon"),
  appointments: (accessToken: string) => apiRequest<ApiAppointment[]>("appointments", { accessToken }),
  clients: (accessToken: string) => apiRequest<ApiClient[]>("clients", { accessToken }),
  createService: (accessToken: string, body: Omit<Service, "id">) =>
    apiRequest<ApiService>("services", { method: "POST", body, accessToken }),
  createClient: (accessToken: string, body: { name: string; phone: string; email: string; notes?: string }) =>
    apiRequest<ApiClient>("clients", { method: "POST", body, accessToken }),
  createAppointment: (
    accessToken: string,
    body: {
      serviceId: string; barberId: string; date: string; time: string;
      clientName?: string; clientPhone?: string; clientEmail?: string;
    },
  ) => apiRequest<ApiAppointment>("appointments", { method: "POST", body, accessToken }),
  updateAppointmentStatus: (accessToken: string, id: string, status: Appointment["status"]) =>
    apiRequest<ApiAppointment>(`appointments/${id}/status`, {
      method: "PATCH",
      body: { status: STATUS_TO_API[status] },
      accessToken,
    }),
};
