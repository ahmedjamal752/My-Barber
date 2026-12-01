import React, { useEffect } from "react";
import { ActivityIndicator, StyleSheet, View } from "react-native";
import { Stack, useRouter } from "expo-router";
import { useAppStore } from "../../lib/store";

export default function AdminLayout() {
  const router = useRouter();
  const { authReady, currentUser } = useAppStore();
  const authorized = currentUser?.role === "admin" || currentUser?.role === "barber";

  useEffect(() => {
    if (authReady && !authorized) {
      router.replace(currentUser ? "/client" : "/");
    }
  }, [authReady, authorized, currentUser, router]);

  if (!authReady || !authorized) {
    return (
      <View style={styles.loading}>
        <ActivityIndicator color="#B8955A" />
      </View>
    );
  }

  return <Stack screenOptions={{ headerShown: false }} />;
}

const styles = StyleSheet.create({
  loading: { flex: 1, backgroundColor: "#171717", justifyContent: "center", alignItems: "center" },
});
