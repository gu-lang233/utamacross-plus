# UtaMacross Offline Plus (UMO+)

基于 [UtaMacross Offline (UMO)](https://github.com/Xele02/UMO) 1.1.17 的增强分支。
本 README 只记录**相对原版新增和修改的内容**。入口：标题画面右上角手柄图标 → UMO 设置弹窗；选项在 **UMO > Options**。

当前版本：1.1.17

---

## 一、选项新增

以下选项位于 UMO 设置弹窗顶部、分割线以上。

| 选项 | 默认 | 可选值 | 说明 |
| --- | --- | --- | --- |
| 画质：高质量渲染 | 开 | 开关 | 提升 Unity 内置渲染质量：LOD Bias 3.0、强制各向异性过滤、4× MSAA。原版会按设备档位把这些压得很低 |
| 画质：强制高质量 Diva 物理 | 开 | 开关 | 忽略画质档位对骨骼的降级，Live 中强制使用 High 精度骨骼物理 |
| 画质：舞台灯光增强 | 关 | 开关 | diva / 舞台灯光颜色统一 ×1.06，画面更亮 |
| 画质：Live 近裁剪 0.3 | 开 | 开关 | 把世界相机 nearClipPlane 从 0.1 提到 0.3，深度精度约提升 3 倍，缓解远景闪烁 |
| 帧率上限 | 60 | 30 / 60 / 120 / 144 / 240 / 300 | 全局帧率上限，菜单、AR、Adv 场景同样跟随；修改后立即生效 |
| 文件加载：并发请求数 | 6 | 1 / 2 / 4 / 6 / 8 / 12 / 16 | 同时在飞的资源读取请求数量 |
| 文件加载：内存预算 | 256 MB | 64 / 128 / 256 / 512 / 1024 | 在飞请求占用的压缩数据上限；实际内存峰值约为该值的 2–3 倍（缓冲 + 解包副本 + 取出的资源） |
| 加载加速 | 开 | 开关 | 加载期间临时解除帧率限制（上限 300 fps），并跨场景保留菜单图标缓存 |

原版「跨场景保留菜单图标」已并入「加载加速」，不再单独提供开关。

---

## 二、修改内容

### 骨骼物理

- 原实现按帧率换算物理步长（`fpsRate = gameDeltaTime / (1/60)`），且用 `Mathf.Max(fpsRate, 1)` 把超过 60 fps 的情况钳回 1 倍，导致高帧率下动作变慢。
- 改为**固定 60 Hz 子步进**：累积时间按 1/60 s 切分，单帧最多 4 个子步（`BoneSpringController.cs`）。
- 同类时间换算一并修正：`StageExtensionWindCtrl.cs` 的舞台风改用 `Time.deltaTime / (1/60f)`。

### 加载性能

| 改动 | 文件 | 说明 |
| --- | --- | --- |
| 并发请求 + 内存预算 | `CriFileRequestManager` / 加载队列 | 同时进行多个请求，受「并发请求数」和「内存预算」约束 |
| 后台线程读包 | `BDFPCPHIJCN.cs` | 用 `ThreadPool` 读文件，避免主线程阻塞；失败时回退到同步读取 |
| 文件清单缓存 | `FileSystemProxy.cs` | 解析结果写入 `persistentDataPath/filelist.cache`（魔数 `0x554D4F46`，版本 1）；源文件时间戳不变时直接复用，写入用 `.tmp` + 原子移动 |
| 只扫包头找引擎标签 | `BDFPCPHIJCN.cs` | 先在前 4 KB 内查找加密引擎标签，找不到才扫描全包（原来总是全包扫描） |
| 加载时临时提帧率 | `RuntimeSettings.LoadBoost` | Unity 异步操作按帧推进，帧率上限会成为加载时长的下限；加载期间提高到 300 fps |
| 菜单图标缓存跨场景保留 | `GameManager.cs` / `IconTextureCache.cs` | 离开菜单时跳过菜单常驻图标、diva 图标、曲绘缓存的销毁，改调 `DropPendingLoads()` 清掉在飞加载，避免下次进菜单卡在 `while(IsLoading())` |

### 帧率

- 新增全局帧率上限，选项值优先于场景请求值（原版只有 30 / 60 两档且按场景固定）。
- `SystemManager.Awake` 与 `GameManager.SetFPS` 都走 `ApplyFpsLimit()`，所有场景一致。

### 界面

- **UI 与渲染分辨率解耦**：布局基准从渲染分辨率中独立出来，`SystemManager.UIReferenceSize = (1184, 792)`、长屏用 `LongUIReferenceSize = (1184, 666)`；窗口分辨率改为跟随设备原生分辨率，不再固定 1184×792。竖屏 / 长屏不再挤压、拉伸。
- **调试菜单中文化**：弹窗内文案随界面语言自动切换中 / 英（54 处），新增 `UMOLanguageUtil` 做语言兜底——原版在缺少对应翻译 DLC 时会清空语言设置。
- **选项分组**：本项目新增的选项统一移到列表顶部，与原版调试选项之间用 8 px 黑色分割线隔开。

### Android

- Target API 提升到 28，Min SDK 22。
- 使用 IL2CPP，打包 ARMv7 + ARM64。
- `AndroidManifest.xml` 增加 `INTERNET` 与 `ACCESS_NETWORK_STATE` 权限（连接 PC 数据服务器必需）。

---

## 三、移除

- **加载分析日志**（`LoadProfiling` 及其所有计时埋点）：不再提供，选项里已无此开关。
- **独立的「跨场景保留菜单图标」开关**：并入「加载加速」。

---

## 四、改动文件

| 文件 | 改动 |
| --- | --- |
| `Unity/Assets/Scripts/RuntimeSettings.cs` | 新增帧率上限、加载并发 / 内存预算、加载加速、四个画质开关及其读写与默认值 |
| `Unity/Assets/Scripts/UMOPopupConfig.cs` | 新增选项 UI、中英双语文案、分割线、选项分组 |
| `Unity/Assets/Scripts/UMOLanguageUtil.cs` | 新增：语言检测兜底 |
| `Unity/Assets/Scripts/UMOPostEffects.cs` | 新增：Live 场景相机近裁剪调整 |
| `Unity/Assets/Scripts/FileSystemProxy.cs` | 文件清单缓存 |
| `Unity/Assets/UMAssets/Scripts/BDFPCPHIJCN.cs` | 后台读包、包头引擎标签扫描 |
| `Unity/Assets/UMAssets/Scripts/XeSys/BoneSpringController.cs` | 骨骼物理固定步进 |
| `Unity/Assets/UMAssets/Scripts/XeSys/StageExtensionWindCtrl.cs` | 舞台风时间换算 |
| `Unity/Assets/UMAssets/Scripts/XeApp/Game/GameManager.cs` | 帧率、菜单缓存、UI 分辨率 |
| `Unity/Assets/UMAssets/Scripts/XeApp/Game/Menu/IconTextureCache.cs` | `DropPendingLoads()` |
| `Unity/Assets/UMAssets/Scripts/XeApp/Core/AppQualitySetting.cs` | 画质增强应用 |
| `Unity/Assets/UMAssets/Scripts/XeApp/Game/Common/StageLightingObject.cs` | 舞台灯光增强 |
| `Unity/Assets/UMAssets/Scripts/XeSys/SystemManager.cs` | UI 参考尺寸常量 |
| `Unity/ProjectSettings/ProjectSettings.asset` | Android API 28 / Min SDK 22 |
| `Unity/Assets/Plugins/Android/AndroidManifest.xml` | 网络权限 |

---

## 许可证

代码部分沿用原项目 MIT 协议（Copyright (c) 2022 Xele02）；美术、音频、文本版权归 Bandai Namco / DeNA 所有。
