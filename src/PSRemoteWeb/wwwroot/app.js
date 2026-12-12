const form = document.querySelector("#connect-form");
const message = document.querySelector("#form-message");
const state = document.querySelector("#state");

function isBase64(value) {
  try {
    return value.length > 0 && btoa(atob(value)) === value;
  } catch {
    return false;
  }
}

form.addEventListener("submit", async (event) => {
  event.preventDefault();
  message.textContent = "";
  const payload = {
    host: document.querySelector("#host").value.trim(),
    accountIdBase64: document.querySelector("#account").value.trim(),
    pin: document.querySelector("#pin").value.trim()
  };

  if (!/^\d{8}$/.test(payload.pin)) {
    message.textContent = "PIN must contain exactly 8 digits.";
    return;
  }
  if (!isBase64(payload.accountIdBase64)) {
    message.textContent = "Account ID must be valid Base64.";
    return;
  }

  try {
    const response = await fetch("/api/register", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(payload)
    });
    const result = await response.json();
    message.textContent = result.message || result.error || "Request finished.";
    state.textContent = "ENGINE OFFLINE";
  } catch {
    message.textContent = "Cannot reach the local application.";
  }
});

fetch("/api/status")
  .then(r => r.json())
  .then(data => {
    state.textContent = data.streaming ? "CONNECTED" : "ENGINE OFFLINE";
  })
  .catch(() => {
    state.textContent = "SERVER OFFLINE";
  });
