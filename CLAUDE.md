# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

`secs` is a Python 3.10+ project managed with `uv`.

## Commands

```bash
# Run the project
uv run python main.py

# Add a dependency
uv add <package>

# Run a script/tool
uv run <command>
```

## Structure

- `main.py` — entry point, contains `main()`
- `pyproject.toml` — project metadata and dependencies (managed by `uv`)
- `uv.lock` — lockfile, commit this
