import { useMemo, useState } from "react";
import { Modal, Pressable, StyleSheet, Text, TouchableOpacity, View } from "react-native";
import { Ionicons } from "@expo/vector-icons";

const WEEKDAYS = ["L", "M", "M", "J", "V", "S", "D"];
const MONTHS = [
  "Janvier", "Février", "Mars", "Avril", "Mai", "Juin",
  "Juillet", "Août", "Septembre", "Octobre", "Novembre", "Décembre",
];

export const toIsoDate = (date: Date): string =>
  `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, "0")}-${String(date.getDate()).padStart(2, "0")}`;

const fromIso = (iso: string): Date => {
  const [y, m, d] = iso.split("-").map(Number);
  return new Date(y, m - 1, d);
};

type Props = {
  /** Selected date as yyyy-MM-dd. */
  value: string;
  onChange: (iso: string) => void;
  /** Earliest selectable date as yyyy-MM-dd (defaults to today). */
  minDate?: string;
  label?: string;
};

export default function DatePickerField({ value, onChange, minDate, label = "Choisir une date" }: Props) {
  const min = minDate ?? toIsoDate(new Date());
  const [open, setOpen] = useState(false);
  const [viewMonth, setViewMonth] = useState(() => {
    const d = fromIso(value);
    return new Date(d.getFullYear(), d.getMonth(), 1);
  });

  const cells = useMemo(() => {
    const first = new Date(viewMonth.getFullYear(), viewMonth.getMonth(), 1);
    const offset = (first.getDay() + 6) % 7; // Monday first
    const days = new Date(viewMonth.getFullYear(), viewMonth.getMonth() + 1, 0).getDate();
    const result: (string | null)[] = Array(offset).fill(null);
    for (let day = 1; day <= days; day++) {
      result.push(toIsoDate(new Date(viewMonth.getFullYear(), viewMonth.getMonth(), day)));
    }
    return result;
  }, [viewMonth]);

  const minMonth = fromIso(min);
  const canGoBack =
    viewMonth.getFullYear() > minMonth.getFullYear() ||
    (viewMonth.getFullYear() === minMonth.getFullYear() && viewMonth.getMonth() > minMonth.getMonth());

  const shiftMonth = (delta: number) =>
    setViewMonth(new Date(viewMonth.getFullYear(), viewMonth.getMonth() + delta, 1));

  const openPicker = () => {
    const d = fromIso(value);
    setViewMonth(new Date(d.getFullYear(), d.getMonth(), 1));
    setOpen(true);
  };

  const display = fromIso(value).toLocaleDateString("fr-FR", {
    weekday: "long", day: "numeric", month: "long", year: "numeric",
  });

  return (
    <>
      <TouchableOpacity style={styles.field} onPress={openPicker} activeOpacity={0.8}>
        <Ionicons name="calendar-outline" size={20} color="#B8955A" />
        <View style={{ flex: 1 }}>
          <Text style={styles.fieldLabel}>{label}</Text>
          <Text style={styles.fieldValue}>{display}</Text>
        </View>
        <Ionicons name="chevron-down" size={18} color="#888" />
      </TouchableOpacity>

      <Modal visible={open} transparent animationType="fade" onRequestClose={() => setOpen(false)}>
        <Pressable style={styles.backdrop} onPress={() => setOpen(false)}>
          <Pressable style={styles.card} onPress={() => undefined}>
            <View style={styles.header}>
              <TouchableOpacity onPress={() => shiftMonth(-1)} disabled={!canGoBack} style={styles.nav}>
                <Ionicons name="chevron-back" size={22} color={canGoBack ? "#B8955A" : "#444"} />
              </TouchableOpacity>
              <Text style={styles.monthTitle}>
                {MONTHS[viewMonth.getMonth()]} {viewMonth.getFullYear()}
              </Text>
              <TouchableOpacity onPress={() => shiftMonth(1)} style={styles.nav}>
                <Ionicons name="chevron-forward" size={22} color="#B8955A" />
              </TouchableOpacity>
            </View>

            <View style={styles.row}>
              {WEEKDAYS.map((w, i) => (
                <Text key={i} style={styles.weekday}>{w}</Text>
              ))}
            </View>

            <View style={styles.grid}>
              {cells.map((iso, index) => {
                if (!iso) return <View key={`e${index}`} style={styles.cell} />;
                const disabled = iso < min;
                const selected = iso === value;
                return (
                  <TouchableOpacity
                    key={iso}
                    style={styles.cell}
                    disabled={disabled}
                    onPress={() => {
                      onChange(iso);
                      setOpen(false);
                    }}
                  >
                    <View style={[styles.day, selected && styles.daySelected]}>
                      <Text style={[styles.dayText, disabled && styles.dayDisabled, selected && styles.dayTextSelected]}>
                        {Number(iso.slice(8))}
                      </Text>
                    </View>
                  </TouchableOpacity>
                );
              })}
            </View>

            <TouchableOpacity style={styles.close} onPress={() => setOpen(false)}>
              <Text style={styles.closeText}>Fermer</Text>
            </TouchableOpacity>
          </Pressable>
        </Pressable>
      </Modal>
    </>
  );
}

const styles = StyleSheet.create({
  field: {
    flexDirection: "row", alignItems: "center", gap: 12, padding: 14, marginTop: 10,
    borderRadius: 12, borderWidth: 1, borderColor: "#2A2A2A", backgroundColor: "#141414",
  },
  fieldLabel: { color: "#888", fontSize: 11 },
  fieldValue: { color: "#FFF", fontSize: 14, fontWeight: "600", textTransform: "capitalize" },
  backdrop: { flex: 1, backgroundColor: "rgba(0,0,0,0.7)", justifyContent: "center", alignItems: "center", padding: 20 },
  card: { width: "100%", maxWidth: 360, backgroundColor: "#1A1A1A", borderRadius: 16, padding: 16, borderWidth: 1, borderColor: "#2A2A2A" },
  header: { flexDirection: "row", alignItems: "center", justifyContent: "space-between", marginBottom: 12 },
  nav: { padding: 6 },
  monthTitle: { color: "#FFF", fontSize: 16, fontWeight: "700" },
  row: { flexDirection: "row" },
  weekday: { flex: 1, textAlign: "center", color: "#888", fontSize: 12, paddingVertical: 6 },
  grid: { flexDirection: "row", flexWrap: "wrap" },
  cell: { width: `${100 / 7}%`, aspectRatio: 1, alignItems: "center", justifyContent: "center" },
  day: { width: 36, height: 36, borderRadius: 18, alignItems: "center", justifyContent: "center" },
  daySelected: { backgroundColor: "#B8955A" },
  dayText: { color: "#FFF", fontSize: 14 },
  dayDisabled: { color: "#444" },
  dayTextSelected: { color: "#000", fontWeight: "700" },
  close: { alignItems: "center", paddingTop: 12 },
  closeText: { color: "#B8955A", fontWeight: "600" },
});
