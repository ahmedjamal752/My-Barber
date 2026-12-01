const { spawn, spawnSync } = require("node:child_process");
const dgram = require("node:dgram");
const net = require("node:net");
const path = require("node:path");

const projectRoot = path.resolve(__dirname, "..");
const isWindows = process.platform === "win32";

function runDockerCompose(args, env = process.env) {
  const result = spawnSync("docker", ["compose", ...args], {
    cwd: projectRoot,
    env,
    shell: isWindows,
    stdio: "inherit",
  });

  if (result.error) {
    throw new Error(`Could not run Docker Compose: ${result.error.message}`);
  }
  if (result.status !== 0) {
    throw new Error(`Docker Compose exited with code ${result.status ?? "unknown"}.`);
  }
}

function getPhoneReachableAddress() {
  const override = process.env.PHONE_HOST_IP?.trim();
  if (override) {
    if (!net.isIPv4(override)) {
      throw new Error("PHONE_HOST_IP must be a valid IPv4 address.");
    }
    return Promise.resolve(override);
  }

  return new Promise((resolve, reject) => {
    const socket = dgram.createSocket("udp4");

    socket.once("error", (error) => {
      socket.close();
      reject(
        new Error(
          `Could not detect the PC's LAN IP. Set PHONE_HOST_IP to its Wi-Fi IPv4 address. ${error.message}`,
        ),
      );
    });

    // UDP connect selects the default-route interface without sending a packet.
    socket.connect(53, "1.1.1.1", () => {
      const address = socket.address().address;
      socket.close();

      if (!net.isIPv4(address) || address.startsWith("127.") || address.startsWith("169.254.")) {
        reject(
          new Error("Could not detect a phone-reachable LAN IP. Set PHONE_HOST_IP to the PC's Wi-Fi IPv4 address."),
        );
        return;
      }

      resolve(address);
    });
  });
}

async function main() {
  try {
    const address = await getPhoneReachableAddress();

    if (process.argv.includes("--docker")) {
      const env = {
        ...process.env,
        PHONE_HOST_IP: address,
        EXPO_PUBLIC_API_URL: `http://${address}:8080`,
      };

      console.log(`Phone API URL: ${env.EXPO_PUBLIC_API_URL}`);
      console.log(`Expo will advertise ${address}:8081.`);
      console.log("Building and starting the complete Docker Compose stack...");
      runDockerCompose(["up", "--build"], env);
      return;
    }

    console.log("Stopping the Docker Expo service to free port 8081...");
    runDockerCompose(["stop", "expo"]);

    console.log("Starting the API and database containers...");
    runDockerCompose(["up", "-d", "mysql", "api"]);

    const env = {
      ...process.env,
      EXPO_PUBLIC_API_URL: `http://${address}:8080`,
    };

    console.log(`Phone API URL: ${env.EXPO_PUBLIC_API_URL}`);
    console.log("Starting Expo Go's LAN development server...");

    const npmCommand = isWindows ? "npm.cmd" : "npm";
    const expo = spawn(npmCommand, ["run", "dev", "--", "--lan"], {
      cwd: projectRoot,
      env,
      shell: isWindows,
      stdio: "inherit",
    });

    expo.once("error", (error) => {
      console.error(`Could not start Expo: ${error.message}`);
      process.exitCode = 1;
    });
    expo.once("exit", (code, signal) => {
      process.exitCode = code ?? (signal ? 1 : 0);
    });
  } catch (error) {
    console.error(error instanceof Error ? error.message : String(error));
    process.exitCode = 1;
  }
}

void main();
