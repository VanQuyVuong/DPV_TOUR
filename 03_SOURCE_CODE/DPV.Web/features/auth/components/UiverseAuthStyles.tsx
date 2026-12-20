/*
 * From Uiverse.io by Yaya12085 - https://uiverse.io/Yaya12085/short-turtle-53
 * MIT License, Copyright (c) Yaya12085 (Yaya Mohamed)
 */
"use client";

const UIVERSE_AUTH_CSS = `
@keyframes dpv-uiverse-pulse {
  from {
    transform: scale(0.9);
    opacity: 1;
  }
  to {
    transform: scale(1.8);
    opacity: 0;
  }
}

.dpv-uiverse-form {
  display: flex;
  flex-direction: column;
  gap: 8px;
  width: 100%;
  max-width: 460px;
  margin: 0 auto;
  background-color: #fff;
  padding: 14px 18px;
  border-radius: 20px;
  position: relative;
}

.dpv-uiverse-form-compact {
  gap: 5px;
  padding: 2px 10px;
}

.dpv-uiverse-title {
  font-size: 22px;
  color: royalblue;
  font-weight: 600;
  letter-spacing: -0.5px;
  position: relative;
  display: flex;
  align-items: center;
  padding-left: 26px;
  margin: 0;
  line-height: 1.2;
}

.dpv-uiverse-title::before,
.dpv-uiverse-title::after {
  position: absolute;
  content: "";
  height: 16px;
  width: 16px;
  border-radius: 50%;
  left: 0;
  background-color: royalblue;
}

.dpv-uiverse-title::before {
  width: 18px;
  height: 18px;
  background-color: royalblue;
}

.dpv-uiverse-title::after {
  width: 18px;
  height: 18px;
  animation: dpv-uiverse-pulse 1s linear infinite;
}

.dpv-uiverse-message,
.dpv-uiverse-signin {
  color: rgba(88, 87, 87, 0.822);
  font-size: 13px;
  margin: 0;
}

.dpv-uiverse-signin {
  text-align: center;
}

.dpv-uiverse-signin a {
  color: royalblue;
  font-weight: 600;
}

.dpv-uiverse-signin a:hover {
  text-decoration: underline royalblue;
}

.dpv-uiverse-flex {
  display: flex;
  width: 100%;
  gap: 8px;
}

@media (max-width: 639px) {
  .dpv-uiverse-flex {
    flex-direction: column;
  }
}

.dpv-uiverse-field {
  display: flex;
  flex-direction: column;
  gap: 4px;
  width: 100%;
}

.dpv-uiverse-label {
  position: relative;
  display: block;
  width: 100%;
}

.dpv-uiverse-input {
  width: 100%;
  padding: 7px 10px 14px 10px;
  outline: 0;
  border: 1px solid rgba(105, 105, 105, 0.397);
  border-radius: 10px;
  font-size: 13px;
  color: #0f172a;
  background-color: #fff;
  transition: border-color 0.2s ease, background-color 0.2s ease;
}

.dpv-uiverse-input:focus {
  border-color: royalblue;
}

.dpv-uiverse-input:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.dpv-uiverse-input-toggle {
  padding-right: 48px;
}

.dpv-uiverse-input-error {
  border-color: #dc2626;
  background-color: #fef2f2;
}

.dpv-uiverse-span {
  position: absolute;
  left: 10px;
  top: 10px;
  color: grey;
  font-size: 0.85em;
  cursor: text;
  transition: 0.3s ease;
  pointer-events: none;
}

.dpv-uiverse-input:placeholder-shown + .dpv-uiverse-span {
  top: 10px;
  font-size: 0.85em;
}

.dpv-uiverse-input:focus + .dpv-uiverse-span,
.dpv-uiverse-input:not(:placeholder-shown) + .dpv-uiverse-span,
.dpv-uiverse-input:valid + .dpv-uiverse-span {
  top: 22px;
  font-size: 0.65em;
  font-weight: 600;
}

.dpv-uiverse-input:valid + .dpv-uiverse-span {
  color: green;
}

.dpv-uiverse-input-error + .dpv-uiverse-span,
.dpv-uiverse-input-error:valid + .dpv-uiverse-span {
  color: #dc2626;
}

.dpv-uiverse-pwd-btn {
  position: absolute;
  right: 10px;
  top: 50%;
  transform: translateY(-50%);
  border: none;
  background: transparent;
  color: #64748b;
  font-size: 12px;
  font-weight: 600;
  cursor: pointer;
  padding: 4px 6px;
  border-radius: 6px;
}

.dpv-uiverse-pwd-btn:hover {
  color: royalblue;
}

.dpv-uiverse-submit {
  border: none;
  outline: none;
  background-color: royalblue;
  padding: 8px 10px;
  border-radius: 10px;
  color: #fff;
  font-size: 15px;
  font-weight: 600;
  cursor: pointer;
  transition: background-color 0.3s ease, opacity 0.2s ease;
}

.dpv-uiverse-submit:hover:not(:disabled) {
  background-color: rgb(56, 90, 194);
}

.dpv-uiverse-submit:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}
`;

export function UiverseAuthStyles() {
  return <style>{UIVERSE_AUTH_CSS}</style>;
}
