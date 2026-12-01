import React, { useState } from "react";
import { Alert, StyleSheet, Text, TextInput, TouchableOpacity, View } from "react-native";
import { useRouter } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";
import { Ionicons } from "@expo/vector-icons";
import { useAppStore } from "../lib/store";

export default function ForgotPasswordScreen() {
  const router = useRouter();
  const { requestPasswordReset } = useAppStore();
  const [email, setEmail] = useState("");
  const [isSubmitting, setIsSubmitting] = useState(false);

  const submit = async () => {
    if (!email.trim()) {
      Alert.alert("Email requis", "Veuillez saisir votre adresse email.");
      return;
    }

    setIsSubmitting(true);
    try {
      await requestPasswordReset(email.trim());
      router.replace("/auth/check-email");
    } catch (error) {
      Alert.alert(
        "Demande impossible",
        error instanceof Error ? error.message : "Une erreur est survenue. Veuillez réessayer.",
      );
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <SafeAreaView style={styles.safeArea}>
      <View style={styles.content}>
        <Ionicons name="mail-unread-outline" size={40} color="#B8955A" />
        <Text style={styles.title}>Mot de passe oublié ?</Text>
        <Text style={styles.description}>
          Saisissez votre email. Si un compte est associé, nous vous enverrons un lien de réinitialisation.
        </Text>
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
        <TouchableOpacity style={styles.button} onPress={submit} disabled={isSubmitting}>
          <Text style={styles.buttonText}>{isSubmitting ? "ENVOI..." : "ENVOYER LE LIEN"}</Text>
        </TouchableOpacity>
        <TouchableOpacity onPress={() => router.replace("/login")}>
          <Text style={styles.backLink}>Retour à la connexion</Text>
        </TouchableOpacity>
      </View>
    </SafeAreaView>
  );
}

const styles = StyleSheet.create({
  safeArea: { flex: 1, backgroundColor: "#171717" },
  content: { flex: 1, padding: 24, justifyContent: "center", gap: 18 },
  title: { color: "#F8F7F4", fontSize: 24, fontWeight: "bold" },
  description: { color: "#D8C3A5", fontSize: 15, lineHeight: 22 },
  input: {
    backgroundColor: "#252525",
    borderWidth: 1,
    borderColor: "#3A3A3A",
    borderRadius: 12,
    color: "#F8F7F4",
    padding: 15,
  },
  button: { backgroundColor: "#B8955A", padding: 16, borderRadius: 12, alignItems: "center" },
  buttonText: { color: "#171717", fontWeight: "bold", letterSpacing: 0.6 },
  backLink: { color: "#B8955A", textAlign: "center", padding: 10 },
});
