# secs

`secs` 是一個 SECS/GEM (SEMI Equipment Communications Standard / Generic Equipment Model) 實作專案，使用 Python 開發，透過 `dmhclient` 函式庫處理 SECS-II 訊息通訊。

目前專案包含兩大部分：
- **SECS-II 訊息文件**：`docs/secs/` 內按語言與 stream 分類的訊息定義與範例
- **通訊框架**：基於 `dmhclient` 的 SECS/HSMS 訊息處理（開發中）

## Commands

```bash
# Run the project
uv run python main.py

# Add a dependency
uv add <package>

# Run a script/tool
uv run <command>
```

## SECS/GEM Architecture

SECS-II messages follow an `SxFy` naming convention: Stream `x` groups related functions, Function `y` is the specific message. Odd functions are requests (often suffixed `R`), even functions are replies.

### Key Streams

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

### `dmhclient` Library Conventions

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

## Repository Structure

```text
.
├── main.py                    # Entry point
├── pyproject.toml             # Project metadata and dependencies (managed by uv)
├── uv.lock                    # uv lockfile
├── CLAUDE.md                  # AI agent development instructions
└── docs/
    └── secs/
        ├── python/            # Python SECS-II message docs
        │   ├── stream1/
        │   ├── stream2/
        │   ├── stream3/
        │   ├── stream5/
        │   ├── stream6/
        │   ├── stream7/
        │   ├── stream9/
        │   └── stream10/
        └── cs/                # C# SECS-II message docs
            ├── stream1/
            ├── stream2/
            ├── stream5/
            ├── stream6/
            ├── stream7/
            ├── stream9/
            └── stream10/
```

## Documentation Coverage

`docs/secs/` 共收錄 **427** 個訊息文件。

### Python Docs — 231 files

| Stream | Topic | Files |
|--------|-------|------:|
| stream1 | Equipment Status | 24 |
| stream2 | Equipment Control | 63 |
| stream3 | Material Handling | 36 |
| stream5 | Alarm Handling | 18 |
| stream6 | Data Collection | 30 |
| stream7 | Process Program | 44 |
| stream9 | Error Messages | 7 |
| stream10 | Terminal Services | 9 |

### C# Docs — 196 files

| Stream | Topic | Files |
|--------|-------|------:|
| stream1 | Equipment Status | 24 |
| stream2 | Device Control | 64 |
| stream5 | Alarm Handling | 18 |
| stream6 | Data Collection | 30 |
| stream7 | Process Program | 44 |
| stream9 | Error Messages | 7 |
| stream10 | Terminal Services | 9 |

## Document Format

Each message document follows a consistent structure:

1. **Title** — e.g. `S2F41R - Host Command Send`
2. **Direction** — `Host Only`, `Equipment Only`, or `Host and Equipment`
3. **Message Format** — SECS list notation describing the payload structure
4. **Code Example** — Python or C# receive/reply handler snippet

Example files:
- `docs/secs/python/stream2/s2f41r.md` — Python handler example
- `docs/secs/cs/stream2/S2F41R.md` — C# handler example

## How to Use

1. Start from each stream's `README.md` for an overview and function list.
2. Drill into individual `SxFy` files for format and direction details.
3. Check the corresponding `python/` or `cs/` version for language-specific examples.

Quick access points:
- `docs/secs/python/stream{1,2,3,5,6,7,9,10}/README.md`
- `docs/secs/cs/stream{1,2,5,6,7,9,10}/README.md`

## Tech Setup

- **Project name:** `secs`
- **Version:** `0.1.0`
- **Python:** `>=3.10`
- **Package manager:** `uv`
- **SECS/HSMS library:** `dmhclient`
- **Dependencies:** see `pyproject.toml`
