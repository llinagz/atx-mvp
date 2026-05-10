const { spawn } = require("child_process");
const fs = require("fs");
const path = require("path");

const logPath = path.resolve(__dirname, "../../../.codex-logs/web-helper.log");
fs.mkdirSync(path.dirname(logPath), { recursive: true });
fs.appendFileSync(logPath, `helper started ${new Date().toISOString()}\n`);

const child = spawn(
  process.execPath,
  ["node_modules/next/dist/bin/next", "dev", "--hostname", "127.0.0.1", "--port", "3000"],
  {
    cwd: __dirname + "/..",
    stdio: ["ignore", fs.openSync(logPath, "a"), fs.openSync(logPath, "a")]
  }
);

child.on("exit", (code, signal) => {
  fs.appendFileSync(logPath, `child exited code=${code} signal=${signal}\n`);
});

setInterval(() => {}, 1000);
