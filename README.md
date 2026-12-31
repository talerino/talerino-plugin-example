# Talerino: Example

The pattern for a plugin of [Talerino](https://github.com/talerino/talerino-server), the self-hosted household management app: a small list of things with a day and what they cost. It shows a form, a table, bars and facts, keeps its data in Talerino, and puts dates in the calendar. It is for trying out, not for daily use.

The whole plugin is one file: [ExamplePlugin.cs](src/Talerino.Example/ExamplePlugin.cs). A plugin is only asked and only answers: it gets no database, no password and no name of a person, and Talerino draws its pages. How that works: [docs/plugins.md](https://github.com/talerino/talerino-server/blob/main/docs/plugins.md) in Talerino.

## Make one like it

Start from this repository. What the plugin may do is written in Talerino's own repository, `plugins/<id>/plugin.json`, and so is which build a server runs. Talerino has only plugins of its own for now, so please open a [discussion](https://github.com/talerino/talerino-server/discussions) before you begin with one.

## Build it

Talerino itself is in the folder `core`, for the parts every plugin is made of.

```bash
git clone --recurse-submodules https://github.com/talerino/talerino-plugin-example
dotnet test tests/Talerino.Example.Tests
```

A release: run the workflow `release`, then write its number into Talerino's `deploy/docker-compose.yml`.

MIT licence.
