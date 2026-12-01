import React, { useState } from "react";
import { useLocalSearchParams, useRouter } from "expo-router";
import { Ionicons } from "@expo/vector-icons";
import { SafeAreaView } from "react-native-safe-area-context";
import { Alert, StyleSheet, Text, TextInput, TouchableOpacity, View } from "react-native";
import { useAppStore } from "../../lib/store";

function firstParam(value: string | string[] | undefined): string {
  return Array.isArray(value) ? value[0] ?? "" : value ?? "";
}

export default function ResetPasswordScreen() {
  const router = useRouter();
  const { email, token } = useLocalSearchParams<{ email?: string; token?: string }>();
  const { resetPassword } = useAppStore();
  const [password, setPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [isSubmitting, setIsSubmitting] = useState(false);

  const submit = async () => {
    if (password.length < 6) {
      Alert.alert("Mot de passe trop court", "Le mot de passe doit contenir au moins 6 caractères.");
      return;
    }
    if (password !== confirmPassword) {
      Alert.alert("Vérification", "Les mots de passe ne correspondent pas.");
      return;
    }
    const accountEmail = firstParam(email);
    const resetToken = firstParam(token);
    if (!accountEmail || !resetToken) {
      Alert.alert("Lien invalide", "Demandez un nouveau lien de réinitialisation.");
      return;
    }

    setIsSubmitting(true);
    try {
      await resetPassword(accountEmail, resetToken, password);
      Alert.alert("Mot de passe modifié", "Vous pouvez maintenant vous connecter.");
      router.replace("/login");
    } catch (error) {
      Alert.alert(
        "Réinitialisation impossible",
        error instanceof Error ? error.message : "Le lien est invalide ou expiré. Demandez-en un nouveau.",
      );
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <SafeAreaView style={styles.safeArea}>
      <View style={styles.content}>
        <Ionicons name="lock-closed-outline" size={42} color="#B8955A" />
        <Text style={styles.title}>Choisissez un nouveau mot de passe</Text>
        <TextInput
          style={styles.input}
          placeholder="Nouveau mot de passe"
          placeholderTextColor="#777"
          value={password}
          onChangeText={setPassword}
          secureTextEntry
          autoComplete="new-password"
        />
        <TextInput
          style={styles.input}
          placeholder="Confirmer le mot de passe"
          placeholderTextColor="#777"
          value={confirmPassword}
          onChangeText={setConfirmPassword}
          secureTextEntry
          autoComplete="new-password"
        />
        <TouchableOpacity style={styles.button} onPress={submit} disabled={isSubmitting}>
          <Text style={styles.buttonText}>{isSubmitting ? "ENREGISTREMENT..." : "MODIFIER LE MOT DE PASSE"}</Text>
        </TouchableOpacity>
      </View>
    </SafeAreaView>
  );
}

const styles = StyleSheet.create({
  safeArea: { flex: 1, backgroundColor: "#171717" },
  content: { flex: 1, padding: 24, justifyContent: "center", gap: 18 },
  title: { color: "#F8F7F4", fontSize: 23, fontWeight: "bold" },
  input: {
    backgroundColor: "#252525",
    borderWidth: 1,
    borderColor: "#3A3A3A",
    borderRadius: 12,
    color: "#F8F7F4",
    padding: 15,
  },
  button: { backgroundColor: "#B8955A", padding: 16, borderRadius: 12, alignItems: "center" },
  buttonText: { color: "#171717", fontWeight: "bold" },
});
