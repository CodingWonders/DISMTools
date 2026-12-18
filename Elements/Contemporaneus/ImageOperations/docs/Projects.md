# Project operations

Namespace: `Elements.Contemporaneus.ImageOperations`

Folder: [Projects](../Projects)

## CreateProjectIO (operation 0)

Source: [Projects\CreateProjectIO.vb](../Projects/CreateProjectIO.vb)

Summary: Creates the folders (`settings`, `mount`, `scr_temp`, `unattend_xml`, `reports`, `DandI\<architecture>`) and files (`settings\project.ini`, `<name>.dtproj`) of a DISMTools project. The `reports` folder holds the image change history of the project (see [Change history](./index.md#change-history)).

Supports cancellation: **No**. Does not run DISM, so it writes no error level. Prerequisite and follow-up steps: none.

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionProjectName` | `ProjectName` | `String` | `projName` | The name of the project |
| `OptionProjectPath` | `ProjectPath` | `String` | `projPath` | The folder in which the project folder is created |

Common options used: `IsDebugged` (shows the stack trace when the project cannot be created).
