"""Run thirteen self-checking labs; optionally start an isolated RabbitMQ broker."""
import argparse
import json
import os
from pathlib import Path
import secrets
import shutil
import socket
import subprocess
import tempfile
import time
import uuid

ROOT = Path(__file__).resolve().parent
BROKER = {"rabbit-mandatory-confirm", "rabbit-confirm-business-boundary", "rabbit-cumulative-ack"}
LABS = [
    "rabbit-mandatory-confirm", "rabbit-confirm-business-boundary", "rabbit-delivery-memory",
    "rabbit-cumulative-ack", "rabbit-channel-ownership", "outbox-atomic-enlistment",
    "outbox-replay-inbox", "retry-capped-jitter", "embedding-cardinality-guard",
    "embedding-projection-identity", "rag-readexactly-frame", "rag-session-operation-gate",
    "consumer-rate-concurrency",
]


def command(args, **kwargs):
    result = subprocess.run(args, capture_output=True, text=True, timeout=180, **kwargs)
    if result.returncode:
        raise RuntimeError(f"{Path(args[0]).name} failed ({result.returncode}):\n" +
            (result.stdout + result.stderr)[-3000:])
    return result.stdout.strip()


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--broker", action="store_true", help="Run all 13 labs using a disposable local broker")
    parser.add_argument("--image", default="rabbitmq:4.2.4", help="Official local test image; not a deployment recommendation")
    parser.add_argument("--dotnet", default=shutil.which("dotnet"))
    parser.add_argument("--receipt", type=Path)
    args = parser.parse_args()
    if not args.dotnet:
        parser.error("Install a .NET 11 SDK or pass --dotnet")
    environment = os.environ.copy()
    receipt = {"invoker_sdk": command([args.dotnet, "--version"]), "broker_image": None, "labs": []}
    container = None
    try:
        if args.broker:
            name = "xnata-platform-labs-" + uuid.uuid4().hex
            user, password = "lab_" + uuid.uuid4().hex, secrets.token_urlsafe(32)
            # Credentials exist only in a private temp file/container/child environment.
            with tempfile.TemporaryDirectory(prefix="xnata-broker-") as scratch:
                envfile = Path(scratch) / "broker.env"
                envfile.write_text(f"RABBITMQ_DEFAULT_USER={user}\nRABBITMQ_DEFAULT_PASS={password}\n")
                envfile.chmod(0o600)
                container = command(["docker", "run", "--detach", "--name", name,
                    "--env-file", str(envfile), "--publish", "127.0.0.1::5672", args.image])
            print("Started isolated RabbitMQ; waiting for readiness.", flush=True)
            port = command(["docker", "port", container, "5672/tcp"]).rsplit(":", 1)[1]
            end = time.monotonic() + 90
            while True:
                # Do not start a root Erlang CLI while the entrypoint initializes
                # its cookie: it can create a root-owned cookie before privilege drop.
                try:
                    # A Docker port proxy may accept TCP before AMQP is ready.
                    with socket.create_connection(("127.0.0.1", int(port)), timeout=1) as probe:
                        probe.sendall(b"AMQP\x00\x00\x09\x01")
                        response = probe.recv(1)
                        if response != b"\x01":
                            raise OSError("AMQP connection.start has not arrived")
                    break
                except OSError:
                    pass
                if command(["docker", "inspect", "--format", "{{.State.Running}}", container]) != "true":
                    raise RuntimeError("Isolated broker exited before opening its AMQP listener")
                if time.monotonic() > end:
                    raise TimeoutError("Isolated broker did not become ready within 90 seconds")
                time.sleep(1)
            environment.update(XNATA_RABBIT_PORT=port, XNATA_RABBIT_USER=user, XNATA_RABBIT_PASSWORD=password)
            receipt["broker_image"] = args.image
            receipt["broker_version"] = command(["docker", "exec", "--user", "rabbitmq", container, "rabbitmqctl", "version"])
        for slug in LABS:
            if slug in BROKER and not args.broker:
                continue
            output = command([args.dotnet, "run", "--project", str(ROOT / slug / "Demo.csproj"), "--no-launch-profile"], env=environment, cwd=ROOT / slug)
            receipt["labs"].append({"slug": slug, "sdk": command([args.dotnet, "--version"], cwd=ROOT / slug), "result": "passed", "stdout": output})
            print(f"PASS {slug}\n{output}", flush=True)
        if args.receipt:
            args.receipt.write_text(json.dumps(receipt, indent=2) + "\n")
    finally:
        if container:
            # Only the exact container returned by this invocation is removed.
            command(["docker", "rm", "--force", "--volumes", container])


if __name__ == "__main__":
    main()
