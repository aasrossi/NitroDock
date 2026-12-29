# NitroDock
<p align="right">Latest Version: 1.0 | Build: 12282026</p>

---

This Windows Dock is a clean, fast launcher bar for your favorite apps, folders, files, drives, system folders, and Recycle Bin! I created it to fill a need I had since the original dock I was using has depreciated.

## Historical Tidbit

This was a remake, or clone, of its predecessor [RocketDock](https://punklabs.com/rocketdock) which is no longer supported and doesn't really work with Windows 11 very well. I emailed the original developers and explained what I was doing and they laughed, telling me that I was making a clone of a clone; yes [RocketDock](https://en.wikipedia.org/wiki/RocketDock) is a clone of the Mac OS X Aqua graphical user interface.

<br>

## Screenshots

### Dock on Desktop

<img width="114" height="495" alt="image" src="https://github.com/user-attachments/assets/e62ce81b-ddd7-4b29-b3e4-4f521811bc4c" />

<br>

### Icon Settings

<img width="522" height="502" alt="image" src="https://github.com/user-attachments/assets/3c92033a-ed13-4ff6-a2b9-c9c7f26726f9" />

<br>

### Dock Settings

<img width="482" height="492" alt="image" src="https://github.com/user-attachments/assets/b6d2c4cc-6853-41c5-b39c-b61b057a66df" />

<img width="482" height="492" alt="image" src="https://github.com/user-attachments/assets/02ac0107-a46b-4767-85e2-c7c1ecfac569" />

<img width="482" height="492" alt="image" src="https://github.com/user-attachments/assets/d87fc30f-eb7b-4ee5-bf71-17dc517e5df5" />

<br>

### Skin Editor and Icon Editor

<img width="982" height="722" alt="image" src="https://github.com/user-attachments/assets/af1e319c-c46b-404e-9ff9-37c4a91c37a8" />

<img width="782" height="712" alt="image" src="https://github.com/user-attachments/assets/61d86cc1-377a-48bf-bb4a-7e6b6842068b" />

<br><br>

## Why Use NitroDock

- **Fast and light:** Opens right away and stays out of your way without slowing down your computer.

- **Works like Windows should:** Drop files onto apps, folders, drives, or the Recycle Bin right on the dock.

- **A Recycle Bin that works:** Shows when your trash is empty or full, lets you drop files in to delete them safely, and lets you empty the bin in one click.

- **Make it look the way you want:** Comes with its own Skin Editor and Icon Editor built in, so you do not need extra programs to change how your dock looks.

- **No accounts or tracking:** Everything stays on your computer.

- **It Takes Over Where RocketDock Ended:** With its available source code, nobody has any reason to recreate it except to make it better.

<br>

## What It Can Do

### Everyday Dock Features

- **Put docks anywhere:** Place one or more docks on the left, right, top, or bottom of any monitor.

- **Stay neat:** Turn on Auto-Hide when you want more screen space, or Lock Items so you do not move or remove icons by accident.

- **See what is open:** Shows small dots next to running apps, and can hold minimized windows right on the dock.

- **Start with Windows:** Turn on one switch so NitroDock opens every time you turn on your PC.

- **Change any icon:** Right-click an icon and open **Icon Settings** to change its name, icon picture, or what it opens.


### Looks and Themes

- **Built-in 3D GlassShelf theme:** Places a clear glass shelf under every icon on your dock, no matter what icon size or screen edge you pick.

- **Use your own skins:** Supports RocketDock skins and normal picture skins, plus adjustable transparency, rounded corners, hover glow, and dividers.

- **Auto-updating icons:** Drop a new icon into the `Icons` folder and NitroDock picks it up right away.


### Built-in Tools

- **Clock:** Put a live analog or digital clock right on your dock.

- **RAM Monitor:** See how much memory your PC is using and free up idle memory in one click.

- **Skin Editor:** Turn any picture into a dock skin with a live preview.

- **Icon Editor:** Turn pictures or app icons into clean dock icons with shapes, background removal, shadows, borders, and color sliders.

## Project Folders

```text
NitroDock.slnx
├── NitroDock\                 # Main dock app
│   ├── Editors\Skin\          # Skin Editor
│   └── Editors\Icon\          # Icon Editor
├── NitroDock.Tests\           # Automated tests (322 tests)
└── NitroDock.Docs\            # Project notes
```

<br>

## How to Build It

### What You Need

- Windows 10 or Windows 11

- Visual Studio with the **.NET desktop development** workload (or the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0))

---

### Option 1: Build and Run in Visual Studio

1. Download or clone this repository to your computer.

2. Double-click `NitroDock.slnx` to open it in Visual Studio.

3. In the **Solution Explorer**, right-click **NitroDock** and click **Set as Startup Project**.

4. At the top toolbar, pick **Release** (or **Debug**) from the build dropdown.

5. Click **Build > Build Solution** (or press `Ctrl + Shift + B`) to build the dock and both editors.

6. Press **F5** (or click the green **Start** button) to run NitroDock.

   All three programs (`NitroDock.exe`, `NitroDockSkinEditor.exe`, and `NitroDockIconEditor.exe`) are saved together in `NitroDock\bin\Release` (or `NitroDock\bin\Debug`).

---

### Option 2: Build from the Command Line

```powershell
dotnet build NitroDock.slnx -c Release
```

Then open `NitroDock\bin\Release\NitroDock.exe`.

### Run the Tests

```powershell
dotnet run --project NitroDock.Tests -c Release
```
