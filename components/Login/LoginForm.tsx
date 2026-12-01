import React, { useState } from "react";
import {
  View,
  Text,
  TextInput,
  TouchableOpacity,
  StyleSheet,
  Alert,
} from "react-native";
import { useLocalSearchParams, useRouter } from "expo-router";
import { Ionicons } from "@expo/vector-icons";
import { useAppStore } from "../../lib/store";

export default function LoginForm() {
  const router = useRouter();
  const { registered } = useLocalSearchParams<{ registered?: string | string[] }>();
  const { login } = useAppStore();
  const registrationSucceeded = registered === "true"
    || (Array.isArray(registered) && registered.includes("true"));

  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [showPassword, setShowPassword] = useState(false);
  const [isSubmitting, setIsSubmitting] = useState(false);

  const handleLogin = async () => {
    if (!email.trim() || !password.trim()) {
      Alert.alert("Champs requis", "Veuillez renseigner votre email et mot de passe.");
      return;
    }

    setIsSubmitting(true);
    try {
      const session = await login(email.trim(), password);
      router.replace(session.user.role === "client" ? "/client" : "/admin");
    } catch (error) {
      Alert.alert(
        "Connexion impossible",
        error instanceof Error ? error.message : "Une erreur est survenue. Veuillez réessayer.",
      );
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <View style={styles.container}>
      {registrationSucceeded && (
        <View style={styles.successMessage}>
          <Text style={styles.successText}>
            Votre compte a été créé. Vous pouvez maintenant vous connecter.
          </Text>
        </View>
      )}
      <Text style={styles.label}>Adresse Email</Text>
      <View style={styles.inputContainer}>
        <Ionicons name="mail-outline" size={18} color="#B8955A" style={styles.inputIcon} />
        <TextInput
          style={styles.input}
          placeholder="votre.email@exemple.com"
          placeholderTextColor="#777"
          value={email}
          onChangeText={setEmail}
          keyboardType="email-address"
          autoCapitalize="none"
          autoComplete="email"
        />
      </View>

      <Text style={styles.label}>Mot de passe</Text>
      <View style={styles.inputContainer}>
        <Ionicons name="lock-closed-outline" size={18} color="#B8955A" style={styles.inputIcon} />
        <TextInput
          style={styles.input}
          placeholder="Entrez votre mot de passe"
          placeholderTextColor="#777"
          value={password}
          onChangeText={setPassword}
          secureTextEntry={!showPassword}
          autoComplete="current-password"
        />
        <TouchableOpacity
          onPress={() => setShowPassword(!showPassword)}
          style={styles.eyeButton}
        >
          <Ionicons
            name={showPassword ? "eye-off-outline" : "eye-outline"}
            size={20}
            color="#B8955A"
          />
        </TouchableOpacity>
      </View>

      <TouchableOpacity
        style={styles.forgotPassword}
        onPress={() => router.push("/forgot-password")}
      >
        <Text style={styles.forgotPasswordText}>Mot de passe oublié ?</Text>
      </TouchableOpacity>

      <TouchableOpacity
        style={styles.button}
        onPress={handleLogin}
        activeOpacity={0.85}
        disabled={isSubmitting}
      >
        <Text style={styles.buttonText}>
          {isSubmitting ? "CONNEXION..." : "ACCÉDER À MON ESPACE"}
        </Text>
        <Ionicons name="arrow-forward" size={18} color="#171717" />
      </TouchableOpacity>

      <View style={styles.registerRow}>
        <Text style={styles.registerPrompt}>Vous n'avez pas encore de compte ?</Text>
        <TouchableOpacity onPress={() => router.push("/register")}>
          <Text style={styles.registerLink}> S'inscrire</Text>
        </TouchableOpacity>
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  container: {
    width: "100%",
  },
  successMessage: {
    backgroundColor: "rgba(54, 140, 90, 0.18)",
    borderColor: "rgba(88, 190, 125, 0.55)",
    borderWidth: 1,
    borderRadius: 10,
    padding: 12,
    marginBottom: 18,
  },
  successText: {
    color: "#A7E0BA",
    fontSize: 14,
    textAlign: "center",
  },
  label: {
    color: "#D8C3A5",
    fontSize: 13,
    fontWeight: "600",
    marginBottom: 8,
  },
  inputContainer: {
    flexDirection: "row",
    alignItems: "center",
    backgroundColor: "#252525",
    borderRadius: 12,
    borderWidth: 1,
    borderColor: "#3A3A3A",
    marginBottom: 16,
    paddingHorizontal: 14,
  },
  inputIcon: {
    marginRight: 10,
  },
  input: {
    flex: 1,
    color: "#F8F7F4",
    paddingVertical: 14,
    fontSize: 15,
  },
  eyeButton: {
    padding: 6,
  },
  forgotPassword: {
    alignSelf: "flex-end",
    marginBottom: 24,
  },
  forgotPasswordText: {
    color: "#B8955A",
    fontSize: 13,
    fontWeight: "500",
  },
  button: {
    backgroundColor: "#B8955A",
    paddingVertical: 16,
    borderRadius: 12,
    flexDirection: "row",
    alignItems: "center",
    justifyContent: "center",
    gap: 8,
    shadowColor: "#B8955A",
    shadowOffset: { width: 0, height: 4 },
    shadowOpacity: 0.3,
    shadowRadius: 8,
    elevation: 4,
  },
  buttonText: {
    color: "#171717",
    fontWeight: "bold",
    fontSize: 15,
    letterSpacing: 0.8,
  },
  registerRow: {
    flexDirection: "row",
    justifyContent: "center",
    alignItems: "center",
    marginTop: 20,
    flexWrap: "wrap",
  },
  registerPrompt: {
    color: "#888",
    fontSize: 13,
  },
  registerLink: {
    color: "#B8955A",
    fontWeight: "bold",
    fontSize: 13,
  },
});
