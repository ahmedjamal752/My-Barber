import React, { useEffect } from "react";
import { ActivityIndicator, StyleSheet, View } from "react-native";
import { Stack, useRouter } from "expo-router";
import { useAppStore } from "../../lib/store";

export default function ClientLayout() {
  const router = useRouter();
  const { authReady, currentUser } = useAppStore();

  useEffect(() => {
    if (authReady && !currentUser) {
      router.replace("/");
    }
  }, [authReady, currentUser, router]);

  if (!authReady || !currentUser) {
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
