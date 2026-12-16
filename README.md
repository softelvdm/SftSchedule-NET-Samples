# SftSchedule/NET Samples

C# and VB.NET sample projects for **SftSchedule/NET 3.0**, Windows Forms scheduling controls for .NET 10 and the .NET Framework: a scheduler with day, week, month, year, timeline and agenda views, a navigator calendar and a task list.

![The SftSchedule/NET DemoSample](images/sftschedule-net.png)

**[Product page and free trial](https://softelvdm.com/Store/Product-Detail/Name/SftSchedule%20NET%203%200?ProductId=3143)** · **[Documentation](https://softelvdm.com/Documentation/SftSchedule%20NET%203%200)**

## What SftSchedule/NET does

- `SftSchedule` shows appointments, notes and tasks by day, work week, week, month and year, on a timeline and as an agenda, and lets the user add and change them
- `SftScheduleNavigator`, a month calendar that shows and selects the period of a schedule, and `SftScheduleTaskList`, a to-do list of its tasks
- Single and repeating appointments with iCalendar (RFC 5545) recurrence rules, all-day appointments, categories with colors, a busy status and reminders
- Resources such as people and rooms side by side, each with its own working hours, and optional time zones with a second time ruler
- Data binding in both directions to tables, binding sources and lists of objects, and import and export of iCalendar (.ics) files
- Editing in place, moving, copying and resizing with the mouse, built-in dialogs, undo and redo, copy and paste
- Printing and print preview of the schedule's views
- Any culture and its calendar system, and texts in English, French, German and Spanish that can be switched while the application runs
- Dark mode that follows the application or the Windows setting (`DarkMode` set to `Application` or `Auto`), Windows High Contrast, Per-Monitor v2 DPI, right-to-left layouts, and UI Automation for screen readers
- .NET 10 (or later) and .NET Framework 4.7 (or later), Visual Studio 2019 or later
- Applications you build with SftSchedule/NET ship royalty-free

## Samples

| Sample | C# | VB.NET | Shows |
| --- | --- | --- | --- |
| DemoSample | [CSharp/DemoSample](CSharp/DemoSample) | [VB/DemoSample](VB/DemoSample) | A schedule of two people and a room with its notes and tasks, a navigator and a task list, with options that change the view, the resources side by side, the working hours, a second time zone, the culture, the language of its texts and other properties |
| EventViewer | [CSharp/EventViewer](CSharp/EventViewer) | [VB/EventViewer](VB/EventViewer) | The events of the schedule, the navigator and the task list, with an option that refuses appointments outside of the working hours |
| Bookings | [CSharp/Bookings](CSharp/Bookings) | [VB/Bookings](VB/Bookings) | Rooms and bookings kept in a DataSet, with iCalendar files, printing, undo and a refused double booking |

The documentation's [Samples](https://softelvdm.com/Documentation/SftSchedule%20NET%203%200/Topic/g_samples) topic has a page for each sample.

## Building the samples

1. Install SftSchedule/NET from the [product page](https://softelvdm.com/Store/Product-Detail/Name/SftSchedule%20NET%203%200?ProductId=3143); the free trial works. Setup installs the controls in `C:\Program Files (x86)\Softelvdm\SftSchedule NET 3.0\Bin`, where the sample projects look for them. The DemoSample also embeds the texts files from the installation's `Texts` folder.
2. Open a sample's `.sln` file in Visual Studio and run it.

If the controls are installed in another folder, set the `SftScheduleNETBin` environment variable to their `Bin` folder, or change the default in `Directory.Build.props`.

The samples are .NET Framework 4.8 projects. A .NET 10 project references the `Softelvdm.SftScheduleNET` NuGet package that Setup installs, as described in [Using SftSchedule/NET with .NET 10](https://softelvdm.com/Documentation/SftSchedule%20NET%203%200/Topic/g_dotnet10).

## AI coding assistants

GitHub Copilot, Claude Code and other assistants that support remote MCP servers can search and read the SftSchedule/NET documentation through `https://softelvdm.com/mcp` after you sign in once with a softelvdm.com account. The documentation is also published as [llms.txt](https://softelvdm.com/llms.txt).

## License

The sample code in this repository is available under the [MIT License](LICENSE), so you can copy it into your own applications. SftSchedule/NET itself is commercial software, licensed under the [Softel vdm License Agreement](https://softelvdm.com/Purchase/License%20Agreement).
