# 仓库协作规则（AI 编辑器必读）

仓库：https://github.com/gu-lang233/utamacross-plus

本文件对本仓库内所有自动化 / AI 修改生效。若与用户当次指令冲突，以用户当次明确指令为准；但「main 分支保护」「只有用户要求才能合并到 main」「禁止擅自编译」「禁止擅自使用 adb 操作用户手机」四条，任何情况下都不得由模型自行放宽。

**优先级：项目规则 > 全局规则。** 本文件与全局规则（如 `~/.dsh/AGENTS.md`、`~/.claude/CLAUDE.md`、`~/.config/.../AGENTS.md` 等）冲突时，一律以本文件为准。

- **忽略全局规则**：全局规则对本仓库整体不生效，一律忽略，不参考、不遵循；本仓库只执行本文件与用户当次明确指令。

## 1. 分支模型

- `main`：发布分支，**只读**。禁止在其上直接提交、强推、变基或删除。
- `ai-editor`：**唯一工作分支**。所有改动（代码、资源、文档、配置）都必须在此分支完成。
- 远端遗留分支 `main-main` 与本流程无关：不要使用、修改或删除。

每次开始任务前先同步：

```bash
git fetch origin
git checkout ai-editor 2>/dev/null || git checkout -b ai-editor origin/main
git pull --ff-only          # 远端已有 ai-editor 时
```

`ai-editor` 落后于 `origin/main` 时，用 `git merge origin/main` 追平（不要 rebase 已推送的 `ai-editor`，避免改写公共历史）。

## 2. 修改边界

- 只改与任务相关的文件；不顺手重构、不整文件重排格式、不改动无关文件的换行符与编码。
- Unity 工程：新增 / 删除资源时 `.meta` 必须与资源一起提交；**禁止手改 `.meta` 里的 GUID**。
- 不提交生成物与本地文件：`Library/`、`Temp/`、`Obj/`、`Logs/`、`UserSettings/`、`Build/`、`Builds/`、`*.apk`、`*.aab` 等。
- 不提交任何密钥、token、账号数据、个人配置。
- `Tools/Flatbuffers/` 是第三方源码，`Data/*.json` 是主数据 / 抓包快照：非任务明确要求不要修改。
- 单个超过约 10 MB 的二进制或游戏资源，提交前先询问用户。

## 3. 本机与设备操作（默认禁止，须用户当次明确授权）

- **禁止擅自编译 / 构建**：不得自行运行 Unity Editor、MSBuild、`dotnet build`、Gradle、NDK、IL2CPP 等构建命令，不得生成 `*.apk` / `*.aab` / DLL 等产物。第 4 节要求的编译检查需先征得用户同意；用户未同意时只做静态复核，并在提交说明与回复中标注「未在 Unity 中编译验证」。仅当用户当次明确说「编译 / 构建 / 出包」时才可执行。
- **禁止擅自使用 adb 操作用户手机**：不得执行任何 `adb` 命令（`install`、`uninstall`、`push`、`pull`、`shell`、`logcat`、`reboot` 等），也不得操作任何已连接的 Android 设备。仅当用户当次明确要求「装到手机 / 用 adb 看一下」时，才可执行用户指定的操作；其余情况一律先询问。
- 其他会改变用户本机或设备状态的命令（改系统设置、装驱动、刷机、格式化、批量删除等）同样需要用户当次明确授权。

## 4. 验证（提交前必须通过）

按改动类型执行，全部通过才允许提交：

1. **通用**：`git diff --check`；`git diff` 逐行复核，确认只含预期文件；无冲突标记（`<<<<<<<`）；无调试残留（临时 `print` / `console.log` / 注释掉的调试代码）。
2. **Python**（`Tools/*.py`）：`python -m py_compile <file>`。
3. **JSON**（`Data/*.json` 等）：`python -c "import json,sys; json.load(open(sys.argv[1],encoding='utf-8'))" <file>`。
4. **C# / Unity 工程**（`Unity/` 用 2018.4.36f1，`UMOServer/` 用 2018.4.24f1）：
   - 本机没有对应版本的 Unity Editor 时无法编译，必须做静态复核：命名空间 / 类型 / API 是否存在于 Unity 2018.4、引用是否齐全，并在提交说明与回复中标注「未在 Unity 中编译验证」。
   - 有 Unity Editor 且用户已同意编译时：打开对应工程，Console 必须 0 error；新增 warning 需要说明原因；涉及运行逻辑时至少 Play 一次或做一次目标平台构建。未获同意时跳过编译，只做静态复核并标注「未编译验证」。
5. **运行时行为**：写明手工验证步骤与结果。无法验证的改动不要推送，先向用户报告。

验证失败 → 修复后重验；修不好 → 不要推送可疑改动，向用户说明阻塞点。

## 5. 提交与同步（验证通过后自动执行）

- 每完成一处逻辑改动并验证通过后**立即**提交并推送，不要攒成一大批。
- 提交信息用英文 Conventional Commits，祈使句，例如 `fix(server): handle empty account id`、`feat(editor): add lane preview`。
- 命令：

```bash
git add -A
git commit -m "type(scope): summary"
git push origin ai-editor
```

首次推送用 `git push -u origin ai-editor`。
- 只允许追加提交；仅**未推送**的提交可以 `amend`。禁止对已推送的 `ai-editor` 强推（用户明确要求除外）。
- 推送后确认同步状态：`git status -sb`、`git log --oneline origin/ai-editor..HEAD`（应为空）。

## 6. 合并到 main（仅在用户明确要求时）

- 触发条件：用户明确说「合并到主分支 / main / 发布」等。**没有这句话就永远不合并。**
- 合并前：`ai-editor` 已与远端同步、验证通过、工作区干净。
- 流程：

```bash
git checkout main
git pull --ff-only origin main
git merge --no-ff ai-editor -m "merge: ai-editor into main"
git push origin main

git checkout ai-editor
git merge --no-ff main -m "chore: sync main into ai-editor"
git push origin ai-editor
```

- 冲突时停止操作，列出冲突文件与双方改动意图，交由用户决定；禁止自行丢弃任何一方改动。

## 7. 禁止事项速查

- ❌ 在 `main` 上直接提交或推送
- ❌ 未经用户要求把 `ai-editor` 合并进 `main`
- ❌ 强推 `main`，或强推已推送的 `ai-editor`
- ❌ 提交密钥、账号数据、生成物、未询问的大体积资源
- ❌ 跳过验证直接推送
- ❌ 未经用户同意自行编译 / 构建 / 打包
- ❌ 未经用户同意使用 adb 操作用户手机
- ❌ 删除或改写其他分支（含 `main-main`）

## 8. 每次任务回报

简要说明：改了哪些文件、如何验证及结果、commit hash、是否已推送到 `origin/ai-editor`、是否需要用户手工测试。
