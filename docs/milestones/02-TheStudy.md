# Milestone 02 — The Study

## Goal

Open The Study from the Entry Hall and have a live conversation with an OpenAI-powered assistant on the Galaxy Fold. Start with text, streaming replies, and enough context to answer a follow-up in the same session.

## First slice

- The Study displays the conversation, a message composer, and a way to stop a reply. Chats are saved on the device and can be reopened after restarting the app. The saved list shows each chat's topic, companion, and how many messages and characters are included in the next request's conversation history.
- The Assistant module owns message history and the chat workflow. The Manor host owns navigation and composes the chat client. Chat uses a small streaming port so the Study can be exercised with a test adapter. A C# relay calls the OpenAI Responses API and keeps the OpenAI key on the server. For the Fold proof, run the relay privately with access restricted to the owner.
- Choose Jen, Aytee, Dancer, or Pixie in the Changing Room. The host sends the selected companion's personality and room with each request. The Study sets the daily-assistant role and animates the companion on entry and during replies. The Summoning Room familiar role is defined for its future workflow. Reopening a chat restores its latest companion. Changing companions applies to the next reply and keeps previous replies attributed to their original speakers. Edit and save each companion's personality prompt in the Changing Room. Prompts stay on the device and the Study uses the saved text on the next send.

The Study [discovers the PC relay on the home network](../Build.md#run-the-study-relay) when sending a message. An ADB reverse tunnel remains available for loopback testing. The Assistant module owns the on-device chat archive and sends up to ten completed exchanges from the active chat. The relay uses the Responses API with response storage disabled. Each chat can use the relay default or an OpenAI model ID chosen in Chats.

## Continuing a Codex conversation

The Responses API powers conversations created by The Manor. It has no documented endpoint for opening a desktop Codex thread or reading ChatGPT memory. OpenAI supports continuing a desktop task on a paired phone through ChatGPT mobile. If continuing a Codex thread *inside* The Study is required, test the official Codex SDK against a disposable desktop thread on the PC first. The SDK documents resuming a thread by ID. Resuming a thread created by this desktop app from a local relay still needs verification. Do not use this project's private conversations for that test.

See the [Responses API conversation-state guide](https://developers.openai.com/api/docs/guides/conversation-state), [streaming guide](https://developers.openai.com/api/docs/guides/streaming-responses), [API key safety guidance](https://help.openai.com/en/articles/5112595-best-practices-for-api-key-safety), [Codex SDK](https://learn.chatgpt.com/docs/codex-sdk) and [ChatGPT mobile remote access](https://learn.chatgpt.com/docs/changelog#june-2026).

## Acceptance on the Fold

- [ ] Start the PC relay in LAN mode and send from the Fold on the same network. Restart the relay and send again without entering a relay code.
- [ ] Edit one companion's prompt, restart the app, and verify the edit persists and reaches the next Study reply.
- [ ] Enter The Study and send a message. Read the reply as it arrives.
- [ ] Ask a follow-up that refers to the first message. Leave for the Entry Hall and reopen The Study with that conversation still visible.
- [ ] Stop a reply and send another message. If the relay is unavailable, see an actionable error and keep the draft or sent message visible.
- [ ] Choose a different companion in the Changing Room. Confirm the Study sprite, reply attribution, and voice follow the selection.
- [ ] Create and name a second chat, choose a model, then reopen the first chat. Restart the app and check the saved topic, companion, model, and context size.
- [ ] Verify the folded and unfolded layouts with the keyboard open.
- [ ] Verify the Android package contains no OpenAI API key.
