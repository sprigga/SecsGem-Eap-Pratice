# secs

`secs` 目前是一個以 **SECS-II 訊息文件整理** 為主的 Python 專案。  
就目前 codebase 來看，核心價值在 `docs/secs/` 內按語言與 stream 分類的訊息說明文件；執行程式部分仍只有最小化的 `main.py` 樣板入口。

## 專案現況

- 主要產出是 SECS-II message documentation，不是完整的 SECS/HSMS runtime library。
- Python 執行環境以 `uv` 管理，要求 `Python >= 3.10`。
- `main.py` 目前只會輸出 `Hello from secs!`，尚未提供實際的解析、查詢或產碼功能。
- 根據目前內容，這個 repo 更接近「SECS-II 規格知識庫 / 文件倉庫」，而不是可直接整合到設備通訊流程的 SDK。

## Repository Structure

```text
.
├── main.py                    # 專案入口，目前為最小化範例
├── pyproject.toml             # Python 專案設定，使用 uv 管理
├── uv.lock                    # uv lockfile
├── CLAUDE.md                  # 針對代理工具的開發說明
└── docs/
    └── secs/
        ├── python/            # Python 版本的 SECS-II 訊息文件
        │   ├── stream1/
        │   ├── stream2/
        │   ├── stream3/
        │   ├── stream5/
        │   ├── stream6/
        │   ├── stream7/
        │   ├── stream9/
        │   └── stream10/
        └── cs/                # C# 版本的 SECS-II 訊息文件
            ├── stream1/
            └── stream2/
```

## 文件覆蓋範圍

目前 `docs/secs/` 共收錄 **329** 個檔案。

### Python 文件

`docs/secs/python/` 目前包含 **239** 個檔案，涵蓋以下 streams：

| Stream | 主題 | 檔案數 |
| --- | --- | ---: |
| `stream1` | Equipment Status | 25 |
| `stream2` | Equipment Control | 64 |
| `stream3` | Material Handling | 37 |
| `stream5` | Alarm Handling | 19 |
| `stream6` | Data Collection | 31 |
| `stream7` | Process Program | 45 |
| `stream9` | Error Messages | 8 |
| `stream10` | Terminal Services | 10 |

### C# 文件

`docs/secs/cs/` 目前包含 **90** 個檔案，涵蓋以下 streams：

| Stream | 主題 | 檔案數 |
| --- | --- | ---: |
| `stream1` | Equipment Status | 25 |
| `stream2` | Device Control | 65 |

## 文件內容格式

從目前檔案內容來看，單篇 message 文件大致遵循固定模式：

1. 標題  
   例如 `S2F41R - Host Command Send`
2. 方向說明  
   例如 `Host Only`、`Equipment Only`、`Host and Equipment`
3. 訊息格式  
   使用 SECS list notation 描述 payload 結構
4. 語言範例  
   視檔案而定，可能附上 Python 或 C# 的接收／回覆程式片段

以 `docs/secs/python/stream2/s2f41r.md` 為例，除了 message format 外，也提供了 Python 接收函式範例；  
`docs/secs/cs/stream2/S2F41R.md` 則提供對應的 C# receive handler 範例。

## 可從這個 repo 取得什麼

- 依 stream/function 瀏覽 SECS-II 訊息定義
- 快速查 message 名稱、方向與 payload 格式
- 參考部分 Python / C# message handling 範例
- 透過各 stream 的 `README.md` 先看總表，再進入單一 message 文件

## 目前沒有的內容

根據現在的 codebase，以下能力尚未實作：

- 可用的 SECS/HSMS 通訊 client 或 server
- 訊息編碼／解碼函式庫
- 自動搜尋或索引工具
- 測試案例
- CLI 查詢功能
- 從文件自動產生程式碼的腳本

## 如何執行

如果只是確認 Python 專案可以啟動：

```bash
uv run python main.py
```

目前預期輸出為：

```text
Hello from secs!
```

## 如何使用這份文件

建議閱讀方式：

1. 先從各 stream 的 `README.md` 看總覽與 function 清單。
2. 再進入單一 `SxFy` 文件查看格式與方向。
3. 若需要語言範例，優先查對應的 `python/` 或 `cs/` 版本。

常用入口：

- `docs/secs/python/stream1/README.md`
- `docs/secs/python/stream2/README.md`
- `docs/secs/python/stream3/README.md`
- `docs/secs/python/stream5/README.md`
- `docs/secs/python/stream6/README.md`
- `docs/secs/python/stream7/README.md`
- `docs/secs/python/stream9/README.md`
- `docs/secs/python/stream10/README.md`
- `docs/secs/cs/stream1/README.md`
- `docs/secs/cs/stream2/README.md`

## 技術設定

`pyproject.toml` 目前設定如下：

- 專案名稱：`secs`
- 版本：`0.1.0`
- Python 需求：`>=3.10`
- 相依套件：目前為空

這表示 repo 現階段還在非常早期，主要重點仍是文件整理，而不是應用程式實作。

## 後續可演進方向

如果要把這個 repo 從文件集進一步做成工具，可以優先考慮：

- 建立 message index / search CLI
- 將 Markdown 中的格式定義轉成結構化 JSON
- 自動驗證各 stream README 與單篇文件是否一致
- 產生 Python / C# typed models 或 handler skeleton
- 補上測試與文件生成流程
