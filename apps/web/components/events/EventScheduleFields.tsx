"use client";

import { TextField } from "@/components/ui/TextField";
import { useState } from "react";

type EventScheduleFieldsProps = {
  startDate?: string;
  endDate?: string;
  closeDayOffset?: 0 | 1 | 2 | 3;
  closeTime?: string;
};

export function EventScheduleFields({
  startDate = "",
  endDate = "",
  closeDayOffset = 0,
  closeTime = "06:00"
}: EventScheduleFieldsProps) {
  const [durationType, setDurationType] = useState(startDate && startDate !== endDate ? "range" : "single");
  const [closeDayOffsetValue, setCloseDayOffsetValue] = useState(String(closeDayOffset));

  return (
    <>
      <fieldset className="surface-card stack-tight" style={{ padding: 16 }}>
        <legend className="field-label">Duracion</legend>
        <label className="cluster">
          <input
            checked={durationType === "single"}
            name="durationType"
            onChange={() => setDurationType("single")}
            type="radio"
            value="single"
          />
          <span>Un dia</span>
        </label>
        <label className="cluster">
          <input
            checked={durationType === "range"}
            name="durationType"
            onChange={() => setDurationType("range")}
            type="radio"
            value="range"
          />
          <span>Intervalo de fechas</span>
        </label>
      </fieldset>
      <TextField
        defaultValue={startDate}
        label={durationType === "single" ? "Fecha del evento" : "Fecha de inicio"}
        name="startDate"
        required
        type="date"
      />
      {durationType === "range" ? (
        <TextField defaultValue={endDate} label="Fecha de fin" min={startDate || undefined} name="endDate" required type="date" />
      ) : null}
      <fieldset className="surface-card stack-tight" style={{ padding: 16 }}>
        <legend className="field-label">Cierre de check-ins</legend>
        <TextField
          defaultValue={closeDayOffsetValue}
          label="Dias de margen tras el ultimo dia"
          min={0}
          max={3}
          name="checkInCloseDayOffset"
          onChange={(event) => setCloseDayOffsetValue(event.target.value)}
          required
          type="number"
        />
      </fieldset>
      {closeDayOffsetValue !== "0" ? (
        <TextField defaultValue={closeTime.slice(0, 5)} label="Hora limite" name="checkInCloseTime" required step={60} type="time" />
      ) : null}
    </>
  );
}
