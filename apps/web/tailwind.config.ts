import type { Config } from "tailwindcss";

const config: Config = {
  content: ["./app/**/*.{ts,tsx}", "./components/**/*.{ts,tsx}", "./features/**/*.{ts,tsx}"],
  theme: {
    extend: {
      colors: {
        surface: "#0c0e10",
        "surface-container-low": "#111416",
        "surface-container": "#171a1c",
        "surface-container-high": "#1d2022",
        "surface-container-highest": "#232629",
        "surface-bright": "#292c2f",
        primary: "#ff914d",
        secondary: "#8397ff",
        tertiary: "#ffd176"
      },
      fontFamily: {
        sans: ["Plus Jakarta Sans", "Inter", "system-ui", "sans-serif"]
      }
    }
  },
  plugins: []
};

export default config;
