const { spawn } = require("child_process");
const path = require("path");

const webRoot = path.join(__dirname, "..");
const repoRoot = path.join(__dirname, "..", "..", "..");
const dotnet = process.platform === "win32" ? "dotnet.exe" : "dotnet";

const chunks = [];
let webChild;
let apiChild;
let settled = false;

function track(child, label) {
  child.stdout.on("data", (chunk) => {
    chunks.push(`[${label}] ${chunk.toString()}`);
  });

  child.stderr.on("data", (chunk) => {
    chunks.push(`[${label}] ${chunk.toString()}`);
  });
}

function startWeb() {
  webChild = spawn(process.execPath, ["node_modules/next/dist/bin/next", "dev", "--hostname", "127.0.0.1", "--port", "3010"], {
    cwd: webRoot,
    stdio: ["ignore", "pipe", "pipe"]
  });
  track(webChild, "web");
}

function startApi() {
  apiChild = spawn(dotnet, ["run", "--project", "apps/api/src/ATX.Api/ATX.Api.csproj", "--no-build"], {
    cwd: repoRoot,
    stdio: ["ignore", "pipe", "pipe"]
  });
  track(apiChild, "api");
}

function stopChildren() {
  if (webChild && !webChild.killed) {
    webChild.kill();
  }

  if (apiChild && !apiChild.killed) {
    apiChild.kill();
  }
}

const sleep = (ms) => new Promise((resolve) => setTimeout(resolve, ms));

async function waitForUrl(url, label) {
  for (let attempt = 0; attempt < 40; attempt++) {
    try {
      const response = await fetch(url);
      if (response.ok) {
        return;
      }
    } catch {
      await sleep(500);
    }
  }

  throw new Error(`${label} did not become ready.\n${chunks.join("")}`);
}

async function smoke(pathname) {
  const response = await fetch(`http://127.0.0.1:3010${pathname}`);
  if (!response.ok) {
    throw new Error(`${pathname} returned ${response.status}`);
  }

  const html = await response.text();
  if (!html.includes("ATX")) {
    throw new Error(`${pathname} did not render ATX shell.`);
  }

  console.log(`PASS ${pathname}`);
}

async function run() {
  try {
    startApi();
    await waitForUrl("http://127.0.0.1:5160/", "ATX API");

    startWeb();
    await waitForUrl("http://127.0.0.1:3010/home", "Next dev server");

    await smoke("/home");
    await smoke("/groups");
    await smoke("/checkins");
    await smoke("/profile");
    settled = true;
  } finally {
    stopChildren();
  }
}

run().catch((error) => {
  console.error(error);
  stopChildren();
  process.exitCode = 1;
});

process.on("exit", () => {
  if (!settled) {
    stopChildren();
  }
});
