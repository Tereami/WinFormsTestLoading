# WinFormsTestLoading

A simple application demonstrating a background timer (Threading.Timer - running in a different thread) and UI updates without blocking the UI.
A meaningful separation of the backend and UI is implemented (the backend is unaware of the UI, and vice versa). UI updates are performed via IProgress, and communication with the service is via an Event Subscription.
Background process execution is based on ApplicationContext.

UI:
- FormMain with service status display and Progressbar
- FormSettings with settings
- TrayIcon with context menu
Timer delay is implemented via Task.Delay and Thread.Sleep.
Thread safety is additionally ensured using lock().

![screenshot](/WinFormsTestLoading/screenshot.png)

WindowsForms, .NET8
