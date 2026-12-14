import React, { createContext, useContext, useEffect, useState, ReactNode } from "react";
import { Service, Barber, Appointment, Client, SalonInfo, SALON_INFO } from "./mockData";
import { mapAppointment, mapClient, labelToIsoDate, salonApi } from "./salonApi";
import {
  ApiMessage,
  AuthSession,
  AuthUser,
  ApiError,
  authApi,
  refreshTokenStorage,
} from "./authApi";

type AppUser = AuthUser & { name: string };

interface AppContextType {
  services: Service[];
  barbers: Barber[];
  appointments: Appointment[];
  clients: Client[];
  salon: SalonInfo;
  dataError: string | null;
  refreshData: () => Promise<void>;
  currentUser: AppUser | null;
  accessToken: string | null;
  authReady: boolean;
  login: (email: string, password: string) => Promise<AuthSession>;
  register: (details: { fullName: string; email: string; phone: string; password: string }) => Promise<ApiMessage>;
  requestPasswordReset: (email: string) => Promise<ApiMessage>;
  resetPassword: (email: string, token: string, newPassword: string) => Promise<ApiMessage>;
  changePassword: (currentPassword: string, newPassword: string) => Promise<void>;
  addService: (newService: Omit<Service, "id">) => Promise<void>;
  addClient: (newClient: Omit<Client, "id" | "appointmentsCount" | "lastVisit">) => Promise<void>;
  addAppointment: (newAppointment: Omit<Appointment, "id">) => Promise<void>;
  updateAppointmentStatus: (id: string, status: Appointment["status"]) => Promise<void>;
  logout: () => Promise<void>;
}

const AppContext = createContext<AppContextType | undefined>(undefined);

