const { spawn } = require("child_process");

const child = spawn(
  process.execPath,
  ["node_modules/next/dist/bin/next", "dev", "--hostname", "127.0.0.1", "--port", "3010"],
  {
    cwd: __dirname + "/..",
    stdio: ["ignore", "pipe", "pipe"]
  }
);

const chunks = [];
let settled = false;

child.stdout.on("data", (chunk) => {
  chunks.push(chunk.toString());
});

child.stderr.on("data", (chunk) => {
  chunks.push(chunk.toString());
});

const sleep = (ms) => new Promise((resolve) => setTimeout(resolve, ms));

async function waitForServer() {
  for (let attempt = 0; attempt < 30; attempt++) {
    try {
      const response = await fetch("http://127.0.0.1:3010/home");
      if (response.ok) {
        return;
      }
    } catch {
      await sleep(500);
    }
  }

  throw new Error(`Next dev server did not become ready.\n${chunks.join("")}`);
}

async function smoke(path) {
  const response = await fetch(`http://127.0.0.1:3010${path}`);
  if (!response.ok) {
    throw new Error(`${path} returned ${response.status}`);
  }

  const html = await response.text();
  if (!html.includes("ATX")) {
    throw new Error(`${path} did not render ATX shell.`);
  }

  console.log(`PASS ${path}`);
}

async function run() {
  try {
    await waitForServer();
    await smoke("/home");
    await smoke("/groups");
    await smoke("/checkins");
    await smoke("/profile");
    settled = true;
  } finally {
    child.kill();
  }
}

run().catch((error) => {
  console.error(error);
  child.kill();
  process.exitCode = 1;
});

process.on("exit", () => {
  if (!settled) {
    child.kill();
  }
});
