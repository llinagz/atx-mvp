const { spawn } = require("node:child_process");
const fs = require("node:fs");
const path = require("node:path");

const root = path.resolve(__dirname, "..");
const webDir = path.join(root, "apps", "web");
const logDir = path.join(root, ".codex-logs");

fs.mkdirSync(logDir, { recursive: true });

const out = fs.openSync(path.join(logDir, "web.out.log"), "a");
const err = fs.openSync(path.join(logDir, "web.err.log"), "a");
const wrapperLog = fs.openSync(path.join(logDir, "web-wrapper.log"), "a");

fs.writeSync(wrapperLog, `wrapper started pid=${process.pid}\n`);

const child = spawn(
  process.execPath,
  [
    path.join(webDir, "node_modules", "next", "dist", "bin", "next"),
    "dev",
    "--hostname",
    "0.0.0.0",
    "--port",
    "3000",
  ],
  {
    cwd: webDir,
    env: {
      ...process.env,
      NEXT_PUBLIC_API_BASE_URL: "http://127.0.0.1:5160/api",
    },
    stdio: ["pipe", out, err],
    windowsHide: true,
  },
);

child.stdin.write("\n");
fs.writeSync(wrapperLog, `next spawned pid=${child.pid}\n`);

child.on("exit", (code, signal) => {
  fs.writeSync(wrapperLog, `next exited code=${code} signal=${signal}\n`);
  fs.writeSync(err, `next dev exited with code=${code} signal=${signal}\n`);
  process.exit(code ?? 1);
});

process.on("exit", (code) => {
  fs.writeSync(wrapperLog, `wrapper exited code=${code}\n`);
});

setInterval(() => {
  if (!child.killed) {
    child.stdin.write("\n");
  }
}, 60_000);
