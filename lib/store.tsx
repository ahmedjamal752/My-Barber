import React, { createContext, useContext, useEffect, useState, ReactNode } from "react";
import {
  Service,
  Barber,
  Appointment,
  Client,
  INITIAL_SERVICES,
  INITIAL_BARBERS,
  INITIAL_APPOINTMENTS,
  INITIAL_CLIENTS,
} from "./mockData";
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
  currentUser: AppUser | null;
  accessToken: string | null;
  authReady: boolean;
  login: (email: string, password: string) => Promise<AuthSession>;
  register: (details: { fullName: string; email: string; phone: string; password: string }) => Promise<ApiMessage>;
  requestPasswordReset: (email: string) => Promise<ApiMessage>;
  resetPassword: (email: string, token: string, newPassword: string) => Promise<ApiMessage>;
  changePassword: (currentPassword: string, newPassword: string) => Promise<void>;
  addService: (newService: Omit<Service, "id">) => void;
  addClient: (newClient: Omit<Client, "id" | "appointmentsCount" | "lastVisit">) => void;
  addAppointment: (newAppointment: Omit<Appointment, "id">) => void;
  updateAppointmentStatus: (id: string, status: Appointment["status"]) => void;
  logout: () => Promise<void>;
}

const AppContext = createContext<AppContextType | undefined>(undefined);

export function AppProvider({ children }: { children: ReactNode }) {
  const [services, setServices] = useState<Service[]>(INITIAL_SERVICES);
  const [barbers] = useState<Barber[]>(INITIAL_BARBERS);
  const [appointments, setAppointments] = useState<Appointment[]>(INITIAL_APPOINTMENTS);
  const [clients, setClients] = useState<Client[]>(INITIAL_CLIENTS);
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
    await refreshTokenStorage.clear();
  };

  const addService = (newService: Omit<Service, "id">) => {
    const id = `s-${Date.now()}`;
    setServices((previous) => [{ id, ...newService }, ...previous]);
  };

  const addClient = (newClient: Omit<Client, "id" | "appointmentsCount" | "lastVisit">) => {
    const id = `c-${Date.now()}`;
    setClients((previous) => [
      { id, ...newClient, appointmentsCount: 0, lastVisit: "Nouveau" },
      ...previous,
    ]);
  };

  const addAppointment = (newAppointment: Omit<Appointment, "id">) => {
    const created: Appointment = { id: `apt-${Date.now()}`, ...newAppointment };
    setAppointments((previous) => [created, ...previous]);
    setClients((previous) =>
      previous.map((client) =>
        client.name.toLowerCase() === newAppointment.clientName.toLowerCase()
          ? { ...client, appointmentsCount: client.appointmentsCount + 1, lastVisit: "Aujourd'hui" }
          : client,
      ),
    );
  };

  const updateAppointmentStatus = (id: string, status: Appointment["status"]) => {
    setAppointments((previous) =>
      previous.map((appointment) => (appointment.id === id ? { ...appointment, status } : appointment)),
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
