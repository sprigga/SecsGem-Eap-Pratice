# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

`secs` is a Python 3.10+ project managed with `uv`. It is an EAP (Equipment Automation Protocol) practice project implementing SECS/GEM (SEMI Equipment Communications Standard / Generic Equipment Model) message handling using the `dmhclient` library.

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
- `docs/secs/python/` — reference documentation for SECS-II message streams (stream1–stream10), organized as `streamN/sNfMr.md` per message

## SECS/GEM Architecture

SECS-II messages follow an `SxFy` naming convention: Stream `x` groups related functions, Function `y` is the specific message. Odd functions are requests (often suffixed `R`), even functions are replies.

### Key streams documented

| Stream | Purpose |
|--------|---------|
| S1 | Equipment status and control (online/offline, status variables) |
| S2 | Equipment control and data collection (constants, reports, events, remote commands) |
| S3 | Material status |
| S5 | Alarms |
| S6 | Data collection / event reporting |
| S7 | Process programs |
| S9 | Error messages |
| S10 | Terminal services |

### `dmhclient` library conventions

Message handlers are registered with `sp.messageTypeAdd(stream, function, handler_fn)` where `sp` is a `SecsEquip` or `SecsHost` connection object.

Handler signature:
```python
def secs_receive_SxFy(sp, stream:int, function:int, send_reply:bool, transactionID:int, TSN_data:str, header:str):
```

TSN data parsing uses:
- `lsplit(TSN_data)` — splits a list structure into elements
- `lindex(data, n)` — accesses nth element
- `ljoin(parts)` — builds a list structure from parts
- `sp.sendReply(stream, function, transactionID, data)` — sends a reply
- `sp.sendS9(7, header)` — sends S9F7 (illegal data) on parse error

Each message doc in `docs/secs/python/` provides the message format and a Python receive handler template.