export function AppProvider({ children }: { children: ReactNode }) {
  const [services, setServices] = useState<Service[]>([]);
  const [barbers, setBarbers] = useState<Barber[]>([]);
  const [appointments, setAppointments] = useState<Appointment[]>([]);
  const [clients, setClients] = useState<Client[]>([]);
  const [salon, setSalon] = useState<SalonInfo>(SALON_INFO);
  const [dataError, setDataError] = useState<string | null>(null);
  const [currentUser, setCurrentUser] = useState<AppUser | null>(null);
  const [accessToken, setAccessToken] = useState<string | null>(null);
  const [authReady, setAuthReady] = useState(false);

  useEffect(() => {
    let active = true;
    const restoreSession = async () => {
      try {
        const refreshToken = await refreshTokenStorage.get();
        if (refreshToken) {
          const session = await authApi<AuthSession>("refresh", { body: { refreshToken } });
          await refreshTokenStorage.set(session.refreshToken);
          if (active) {
            setCurrentUser({ ...session.user, name: session.user.fullName });
            setAccessToken(session.accessToken);
          }
        }
      } catch (error) {
        if (error instanceof ApiError && error.status === 401) {
          await refreshTokenStorage.clear();
        } else {
          console.error("Could not restore the authentication session.", error);
        }
      } finally {
        if (active) {
          setAuthReady(true);
        }
      }
    };

    void restoreSession();
    return () => {
      active = false;
    };
  }, []);

  const loadPublicData = async () => {
    const [apiServices, apiBarbers, apiSalon] = await Promise.all([
      salonApi.services(),
      salonApi.barbers(),
      salonApi.salon(),
    ]);
    setServices(apiServices);
    setBarbers(apiBarbers);
    setSalon(apiSalon);
  };

  const loadPrivateData = async (token: string, role: AuthUser["role"]) => {
    const [apiAppointments, apiClients] = await Promise.all([
      salonApi.appointments(token),
      role === "client" ? Promise.resolve([]) : salonApi.clients(token),
    ]);
    setAppointments(apiAppointments.map(mapAppointment));
    setClients(apiClients.map(mapClient));
  };

  const refreshData = async () => {
    try {
      await loadPublicData();
      if (accessToken && currentUser) {
        await loadPrivateData(accessToken, currentUser.role);
      }
      setDataError(null);
    } catch (error) {
      console.error("Could not load salon data.", error);
      setDataError(error instanceof Error ? error.message : "Impossible de charger les données.");
    }
  };

  useEffect(() => {
    void refreshData();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [accessToken, currentUser?.id]);

  const requireToken = (): string => {
    if (!accessToken) {
      throw new Error("Vous devez être connecté.");
    }
    return accessToken;
  };

  const applySession = async (session: AuthSession): Promise<AuthSession> => {
    await refreshTokenStorage.set(session.refreshToken);
    setCurrentUser({ ...session.user, name: session.user.fullName });
    setAccessToken(session.accessToken);
    return session;
  };

  const login = async (email: string, password: string) =>
    applySession(await authApi<AuthSession>("login", { body: { email, password } }));

  const register = (details: { fullName: string; email: string; phone: string; password: string }) =>
    authApi<ApiMessage>("register", { body: details });

  const requestPasswordReset = (email: string) =>
    authApi<ApiMessage>("forgot-password", { body: { email } });

  const resetPassword = (email: string, token: string, newPassword: string) =>
    authApi<ApiMessage>("reset-password", { body: { email, token, newPassword } });

  const changePassword = async (currentPassword: string, newPassword: string) => {
    if (!accessToken) {
      throw new Error("You must be signed in to change your password.");
    }
    await authApi<void>("change-password", {
      method: "POST",
      body: { currentPassword, newPassword },
      accessToken,
    });
    setCurrentUser(null);
    setAccessToken(null);
    setAppointments([]);
    setClients([]);
    await refreshTokenStorage.clear();
  };

  const addService = async (newService: Omit<Service, "id">) => {
    const created = await salonApi.createService(requireToken(), newService);
    setServices((previous) => [created, ...previous]);
  };

  const addClient = async (newClient: Omit<Client, "id" | "appointmentsCount" | "lastVisit">) => {
    const created = await salonApi.createClient(requireToken(), {
      name: newClient.name,
      phone: newClient.phone,
      email: newClient.email,
      notes: newClient.notes,
    });
    setClients((previous) => [mapClient(created), ...previous]);
  };

  const addAppointment = async (newAppointment: Omit<Appointment, "id">) => {
    const service = services.find((item) => item.name === newAppointment.serviceName);
    const barber = barbers.find((item) => item.name === newAppointment.barberName);
    if (!service || !barber) {
      throw new Error("Prestation ou barbier introuvable.");
    }
    const created = await salonApi.createAppointment(requireToken(), {
      serviceId: service.id,
      barberId: barber.id,
      date: labelToIsoDate(newAppointment.date),
      time: newAppointment.time,
      clientName: newAppointment.clientName,
      clientPhone: newAppointment.clientPhone,
      clientEmail: currentUser?.role === "admin" ? newAppointment.clientEmail : undefined,
    });
    setAppointments((previous) => [mapAppointment(created), ...previous]);
    if (currentUser && currentUser.role !== "client") {
      await loadPrivateData(requireToken(), currentUser.role);
    }
  };

  const updateAppointmentStatus = async (id: string, status: Appointment["status"]) => {
    const updated = await salonApi.updateAppointmentStatus(requireToken(), id, status);
    setAppointments((previous) =>
      previous.map((appointment) => (appointment.id === id ? mapAppointment(updated) : appointment)),
    );
  };

  const logout = async () => {
    let logoutError: unknown;
    let refreshToken: string | null = null;
    try {
      refreshToken = await refreshTokenStorage.get();
    } catch (error) {
      logoutError = error;
    }

    setCurrentUser(null);
    setAccessToken(null);
    setAppointments([]);
    setClients([]);
    try {
      await refreshTokenStorage.clear();
    } catch (error) {
      logoutError ??= error;
    }

    if (refreshToken) {
      try {
        await authApi<void>("logout", { body: { refreshToken } });
      } catch (error) {
        logoutError ??= error;
      }
    }

    if (logoutError) {
      throw logoutError;
    }
  };

  return (
    <AppContext.Provider
      value={{
        services,
        barbers,
        appointments,
        clients,
        salon,
        dataError,
        refreshData,
        currentUser,
        accessToken,
        authReady,
        login,
        register,
        requestPasswordReset,
        resetPassword,
        changePassword,
        addService,
        addClient,
        addAppointment,
        updateAppointmentStatus,
        logout,
      }}
    >
      {children}
    </AppContext.Provider>
  );
}

export function useAppStore() {
  const context = useContext(AppContext);
  if (!context) {
    throw new Error("useAppStore must be used within an AppProvider");
  }
  return context;
}
