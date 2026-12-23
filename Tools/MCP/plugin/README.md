# DISMTools plugin

Lets your AI agent show what DISMTools knows about your Windows images, and propose changes to the mounted image of your project. Nothing is changed until you accept it in the DISMTools window, and installations can never be changed.

| Skill | What it does |
|---|---|
| `status` | The open project, its image, and what is loaded |
| `items` | Packages, features, AppX packages, capabilities or drivers of the image |
| `image-file` | The images in a WIM, ESD or SWM file, without mounting it |
| `mounted-images` | The images mounted on this computer |
| `history` | The changes made to the images of the project |
| `windows` | The open DISMTools windows |
| `services` | The services of the image |
| `change` | Proposes changes to the image, or saving, unmounting or mounting it |
| `plan` | Whether you accepted those changes, and how they went |

## Before installing

The plugin only has the skills. Your agent connects to DISMTools with its MCP server, which has to be added separately:

1. In DISMTools, go to **Tools > Options > Model Context Protocol** and enable the MCP server.
2. In **Agent Connectors**, add DISMTools to your app, or copy the configuration. Then restart the app.
3. To use `change`, also allow your agent to propose changes in **Server Behavior**.

The server is not part of the plugin because apps make a copy of their plugins, and the server only works from the folder of DISMTools.

## Installing

In these steps, `<folder>` is the full path of `tools\MCP` in the folder of DISMTools, such as `C:\Program Files\DISMTools\Preview\tools\MCP`. If the path has spaces, put quotes around it.

After updating DISMTools, update the plugin in your app too, as most apps keep their own copy.

| App | Steps | Using a skill |
|---|---|---|
| Claude Code | `claude plugin marketplace add <folder>\plugin`, then `claude plugin install dismtools@dismtools` | `/dismtools:status` |
| Codex | `codex plugin marketplace add <folder>`, then install DISMTools from the Plugins Directory of the desktop app | `$` and the skill |
| Cursor | Copy `<folder>\plugin` to `%USERPROFILE%\.cursor\plugins\local\dismtools`, and reload | Ask for it |
| Devin Desktop (formerly Windsurf) and Devin CLI | `devin plugins install --local <folder>\plugin` | `/dismtools:status` |
| Gemini CLI | `gemini extensions install <folder>\plugin` | `/dismtools:status` |
| GitHub Copilot CLI | `copilot plugin marketplace add <folder>\plugin`, then `copilot plugin install dismtools@dismtools` | Ask for it |
| Visual Studio Code | **Chat: Install Plugin from Source**, then enter `<folder>\plugin` | `/` and the skill |

In all of them you can also just ask, such as "which features are disabled in this image?".

Visual Studio has no plugins of this kind, but it reads personal skills. Copy the folders inside `plugin\skills` to `%USERPROFILE%\.copilot\skills`.

## Files

| File | Used by |
|---|---|
| `plugin.json` | Apps that support [Agent Plugins 1.0](https://agent-plugins.org): Codex, Cursor, GitHub Copilot and Visual Studio Code |
| `.claude-plugin` | Claude Code and Devin |
| `gemini-extension.json`, `commands` | Gemini CLI |
| `skills` | All of them |
| `..\.agents\plugins\marketplace.json` | Codex, to find the plugin |

Skills only use `name` and `description`, which are the fields that every app understands. When anything changes, raise the version in `plugin.json`, `.claude-plugin\plugin.json` and `gemini-extension.json`.

## Documentation of each app

- [Codex](https://developers.openai.com/codex/plugins/build)
- [Cursor](https://cursor.com/docs/reference/plugins)
- [Devin](https://docs.devin.ai/cli/extensibility/plugins/overview)
- [Gemini CLI](https://geminicli.com/docs/extensions/reference/)
- [GitHub Copilot CLI](https://docs.github.com/en/copilot/reference/copilot-cli-reference/cli-plugin-reference)
- [Visual Studio](https://learn.microsoft.com/en-us/visualstudio/ide/copilot-agent-skills)
- [Visual Studio Code](https://code.visualstudio.com/docs/agents/reference/agent-plugin-reference)
