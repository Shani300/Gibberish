# Gibberish ️

> You type a whole sentence, look up at the screen, and find... `nv bang`?
> Don't delete it! It's not nonsense, it's just **מה נשמע** in disguise.

Has it ever happened to you that you accidentally typed in English when you meant to type in Hebrew? **Gibberish** is a small Windows program that turns text typed in the wrong language into what you meant to write, from English to Hebrew and vice versa. Press a keyboard shortcut, and it's fixed. No retyping!

| You typed | You meant |
| --- | --- |
| `akuo` | שלום |
| `nv bang` | מה נשמע |
| `יקךךם` | hello |
| `אישמל טםו` | thank you |

## 📥 Install

1. **[Open the download page](https://github.com/Shani300/Gibberish/releases/latest)** and, under **Assets**, click the file that starts with `Gibberish-Setup`.
2. Open the downloaded file.
3. Choose Hebrew or English for the installation, and follow the steps on the screen.

**Does Windows show a blue "Windows protected your PC" message?** It can appear because the installer is not digitally signed. If you downloaded the file from the page above, click **More info** and then **Run anyway**.

**You need:** Windows 11, or Windows 10 (version 1803 or newer). On older versions of Windows, you may need to install [.NET Framework 4.7.2](https://dotnet.microsoft.com/download/dotnet-framework) first. The installer will tell you if it is missing.

## ✨ How to use it

Gibberish works in the background, in most programs where you can type.

| What do you want to fix? | What to do |
| --- | --- |
| **Part of the text** | Select it with the mouse, then press **Ctrl + Shift + Z** |
| **Everything in the current text box** | Click inside the box, then press **Ctrl + Shift + A** |
| **Part of the text, using only the mouse** | Select it, then click the **middle mouse button** (the wheel) |

Let go of the keys after pressing them. The text changes once they are released.

**Try it now:** type `akuo` anywhere, select it, and press **Ctrl + Shift + Z**. You should see שלום.

> ⚠️ In a long document, **Ctrl + Shift + A** converts the *whole* document. To fix just one sentence, select it and use **Ctrl + Shift + Z**.

## ⚙️ Settings

Gibberish lives next to the clock, at the bottom corner of the screen. If you don't see its icon, click the small arrow (**^**) there. **Double-click the icon** to open the window.

Closing the window with **X** does not stop the program. To close it completely, right-click the icon next to the clock and choose **יציאה** (Exit).

## 💡 Something not working?

- **Nothing happens when I press the shortcut.** Check that the Gibberish icon is next to the clock and that the program is not paused (**מושהה**). If you are using Ctrl + Shift + Z, make sure the text is selected.
- **The middle mouse button stopped opening links in a new tab.** While the middle-click option is on, Gibberish takes over that button. Turn the option off in the window.
- **Ctrl + Shift + Z or Ctrl + Shift + A used to do something else in my program.** Gibberish uses these shortcuts while it is running. Pause it when you need the original action.
- **It doesn't work in one specific program.** Programs that run as administrator may block Gibberish.
- **My capital letters are missing.** Hebrew has no capital letters, so text converted from Hebrew to English always comes out in lowercase.

## 🔒 Privacy

Gibberish works entirely on your computer. It does not save what you type or send it over the internet. To convert text it briefly uses the clipboard (copy and paste), and then puts back what you had copied before.

## 🗑️ Uninstall

Close Gibberish (right-click the icon and choose **יציאה**). Then open Windows **Settings → Apps**, find **Gibberish**, and choose **Uninstall**.

---

## 👩‍💻 For developers: building from source

Gibberish is a C# Windows Forms app for .NET Framework 4.7.2. It uses the [MouseKeyHook](https://www.nuget.org/packages/MouseKeyHook) package for its global shortcuts.

**To run it:** open `Gibberish.sln` in Visual Studio and press F5.

**To build the installer:** install Visual Studio (or the Build Tools) 2017 or newer and [Inno Setup](https://jrsoftware.org/isdl.php) 6 or 7, then run:

```bat
installer\build-installer.cmd
```

The installer is created in the `dist` folder.

---

Made by Shani Eytan © 2027
