# Submission Checklist — StreamProcessor

**Student number:** _____0935386___________________________

**Submission date:** _____14-12-2026___________________________

**dotnet version:** ________10.0.403________________________

---

## Completed TODOs

Tick every TODO you have fully implemented and tested.

| TODO | Description | Done | Points | Test result |
|------|-------------|------|--------|-------------|
| 1.1 | Create validator threads | [x] | 5 ★ |succeeded |
| 1.2 | Start and join validator threads | [x] | 5 ★ | succeeded|
| 1.3 | Create, start, join transformer threads | [x] | 5 ★ | succeeded|
| 2.1 | Lock on shared invalid counter | [x] | 8 ★ | succeeded|
| 2.2 | Lock on shared result list | [x] | 7 ★ |succeeded |
| 3.1 | BoundedBuffer blocking queue | [x] | 20 ★ |succeeded |
| 4.1 | Two SemaphoreSlim fields | [x] | 7 | succeeded|
| 4.2 | Replace Monitor with SemaphoreSlim | [x] | 8 |succeeded |
| 5.1 | Create a deadlock | [x] | 7 | succeeded|
| 5.2 | Fix the deadlock | [x] | 8 |succeeded |
| 6.1 | Async aggregation with Task.Run | [x] | 8 | succeeded|
| 6.2 | Async file write with StreamWriter | [x] | 7 | succeeded|
| 7.1 | Named pipe server | [x] | 5 |succeeded |
| 7.2 | Named pipe client | [x] | 5 | succeeded|
| **Total** | | | **100** | |

★ = Required. Missing any ★ = automatic fail.

---

## Final Test Run

Fill in from your last `dotnet test` run.

| Metric | Value |
|--------|-------|
| Tests passed | / 24 |
| Tests failed | |
| Total elapsed | ms |

Fill in from your last `dotnet run --project src/StreamProcessor --quiet` run.

| Metric | Value |
|--------|-------|
| Generated | / 200 |
| Valid | 111|
| Invalid | 89|
| Valid + Invalid == 200 | [x] Yes ☐ No |
| Invariant violations | (must be 0) |
| Elapsed | ms 39|

---

## Swap Points Applied

| Swap | Applied | After which TODO |
|------|---------|-----------------|
| SWAP-1 in Program.cs (SimpleBuffer → BoundedBuffer) | [x] Yes ☐ No | 3.1 |
| SWAP-2 in Program.cs (sync → async aggregation) | [x] Yes ☐ No | 6.1 + 6.2 |

---

## Design Choices

Describe exactly **two** choices you made in your implementation.
What did you choose, what was the alternative, and why did you choose this way?
Maximum 100 words each.

### Choice 1 — use auto flush

> *Your answer here*
I chose AutoFlush = true instead of manually calling Flush() after every WriteLine(). This keeps the code simpler and ensures each JSON message is flushed automatically.
---

### Choice 2 — [give it a short title]

> *Your answer here*
I chose to replace the original automatic IsCompleted property with a lock-protected getter using _completed. The alternative was to keep the original property. My approach ensures synchronized access to the completion status and prevents inconsistent completion states between threads.
---

## Interview Preparation

Rate your own confidence for each stage (1 = not confident, 5 = very confident).

| Stage | Confidence (1–5) |
|-------|-----------------|
| 1 — Threads | 4|
| 2 — Locks | 4|
| 3 — BoundedBuffer |4 |
| 4 — Semaphores |4 |
| 5 — Deadlock |5 |
| 6 — Async | 3|
| 7 — IPC | 3|

---

## Declaration

I confirm that this submission is my own work.

**Signature:** _________Raihan Sahebali_______________________
