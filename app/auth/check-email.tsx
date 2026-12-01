import React from "react";
import { StyleSheet, Text, TouchableOpacity, View } from "react-native";
import { useRouter } from "expo-router";
import { Ionicons } from "@expo/vector-icons";
import { SafeAreaView } from "react-native-safe-area-context";

export default function CheckEmailScreen() {
  const router = useRouter();

  return (
    <SafeAreaView style={styles.safeArea}>
      <View style={styles.content}>
        <Ionicons name="mail-outline" size={48} color="#B8955A" />
        <Text style={styles.title}>Vérifiez votre boîte mail</Text>
        <Text style={styles.description}>
          Si un compte est associé à cette adresse, un email de réinitialisation a été envoyé.
          Ouvrez le lien reçu pour choisir un nouveau mot de passe.
        </Text>
        <TouchableOpacity style={styles.button} onPress={() => router.replace("/login")}>
          <Text style={styles.buttonText}>RETOUR À LA CONNEXION</Text>
        </TouchableOpacity>
      </View>
    </SafeAreaView>
  );
}

const styles = StyleSheet.create({
  safeArea: { flex: 1, backgroundColor: "#171717" },
  content: { flex: 1, padding: 24, justifyContent: "center", alignItems: "center", gap: 20 },
  title: { color: "#F8F7F4", fontSize: 24, fontWeight: "bold", textAlign: "center" },
  description: { color: "#D8C3A5", fontSize: 15, lineHeight: 23, textAlign: "center" },
  button: { width: "100%", backgroundColor: "#B8955A", padding: 16, borderRadius: 12, alignItems: "center" },
  buttonText: { color: "#171717", fontWeight: "bold" },
});
