## Nerve Solutions - Socket Programming Assignment

This repository contains a complete TCP Client-Server application developed in C# (.NET Core) according to the specifications provided by Nerve Solutions.

### Key Features Implemented:
* *Part A (Dynamic Data Query):* Server holds the target dictionary structure and returns the system timestamp strictly at 1-second intervals based on the dynamic query value matched (e.g., SetA-Two).
* *Part B (Asynchronous Multi-threading):* Handles multiple concurrent client sessions seamlessly without blocking or dropping connections using Task.Run.
* *Part B (Data Security Layer):* Embedded XOR encryption/decryption mechanism secures all outbound and inbound message packets across the active stream.
* *Part B (Configurable Nodes):* IP Address and Port endpoints are fully user-configurable via the terminal environment.

### How to Run:
1. First, build and execute the *NerveServer* project. Press Enter to select the default IP (127.0.0.1) and Port (8080).
2. Execute the *NerveClient* project (open multiple terminal instances if testing concurrent loads).
3. Provide the query string (e.g., SetA-Two) and observe the streamed responses.
