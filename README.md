# PS Automate for BeyondTrust

PS Automate for BeyondTrust is a lightweight helper utility written in C# that launches Microsoft Edge in a per-session profile with the BeyondTrust-specific configuration required for automated password safe workflows. The tool parses the `TargetURL` argument passed in from BeyondTrust, launches `msedgedriver` on a session-specific port, starts Microsoft Edge with the proper flags, and then immediately terminates the WebDriver process so that the browser remains open for the user.

# Disclaimer: if you use to inject passwords into the web applications, then this application MIGHT NOT BE FOR YOU!

## Why This Utility Matters
This code exists to eliminate the manual and error-prone steps engineers previously had to perform each time BeyondTrust initiated a password safe session. By scripting the browser bootstrap process, the organization gains several tangible benefits:

- **Consistent access to privileged sessions.** The helper guarantees that Edge always launches with the expected configuration, session isolation, and automation hooks, reducing failed launches that disrupt technicians and end users.
- **Reduced operational toil.** Automating the driver startup and cleanup removes repetitive tasks from support staff, allowing them to focus on remediation activities instead of babysitting session setup.
- **Improved auditability.** Centralized logging captures exactly how the session was launched, supporting compliance reviews and post-incident investigations without relying on manual notes.
- **Faster recovery from BeyondTrust regressions.** Because the utility is owned in-house, the team can deliver targeted fixes and enhancements instead of waiting on vendor hotfixes that may introduce additional problems.

## Features
- Extracts the BeyondTrust-provided `TargetURL` command-line argument.
- Creates an isolated Edge user data directory for the current Windows session.
- Starts `msedgedriver.exe` on a deterministic port based on the session ID.
- Launches Microsoft Edge in InPrivate mode pointing to the target URL.
- Cleans up by terminating the driver process after Edge is started.
- Logs activity to `C:\\Temp\\edge_launch.log` for troubleshooting.
- But I got to agree, if you use to inject passwords into the web applications, then this application MIGHT NOT BE FOR YOU!

## Requirements
- Windows host with Microsoft Edge installed at `C:\\Program Files (x86)\\Microsoft\\Edge\\Application\\msedge.exe`.
- BeyondTrust Password Safe or any automation capable of invoking this helper and supplying a `TargetURL` argument.
- `msedgedriver.exe` located at `C:\\Program Files\\BeyondTrust\\pbpsmon\\msedgedriver.exe`.
- .NET Framework 4.7.2 or newer (or .NET 6 SDK) to build from source.

## Building from Source
1. Open a Developer Command Prompt for Visual Studio or any shell with the .NET SDK available.
2. Compile the program:
   ```bash
   csc /target:exe /out:ps_automate.exe ps_automate.cs
   ```
   Alternatively, you can create a new .NET project and add `ps_automate.cs` to it, then build with `dotnet build`.

The compiled binary `ps_automate.exe` can then be distributed to the BeyondTrust environment.

## Usage
Run the executable with a `TargetURL` argument supplied by BeyondTrust:

```powershell
ps_automate.exe "TargetURL=https://example.com/login"
```

Upon execution the utility will:
1. Log the activity to `C:\\Temp\\edge_launch.log`.
2. Create a profile folder at `C:\\Temp\\EdgeProfiles\\Session_<SessionId>`.
3. Launch `msedgedriver.exe` and Microsoft Edge configured for the session.
4. Terminate the driver process, leaving the Edge browser running for the user.

If the `TargetURL` argument is missing or empty, the utility logs the issue and exits without attempting to launch Edge.

## Troubleshooting
- Verify that the paths in the code match the environment. Adjust `driverPath`, `baseProfileDir`, and log locations if needed.
- Ensure `C:\\Temp` is writable by the account executing the program.
- Check `edge_launch.log` for detailed error messages if Edge fails to start.

## BeyondTrust PS Automate Hotfix Concerns
- The hotfix offered for recent BeyondTrust PS Automate regressions is unacceptable because it fails to resolve the core problem and adds new limitations and restrictions.
- Requiring customers to upgrade to a patch that degrades the experience is unreasonable and shifts the burden onto end users.
- The suggested "Launch RemoteApp Mode" workaround is not viable in production: it creates new defects during testing, produces unusably tiny screen recordings on the multi-monitor setups (two to four displays) that most offices rely on, and introduces noticeably slower session launch times that create operational delays.
- Closing the web application no longer terminates the session; components like File Explorer remain open, causing confusion and inconsistency for users who expect the entire session to shut down when the browser closes.
- Overall, the current fix regresses functionality, increases risk, and confuses users. A proper hotfix or resolution is urgently required instead of a workaround that exacerbates the situation.

## License
This project is under the [Apache 2.0 license. ](https://github.com/StepSisStuck/PS_Automate-For-WebApp-BT/blob/main/LICENSE)
