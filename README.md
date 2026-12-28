# 工业机器视觉分析图表软件 Demo（VisionDemo1）

基于 **C# / .NET Framework 4.7.2 + WinForms + OpenCvSharp4** 的工业机器视觉分析演示程序。
采用 **三层架构 + MVVM**，主界面是**三栏视觉工作台**（左：视觉工具箱 + 工具属性　中：流程画布　右：图像显示双页签），
顶部按钮以弹窗形式打开工程管理、图像处理、图表、记录、日志、算法参数等功能页面；
支持计数/斑点/缺陷/卡尺/尺寸/圆查找/定位/识别/模板匹配九类检测节点，以及图像转换、直方图、结果判定共 13 类节点在画布上拖拽、**从上到下连线**（端口拖线 / 连线工具 / 右键“连接到”）、
**鼠标中键框选多个节点后右键整理成一列/一行或对齐、批量删除**、按节点调参并执行，
成功节点显示绿色、失败节点显示红色，流程与参数随工程一起保存 / 导入打开；右侧可同时对照“分析结果图”和流程“原图”。

---

## 1. 运行方式

| 目的 | 命令 / 操作 |
| --- | --- |
| 打开软件 | 双击 `bin\Debug\VisionDemo1.exe`，或用 VS 打开 `VisionDemo1.slnx` 后 F5 |
| 无界面自检 | `VisionDemo1.exe --selftest`（69 项检查，结果写入 `bin\Debug\Data\selftest_report.txt`，退出码 0/1） |
| 界面冒烟测试 | `VisionDemo1.exe --uitest`（主窗体 + 三栏工作台跑真实流程 + 7 个功能页面弹窗 + 退出确认弹窗 + 10 张离屏截图，结果写入 `Data\uitest_report.txt`，退出码 0/2） |
| 查看使用帮助 | 程序内 **帮助 → 使用帮助文档（F1）**，打开 `docs\使用帮助文档.md`（面向使用者的功能手册；本文 README 面向开发） |

编译（命令行，x64）：

```powershell
& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" `
  "C:\Users\zjl15\Desktop\C#\VisionDemo1\VisionDemo1.csproj" /t:Rebuild /p:Configuration=Debug
```

> 必须 **x64**：OpenCvSharp 原生库 `OpenCvSharpExtern.dll` 为 win-x64，已由 csproj 自动复制到输出目录。

---

## 2. 三层架构 + MVVM 分层

```
Views / ViewModels        ← 表现层（WinForms 控件 + 数据绑定，不出现 OpenCV）
        │  依赖接口
        ▼
BLL（业务逻辑层）          ← 分析流程编排、工程/记录业务规则，不引用 WinForms
        │  依赖仓储接口
        ▼
DAL（数据访问层）          ← JSON 文件读写（工程 .vprj / 记录 .record.json / 设置），原子写入
        │
        ▼
Models（实体层）           ← 纯 POCO，无任何依赖
Common（基础设施）         ← 会话、日志、导航、服务定位、路径、自检、演示数据
```

依赖方向严格单向：`Views → ViewModels → BLL 接口 → DAL 接口 → Models`。
`ViewModels` 只依赖 BLL 接口与 `Common.AppServices`（组合根，静态注入），因此 View 可替换、
BLL 可脱离界面单元测试。

### 目录结构

```
VisionDemo1/
├─ Program.cs                    入口：装配服务 → selftest/uitest 分支 → MainForm + 全局异常
├─ App.config                    运行时版本与程序集绑定重定向（System.Memory 等）
├─ VisionDemo1.csproj            引用 OpenCvSharp4/Newtonsoft.Json，复制原生库，强制 x64
├─ docs/使用帮助文档.md           面向使用者的功能手册（帮助菜单 / F1 打开，随输出复制到 exe 同级 docs）
├─ README.md                     面向开发的架构、页面、数据结构与验证说明（本文件）
├─ Common/
│  ├─ ObservableObject.cs        INotifyPropertyChanged 基类
│  ├─ RelayCommand.cs            ICommand 实现
│  ├─ AppPaths.cs                Data 目录约定（Logs/Records/Projects）
│  ├─ AppServices.cs             组合根：仓储→服务→会话→日志 装配
│  ├─ VisionSession.cs           当前工程 / 当前图像 / 最近结果（页面间解耦）
│  ├─ NavigationService.cs       多级页面导航（PageKeys + PageNode 树）
│  ├─ PageRegistry.cs            页面注册表（导航树数据源）
│  ├─ LogService.cs              ILogService + 按天文件日志
│  ├─ IDialogService.cs          对话框抽象（文件选择/提示，便于替换与测试）
│  ├─ DemoData.cs                首次运行生成演示工程与演示图像（旧演示流程自动补结果判定节点）
│  └─ SelfTest.cs                --selftest 的 69 项验证（含 Job 判定/端子/工具组、节点运行状态 / 参数持久化 / 图像源选图 / 应用向导）
├─ Models/                       VisionProject / AlgorithmParameter / RoiRegion /
│                                AnalysisResult(+VisionMetrics) / AnalysisRecord / AppSetting / LogEntry /
│                                FlowModels（FlowNodeType/FlowCatalog/FlowNode/FlowLink/VisionFlow/执行结果）/
│                                JobModels（JobSetting/JobRule/端子/工具组/指标/统计/报告）
├─ DAL/                          IRepository.cs、JsonProjectRepository、JsonRecordRepository、JsonSettingRepository
├─ BLL/                          IProjectService/ProjectService、IRecordService/RecordService、
│                                IVisionAnalysisService/VisionAnalysisService（OpenCV 全部在此层）、
│                                VisionFlowService（13 类流程节点的 OpenCV 实现 + 流程执行引擎）、
│                                JobService（Job 统计、报告、历史与 job.log 留痕）
├─ ViewModels/                   MainViewModel、ProjectListViewModel、ProjectPropertyViewModel、
│                                ImageAnalysisViewModel、ChartViewModel、RecordViewModel、
│                                SettingViewModel、LogViewModel、FlowDesignViewModel（流程画布/执行/Job/保存）、
│                                ApplicationWizardViewModel（应用向导六步）
└─ Views/
   ├─ MainForm.cs / Designer    顶部“工程 / 功能页面”按钮条 + 常驻三栏工作台 + 状态栏 + 时钟
   ├─ PageDialogForm.cs         功能页面弹窗（按钮点击 → 弹窗打开二级页面，Esc/关闭返回工作台）
   ├─ ExitConfirmForm.cs        退出确认弹窗（保存 → 保存后关闭；取消 → 不保存直接关闭）
   ├─ PageFactory.cs            页面 Key → UserControl 工厂
   ├─ Services/DialogService.cs IDialogService 的 WinForms 实现
   ├─ Controls/FlowCanvas.cs     自绘流程画布（网格、节点卡片、贝塞尔连线、成功绿/失败红、缩放、拖拽）
   ├─ Controls/ImageViewer.cs    图像查看器（适应窗口 / 1:1 / 缩放 / 拖动 / 像素信息 / 像素级编辑）
   └─ Pages/
      ├─ VisionWorkbenchUC       ★ 视觉工作台（左：分组工具箱 + 工具属性/工具组/端子；中：流程画布；右：图像显示；下：Job 状态栏）
      ├─ ApplicationWizardUC     应用向导（图像源 → 工具/ROI → 参数 → 判定规则 → 输出记录 → 生成工程）—— 弹窗页面
      ├─ ProjectListUC           工程列表（新建/打开/导入/另存/删除）—— 弹窗页面
      ├─ ProjectPropertyUC       工程属性 + ROI 表格维护 —— 弹窗页面
      ├─ ImageAnalysisUC         参数面板 + 原图/结果图 + 测量指标 —— 弹窗页面
      ├─ ChartsUC                灰度直方图 / 投影曲线 / 评分趋势 —— 弹窗页面
      ├─ RecordListUC            检测记录查询、统计、CSV 导出 —— 弹窗页面
      ├─ LogUC                   运行日志查看 —— 弹窗页面
      ├─ AlgorithmSettingUC      默认算法参数与系统设置 —— 弹窗页面
      └─ FlowDesignUC            旧版流程设计页（保留代码，不再出现在界面导航中）
```

---

## 3. 页面结构：主界面常驻工作台 + 功能页面弹窗

主窗体顶部是**功能按钮条**（`文件` / `功能页面` 菜单 + 大按钮工具条）：新建工程、打开工程、保存工程、
工程列表、工程属性、图像处理与测量、分析图表、检测记录、运行日志、算法参数、应用向导、关于。
**点击顶部按钮 → 以弹窗形式打开对应功能页面**（`Views/PageDialogForm.cs`，Esc 或“关闭”返回工作台，
已打开的页面再次点击会前置激活）；主内容区始终是 **视觉工作台**（`vision.workbench`）。

| 一级 | 二级页面 | 打开方式 | 说明 |
| --- | --- | --- | --- |
| 工程管理 | 工程列表 `project.list` | 顶部按钮弹窗 | 全部工程、双击打开、新建/导入/另存/删除 |
| 工程管理 | 工程属性 `project.property` | 顶部按钮弹窗 | 名称、编码、默认图像、像素当量、备注、ROI 增删 |
| 视觉工作台 | 视觉工作台 `vision.workbench` | 常驻主界面 | 三栏：分组工具箱/属性 + 流程画布 + 图像显示，底部 Job 状态栏（见第 5 节） |
| 视觉工作台 | **应用向导 `app.wizard`** | 顶部“应用向导”按钮 / 帮助菜单弹窗 | 六步生成“图像源 → 检测工具 → 结果判定”的 Job 工程（见 5.7） |
| 视觉工作台 | 图像处理与测量 `vision.analysis` | 顶部按钮弹窗 | 阈值/滤波/Canny/最小面积/像素当量 → 分析 → 结果图 + 12 项指标 |
| 视觉工作台 | 分析图表 `vision.charts` | 顶部按钮弹窗 | 直方图、逐列灰度投影、评分趋势 |
| 数据管理 | 检测记录 `data.records` | 顶部按钮弹窗 | 时间范围查询、OK 过滤、合格率/均分统计、CSV 导出 |
| 数据管理 | 运行日志 `data.logs` | 顶部按钮弹窗 | 按天日志查看与刷新 |
| 系统设置 | 算法参数 `setting.algorithm` | 顶部按钮弹窗 | 默认算法参数、自动保存记录等系统设置 |

页面之间不互相引用，统一通过 `VisionSession`（`ProjectChanged` / `AnalysisCompleted` 事件）联动；
`NavigationService.Navigate(key)` 会被主窗体解释为“打开对应弹窗页面”，因此 ViewModel 无需感知界面形态。

### 3.1 退出程序：保存确认页

关闭主窗口时，若当前工程**有未保存的修改**，会先弹出 `Views/ExitConfirmForm.cs`（自绘，按钮文案可控）：

| 按钮 | 行为 |
| --- | --- |
| 保存 | 先执行“保存工程”（无路径时弹另存为），成功后才真正关闭；保存被取消或失败则**中止退出**并提示，避免丢数据 |
| 取消 | 不保存，直接关闭程序 |
| 右上角 × / Esc | 留在程序，不退出 |

已确认退出后置 `_closingConfirmed` 标志并异步 `Close()`，因此不会二次弹窗；无修改时直接关闭。

---

## 4. 数据持久化（全部落在 exe 同级 `Data\` 目录）

| 数据 | 路径 | 格式 |
| --- | --- | --- |
| 工程 | `Data\Projects\*.vprj` | JSON（Id/名称/编码/ImagePath/备注/时间/参数/ROI 列表/流程图 Nodes+Links+Groups/**Job**） |
| 检测记录 | `Data\Records\{工程Id}.record.json` | JSON 数组，按工程隔离 |
| 系统设置 | `Data\app.setting.json` | JSON |
| 运行日志 | `Data\Logs\yyyyMMdd.log` | 文本，按天滚动 |
| Job 留痕 | `Data\Jobs\{Job名}.job.log` | 每行一次判定（时间/判定/耗时/关键值），仅 `Job.AutoAppendRecord=true` 时写 |

写文件一律 `.tmp` + `File.Replace` 原子替换，避免断电/崩溃产生半个文件。
工程可直接复制、导入（`.vprj` 即为工程文件格式），实现“工程管理 + 保存/导入”。

首次启动若 `Data\Projects` 为空，会自动生成演示工程「演示工程-圆孔检测」（含演示图像
`Data\demo_sample.png`，800×600 灰度合成图），作为“打开/导入工程”的样例。

**启动即用**：软件打开时若没有已加载的工程，`MainViewModel.EnsureStartupBlankProject()` 会自动创建一份
**空白工程**（名称 `空白工程_yyyyMMdd_HHmm`，空流程、无预置 ROI，只在内存中，标记为未保存），
因此工作台一进来就能拖工具、连线、执行，不必再点“新建工程”；点“保存工程”时才选择落盘位置生成 `.vprj`。
“新建工程”按钮同样创建空白工程（不再预置 ROI 与演示流程），“示例流程”按钮才生成 7 节点演示链（含结果判定）。

---

## 5. 视觉工作台（三栏：工具箱 + 画布 + 图像显示）

主界面内容区 = **视觉工作台**（`Views/Pages/VisionWorkbenchUC.cs`，页面 Key `vision.workbench`），
工作台内部另有自己的顶部操作条：`运行整个工程` / `运行单个流程` / `运行选中工具` / `连线工具` / `纵向排列` / `保存工程` / `示例流程` / `清空`，
右侧显示“节点 N · 连线 M”。

| 区域 | 内容 | 说明 |
| --- | --- | --- |
| 左·上 | 视觉工具箱 | 按 图像输入 / 图像处理 / 检测工具 / 结果判定 四段分组：图像源 / 图像转换 / 直方图 / 计数 / 斑点分析 / 缺陷检测 / 卡尺测距 / 尺寸测量 / 圆查找 / 定位 / 识别 / 模板匹配 / 结果判定，自绘彩色标签 + 短码 + 说明；**按住拖到画布**即添加节点，也可双击条目直接添加（分组标题不可拖） |
| 左·下 | 工具属性 | 选中节点后按 `FlowCatalog.GetParameterSpecs(类型)` **自动生成参数控件**（NumericUpDown / CheckBox），修改即写入节点并标记工程未保存；同时显示运行状态、结果文字、上游/下游连线，并提供“恢复该工具默认参数” |
| 中 | 流程画布 | **从上到下**纵向流程：拖入/拖动节点、端口拖线、连线工具点选连线、右键“连接到…”、**中键框选多个工具后右键整理/对齐/批量删除**、删除、缩放；**运行成功节点背景浅绿 + 绿点，失败节点背景浅红 + 红点**，副标题显示耗时或“点击查看原因” |
| 右 | 图像显示 | **双页签**：`分析结果图`（**点哪个工具就显示哪个工具自己那张分析图**，未选中时显示流程最后一步的图）与 `原图`（流程输入图）；页签右上角写明当前是哪张图，顶部显示缩放比例，底部显示像素信息 |

### 5.0 三种运行方式（顶部操作条）

| 按钮 | 执行范围 | 实现 |
| --- | --- | --- |
| 运行整个工程 | 当前工程流程的全部节点（起点 → 终点） | `FlowDesignViewModel.RunWholeProject()` → `IVisionFlowService.Run()` |
| 运行单个流程 | 只跑到**当前选中节点**为止：起点 → 选中节点的这条链路，下游节点状态不变 | `RunSelectedChain()` → `RunSegment(..., onlyNode:false)`，按需裁出子流程执行 |
| 运行选中工具 | 只执行**当前选中的这一个工具**，输入图取工程图像（或图像源节点自选图像） | `RunSelectedTool()` → `RunSegment(..., onlyNode:true)`，自动补一个合成输入图像源 |

子流程执行时节点按 Id 深拷贝，执行结果再按 Id 回写到画布上的原节点，因此“跑一段”或“跑一个”
都不会改动流程结构与已保存工程；结果图、绿/红状态、步骤列表、右侧预览与整流程运行完全一致。
若选中的节点还没连线接入流程，“运行单个流程”会提示改用“运行选中工具”。


### 5.1 十三类图像化标签（节点，对齐 QuickBuild 工具集）

工具箱按四段分组：**图像输入 / 图像处理 / 检测工具 / 结果判定**。括号内是对应的 VisionPro 工具名。

| 节点 | 短码 | 主题色 | 可调参数（属性面板） | OpenCV 实现（BLL/VisionFlowService） |
| --- | --- | --- | --- | --- |
| 图像源（CogAcqFifoTool） | SRC | 蓝 | **选择图像… / 用工程图像**、按工程 ROI 裁剪 | 读取工程图像（或节点自选图像）并按 ROI 裁剪，作为流程起点；输出 `image` / `image.width` / `image.height` |
| **图像转换**（CogImageConvertTool） | CVT | 青灰 | 转换方式：保持原图 / 转灰度 / 反相 / 缩放 50% / 缩放 200% | 只改图像不改结果：灰度化、按位取反、`Resize`；输出 `image` / `image.width` / `image.height` / `convert.mean` |
| **直方图**（CogHistogramTool） | HIST | 橄榄 | 直方图分箱数（8–256） | `MeanStdDev` + `MinMaxLoc` + `CalcHist`，图上叠加迷你直方图；输出 `hist.mean` / `hist.std` / `hist.min` / `hist.max` |
| 计数 | CNT | 绿 | 二值化阈值 / 最小目标面积 / 开运算核 / 反相 | 灰度 → 阈值 → 开运算 → 外部轮廓 → 面积过滤，逐目标标 `#n`；输出 `count.total` |
| **斑点分析**（CogBlobTool） | BLOB | 深青 | 二值化阈值 / 最小、最大斑点面积 / 反相 | 阈值分割后的连通斑点按面积过滤，描边标面积；输出 `blob.count` / `blob.areaMax` / `blob.areaMean` |
| 缺陷检测 | DEF | 红 | Canny 低/高阈值 / 缺陷最小、最大面积 | Canny + 闭运算，面积落在 `[MinArea, max(MinArea×20, 面积×2%)]` 记为疑点，红框标 `Dn`；输出 `defect.count` |
| **卡尺测距**（CogCaliperTool） | CAL | 棕 | 扫描方向（水平/垂直）/ 边缘梯度阈值 / 像素当量 | 中线逐像素灰度差找边缘，合并相邻点后取首末间距；边缘 < 2 判失败；输出 `caliper.width` / `caliper.count` / `caliper.centerX` / `caliper.centerY` |
| 尺寸测量 | DIM | 金 | 像素当量 / 最小轮廓面积 | 最大轮廓 `minAreaRect`，输出宽高 px/mm；**找不到轮廓判失败（红色）**；输出 `dimension.width` / `dimension.height` |
| **圆查找**（CogFindCircleTool） | CIR | 蓝 | 最小、最大半径 / 累加器阈值 | `MedianBlur` + `HoughCircles`（梯度法），取票数最高的圆画圆心/半径；找不到圆判失败；输出 `circle.count` / `circle.radius` / `circle.centerX` / `circle.centerY` |
| 定位 | LOC | 紫 | 最小目标面积 / 显示十字轴线 | 质心 + 最小外接矩形角度（归一化 0–90°），画十字与轴线；输出 `locate.x` / `locate.y` / `locate.angle` |
| 识别 | REC | 玫红 | 多边形逼近精度 / 圆度阈值 / 最小目标面积 | 多边形逼近 + 圆度：≥0.82 判圆，3/4 顶点判三角/矩形，其余多边形；输出 `recognize.total` / `recognize.circle` |
| **模板匹配**（CogPMAlignTool 简化版） | PAT | 洋红 | 匹配得分下限 / 角度搜索范围 ±° / 角度步长；**选择模板… / 用中央区域** | `MatchTemplate(CCoeffNormed)`，可选 ±角度旋转搜索；模板为空时取输入图中央 30% 区域；得分低于下限判失败；输出 `match.score` / `match.count` / `match.x` / `match.y` / `match.angle` |
| **结果判定**（CogResultTool） | RSLT | 深灰 | **判定指标（下拉）/ 运算符（下拉）/ 阈值** | 读取 Job 汇总的端子值 → 按规则判 PASS/FAIL，并把结论写进 Job；输出 `result.value` / `result.threshold` / `result.verdict` |

每个节点在执行后都会在输出图左下角绘制一条半透明结果条（ASCII，避免 OpenCV 无法写中文）；
参数缺省时回落到 `NodeParameterSpec` 默认值（阈值 128、Canny 50/150、最小面积 120、像素当量 0.05、累加器阈值 30、匹配得分 0.75），
因此旧工程（无 `Numbers`/`Flags` 字段）载入后行为与本示例一致，新增工具也不会改变已有工程的执行结果。

#### 5.1.0 模板匹配的模板从哪来

选中**模板匹配**节点，属性面板出现“模板图像”区：

- 默认“自动取输入图像中央 30% 区域”（不需要准备模板文件，适合先跑通流程）。
- 点 **选择模板…** → 选一张图作为模板，路径写入 `FlowNode.Texts[TemplatePath]` 随工程保存；步骤结果文字会带上模板文件名。
- 点 **用中央区域** → 撤消模板文件，回到自动取模板。

模板尺寸大于输入图时该节点直接判失败并提示；角度搜索范围 > 0 时按步长逐个旋转模板做匹配，取最高分。

#### 5.1.1 图像源可以选择图像

选中画布上的**图像源**节点，左下属性面板会出现“流程输入图像”区：

- 显示当前使用的是哪张图（`当前图像：工程图像 demo_sample.png` 或 `当前图像：xxx.bmp`，文件被移走时提示“执行时回落到工程图像”）。
- 点 **选择图像…** → 弹出文件对话框（png / jpg / bmp / tif）→ 该图成为这条流程的输入；选择后右侧图像区立即显示这张图。
- 点 **用工程图像** → 撤消自选图像，回到“工程属性”页配置的检测图像。

选择结果写入节点 `FlowNode.ImagePath` 并随工程 JSON 保存；执行时由
`VisionFlowService.ResolveFlowImagePath(flow, project.ImagePath)` 决定实际读取的图：
**节点自选图像优先**，文件不存在或未选择时回落到工程图像。图像源步骤的结果文字会带上来图文件名，便于核对。

### 5.2 画布交互（Views/Controls/FlowCanvas.cs，自绘控件）

流程方向为**从上到下**：节点顶部是输入端口、底部是输出端口，连线一律从上一节点底部流向下一个节点顶部。

- **拖拽添加**：从工具箱按住条目拖到画布即落一个节点；也可双击工具箱条目按层叠位置添加。
  拖放数据同时以 `typeof(FlowNodeType)` 和 `FlowCanvas.NodeTypeFormat`（`"VisionDemo1.FlowNodeType"`）两种格式打包，
  画布端任一格式命中即可接收——避免只按对象类型打包时格式名（`VisionDemo1.Models.FlowNodeType`）与画布查询名不一致导致“拖过去放不下”。
- **拖动节点**：左键按住节点卡片移动（画布自动换算缩放坐标）。
- **连线（三种方式，都不需要精准对准）**：
  1. 从节点**底部圆点**按下，直接拖到目标节点任意位置松开——端口热区按屏幕 16 px 判定（与缩放无关），节点底部 20 px 的整条带子都能起线；
     松手时若靠近目标节点顶部端口 26 px 也会自动吸附。
  2. **连线工具**（顶部按钮）：开启后依次点起点工具 → 目标工具即连线，被选起点显示橙色虚线框，`Esc` 或再次点按钮退出。
  3. **右键菜单“连接到 → 目标工具”**：在节点上右键，直接点目标节点名即可建立连线；同一菜单还有“断开输入/输出连线”。
- **自动拒绝**：自连、重复连线与成环；失败时底部状态栏给出原因。
- **删除 / 启停 / 缩放**：选中节点按 `Delete` 删除；双击节点切换启用/停用（停用节点跳过执行、原图透传）；
  滚轮缩放（0.5×–2×），`F` 键或双击画布空白处回到自适应；页脚实时显示“节点 N · 连线 M · 缩放 x% · 已选 K 个”。
- **框选（中键 / 空白处左键拖动，两种都行）**：
  1. **鼠标中键**在画布拖动 = 框选；**中键单击**不拖动 = 只选中鼠标下的那 1 个工具（点空白则取消选择）。
  2. **空白处按住左键拖动**同样框选（笔记本没有中键、或中键被驱动占用时用这个）；若只是左键点一下空白则沿用原行为：取消选择。
  3. 拖动过程显示蓝色虚线矩形与实时尺寸；松手后矩形保留为橙色虚线区域，与矩形相交的节点**全部被选中**
     （多个橙色描边 + 右下角橙色角标，主节点描边更粗），页脚与状态栏提示“已选 N 个”，左下属性面板顶部也会显示“已框选 N 个工具”。
  4. `Ctrl + 拖动` 为**累加选择**；`Ctrl+A` 全选；点空白处或右键“取消选择”清空；拖动途中切窗口（失去鼠标捕获）会自动放弃本次框选，不会卡住。
  选中后可**整组拖动**（左键拖任一选中节点，其余节点同步位移）。
- **框选后的右键整理菜单**（选中 ≥2 个节点时）：整理成一列（从上到下）/ 整理成一行（从左到右）/
  水平居中对齐 / 水平左对齐 / 顶部对齐 / 垂直等距分布 / 对齐到 20 px 网格 / 删除选中的 N 个工具 / 取消选择 / 全部选中。
  对应方法为 `ArrangeSelectedVertical / ArrangeSelectedRow / AlignSelectedCenterX / AlignSelectedLeft / AlignSelectedTop /
  DistributeSelectedVertical / SnapSelectedToGrid`，也便于后续挂到工具条按钮。
- **纵向排列**：顶部按钮或右键“纵向排列（从上到下）”把执行链按顺序摆成一列，未接入主链的节点排到右侧一列；
  旧工程（横向摆放）在载入时会自动迁移成纵向（`VisionFlow.NormalizeVerticalLayout()`，只改坐标不动连线与参数）。
- **运行状态着色**：执行前 `flow.ResetRunState()`；每步结束写回 `RunState / RunMessage / ElapsedMs`，成功=浅绿背景+绿点，失败=浅红背景+红点。
- 连线用垂直方向的三次贝塞尔（S 形）+ 向下箭头，起点画接点小圆；拖动时目标节点会高亮成橙色虚线框，避免连错。

### 5.3 图像显示与编辑（Views/Controls/ImageViewer.cs）

右侧图像区上方有**两个页签按钮**：

- `分析结果图`：**每个工具在运行时把自己那张分析图缓存在节点结果里**，点哪个工具就显示哪张（只含本工具自己的标注，不会把上游工具的框和字叠上来）；未选中/无结果时显示流程最后一步的图，再回落到工程原图。
- `原图`：这条流程真正的输入图——图像源节点选了自定义图像就是那张图，否则是工程配置的检测图像
  （`FlowDesignViewModel.SourcePreviewImage`，页面复制一份后显示，避免与 VM 的位图共享生命周期）。

切换页签只切换显示，缩放/平移/编辑互不影响；两个页签的**图像窗口都支持点鼠标右键弹出功能菜单**（`ContextMenuStrip` 非模态弹出，左键点菜单项立即执行，右键拖动不会被误当成平移）：

| 菜单项 | 作用 |
| --- | --- |
| 适应窗口（双击图像同效） | 整图完整可见（等比例，改变窗口大小也会自动适应） |
| 实际像素 1:1 | 100% 显示并居中 |
| 放大 / 缩小 | 以鼠标位置为锚点的 1.15× / 0.87× 缩放（滚轮同样生效） |
| 重置视图 | 缩放回 1:1、偏移归零，等于重新打开该图 |
| 拖动模式（左键按住平移） | 勾选后可用**左键**拖拽平移；不勾选时中键也能随时平移；该项只影响左键，右键始终留给菜单 |
| 移动图像 → 向左/向右/向上/向下移动 | 键盘之外的方向微调（每次 40 px），适合精细对位 |
| 显示像素信息（状态栏） | 勾选（默认开）后鼠标移动时底部显示“像素 (x, y) ｜ RGB ｜ 灰度” |
| 保存图片… | 把当前显示（含编辑结果）另存为 PNG/JPEG |
| 编辑图片 → 转灰度 / 反色 / 旋转 90° / 水平镜像 | 像素级编辑（Graphics + ColorMatrix / RotateFlip，不依赖 OpenCV），结果显示在图像区 |
| 编辑图片 → 还原显示 | 丢弃编辑结果，回到节点结果图 / 原图 |

无图时菜单里“保存图片…/编辑图片”自动置灰；图像区标题栏也提示了入口：
`分析结果（右键：适应窗口 / 像素 / 拖动 / 移动 / 编辑）`、`原图（右键：同上）`。

点击画布上的某个工具节点，右侧自动切回 `分析结果图` 并显示该节点结果，可在其上直接做上述查看与编辑操作；
点 `原图` 页签可随时对照流程输入原图；参数改动会清空该节点的旧结果图（回到“待运行”），
需要重新“运行整个工程 / 运行单个流程 / 运行选中工具”。

### 5.4 执行与保存

- **运行整个工程**：`FlowDesignViewModel.RunWholeProject()` → `VisionFlowService.Run(图像路径, Flow, 参数, ROI)`，
  按连线顺序串成处理链逐节点执行，返回每步耗时/结果文本/每步标注图与最终图；
  节点异常（含“尺寸/定位未找到目标”）只把该步标记为失败并继续后续节点，画布对应节点变红。
  执行的图像 = `VisionFlowService.ResolveFlowImagePath`（图像源自选图像优先，否则工程图像）。
- **运行单个流程 / 运行选中工具**：`RunSegment(imagePath, flow, parameter, roi, endNodeId, onlyNode)`，
  用 `BuildSegment` 深拷贝出“起点 → 选中节点”或“仅选中节点（补合成输入图像源）”的子流程再复用同一执行引擎，
  结果按节点 Id 回写原流程节点，所以只更新该段节点的绿/红状态与结果图。合成输入节点的 Id 固定为 `__input__`，不计入步骤列表。
- **保存工程**：把画布上的 `VisionFlow` 写回 `VisionProject.Flow`（含节点参数与图像源 `ImagePath`），
  再走 `IProjectService.Save`（`.tmp` + `File.Replace` 原子写）。
- **持久化结构**（`Data\Projects\*.vprj`）：

```json
"Flow": {
  "Nodes": [ { "Id": "…", "Type": "ImageSource", "Title": "图像源", "X": 20, "Y": 30, "Enabled": true,
               "ImagePath": "D:\\Images\\part001.bmp",
               "Numbers": { "Threshold": 128, "MinArea": 120 }, "Flags": { "Invert": false } } ],
  "Links": [ { "FromId": "…", "ToId": "…" } ]
}
```

`ImagePath` 缺省（或文件不存在）即使用工程图像，因此旧工程无需迁移。

枚举以名称序列化（`StringEnumConverter`），手工可读；旧工程无 `Flow` 字段时载入即补默认示例流程，
因此“保存工程 → 关闭 → 打开/导入工程”即可原样恢复流程图与全部节点参数。

默认示例流程：图像源 → 计数 → 缺陷 → 尺寸 → 定位 → 识别 → 结果判定（7 节点 6 连线），点“示例流程”可随时重置。

### 5.5 Job 层：判定、统计与报告（对照 QuickBuild 的 Job 面板）

`VisionFlowService.Run` 现在同时做两件事：执行节点 + 汇总 **Job**。

- **端子（Terminal）**：每个节点执行时把结果写进 `FlowStepResult.Values`（键如 `dimension.width`），
  `VisionFlowService` 再把它们汇总进 `FlowRunResult.Values`（后写覆盖同名键），这就是 VisionPro 里“工具输出 → 下游工具输入”的连值模型。
- **判定**：`ApplyJobVerdict` 的规则是“任一节点失败 → FAIL；否则以最后一个结果判定节点的结论为准；
  没有结果判定节点时全部成功即 PASS”，字面显示在 `FlowRunResult.VerdictMessage`。
- **Job 报告 / 统计**：`BLL/JobService.cs`（`IJobService`）
  - `Record(result, project)` → 生成 `JobReport`（Job 名、判定、耗时、每步成败、全部输出值 + 来源工具），
    累加 `JobStatistics`（PASS / FAIL / 合计 / 合格率），保留最近 50 条历史；
  - 工程 `Job.AutoAppendRecord = true` 时，每次判定往 `Data\Jobs\{Job名}.job.log` 追加一行（时间 / 判定 / 耗时 / 关键值），可直接给 MES 或现场留痕；
  - `ExportReport(report, path)` 导出可读文本报告，界面“导出报告”也支持另存 CSV（`JobReport.ToCsv()`）。
- **Job 配置随工程保存**：`VisionProject.Job`（`JobSetting`：Name / RunMode / AutoAppendRecord），
  旧工程载入时自动补默认 Job，不影响原有流程。
- **界面**：画布下方常驻 Job 状态栏（`VisionWorkbenchUC.BuildJobBar`）：
  Job 名输入框、运行模式下拉（单次 / 连续，连续由 `Timer` 每 0.9 s 重跑整个工程）、统计文字、
  判定大字（绿/红/灰）、输出值 `ListView`（指标 / 数值 / 单位 / 来源工具 / 键）、“统计清零”与“导出报告”。

### 5.6 工具树分组与枚举参数（对照 QuickBuild 的 Tool Tree / Property Grid）

- 工具箱改为**分组工具树**：`图像输入 / 图像处理 / 检测工具 / 结果判定` 四段标题（`PaletteHeader`，`DrawMode=OwnerDrawVariable`，标题 28 px、工具 44 px），
  分组标题不可选中、不可拖动；`FlowCatalog.GroupOrder` + `FlowCatalog.GetDefaultGroupId` 是唯一分组依据。
- `VisionFlow.Groups`（`List<ToolGroup>`）+ `FlowNode.GroupId` 随工程保存；
  `VisionFlow.NormalizeGroups()` 为旧工程补组、补判定规则，载入时自动调用。
- 参数类型新增 `NodeParameterKind.Choice`：`NodeParameterSpec.Choice(key, label, options, default)` 在属性面板渲染成下拉框，
  值存 `FlowNode.Texts`（`GetText` / `SetText`）；结果判定节点正是靠它选“判定指标 / 运算符”。
- 属性面板新增两行：**工具组**（这个工具属于哪一段）和 **端子**（`FlowCatalog.DescribeTerminals` 输出的输入/输出清单）。

### 5.7 应用向导（对照 VisionPro 的 Application Wizard）

`ViewModels/ApplicationWizardViewModel.cs` + `Views/Pages/ApplicationWizardUC(.Designer).cs`，页面 Key `app.wizard`：

1. 图像源（必填，显示尺寸，未选图 `GoNext()` 返回 false）
2. 工具与检测区域（9 类检测工具：尺寸/计数/斑点/缺陷/卡尺/圆查找/定位/识别/模板匹配，+ ROI 勾选与 X/Y/宽/高，换工具自动同步端子说明与默认判定指标）
3. 工具参数（按 `NodeParameterSpec` 自动生成数值/开关编辑器）
4. 判定规则（指标 + 运算符 + 阈值 → 生成 `JobRule`，实时显示“当 … 时判 PASS”）
5. 输出与记录（应用名、工程编码、Job 名自动为“应用名_Job”、是否自动写记录）
6. 完成（摘要 + “生成并打开”）

`BuildProject()` 返回“图像源 → 检测工具 → 结果判定”的三段流程 + `JobSetting`，`Generate()` 保存到
`Data\Projects\{名称}.vprj` 并切到会话；生成后仍可在工作台继续调整。入口：工具栏“应用向导”按钮 + 帮助菜单“应用向导…”。

---

## 6. 图像处理与测量算法（BLL/VisionAnalysisService）

处理链：ROI 裁剪 → 灰度 → 高斯/中值滤波 → 阈值（固定或自适应，可反相）→ Canny →
`FindContours` → 面积过滤 → 最大轮廓最小外接矩形 + 圆度/质心/周长 → 评分（0–100，≥ 阈值判 OK）。

输出指标：灰度均值/标准差/最小最大、边缘密度、轮廓数、宽高（px 与 mm）、面积、周长、圆度、质心、
综合评分；并生成结果位图（绘制 ROI 框与轮廓标注）。像素当量 `PixelSizeMm` 用于 px→mm 换算。

---

## 7. 依赖

| 依赖 | 版本 | 用途 |
| --- | --- | --- |
| OpenCvSharp4 | 4.10.0.20240616 | OpenCV 的 .NET 封装（引用 netstandard2.0 版） |
| OpenCvSharp4.runtime.win | 4.10.0.20240616 | 原生 `OpenCvSharpExtern.dll`（win-x64） |
| Newtonsoft.Json | 13.0.4 | JSON 持久化 |
| System.Memory / System.Buffers / Unsafe / Numerics.Vectors / ValueTuple | 见 csproj | OpenCvSharp 传递依赖（net472 需显式引用 + 绑定重定向） |
| System.Windows.Forms.DataVisualization | .NET Framework 自带 | 图表（Chart） |

依赖全部来自本机 NuGet 全局缓存 `%UserProfile%\.nuget\packages`，csproj 用 `$(NuGetCache)` 直接 HintPath，
无需联网还原。

---

## 8. 验证覆盖（实测）

`--selftest`：**69 项全部 PASS**（退出码 0），流程 / Job / 新工具 / 分析图 / 向导相关 45 项：示例流程结构（7 节点 6 连线）、流程执行成功（7 步）、
流程输出图生成、连线规则校验、计数/缺陷/尺寸/定位/识别五类节点均有结果、**Job 判定 PASS**、
**端子输出已汇总**（`count.total` / `dimension.width` / `locate.angle` 都在 `FlowRunResult.Values`）、
**结果判定节点有结论**、**工具组归一**（≥4 组、节点都有 GroupId、结果节点归“结果判定”）、**端子目录完整**、
**Job 报告生成 / 统计累计 / 报告导出**、**判定规则反向生效**（阈值 999999 → FAIL）、恢复规则后再判 PASS、
**节点运行状态全部成功**、流程结果图已保存（`Data\selftest_flow.png`）、流程持久化一致、
**尺寸节点失败判定**（把最小轮廓面积调到 200000 后该节点判 Failed 且整条流程失败）、**前序节点仍成功**、
**节点参数持久化**（阈值 99 / 反相 true / 最小面积 200000 保存后重新载入一致）、
**图像源选图优先于工程图像**、**图像源选图后可用节点图像执行**（结果文字带上来图文件名）、
**节点图像缺失回落工程图像**、**图像源选图随工程持久化**（`ImagePath` 往返一致）、
**扩展工具连线成链**（图源→转换→直方图→斑点→卡尺→圆→模板→判定，8 步）、**工具目录含新工具**（13 类、端子齐全）、
**图像处理工具组**、**扩展工具全部执行成功**、**图像转换输出平均灰度**、**直方图统计有输出**、
**斑点分析有结果**（测试图 2 个亮块）、**卡尺测距约 20 mm**（400 px × 0.05）、**圆查找输出圆心半径**、
**模板匹配得分高**（自动取中央区域）、**模板文件匹配生效**（结果文字带模板文件名）、**卡尺参数生效**（阈值 120 仍测 20 mm）、
**新指标参与 Job 判定**（模板得分 ≥ 0.7 → PASS）、**扩展工具栏结果图已保存**（`Data\selftest_tools.png`）、**每步都缓存独立分析图**（8 步 8 张互不相同）、**分析图不叠加上游标注**（“图源→计数→尺寸”与“图源→尺寸”的尺寸图逐像素一致）、**上游工具图仍带自己的标注**、
**向导未选图不能前进 / 向导步骤数 / 向导可前进 / 向导生成三段流程 / 向导写入 ROI 与 Job /
向导保存并打开工程 / 向导工程可执行且判定 PASS / Job 统计可清零**；
其余 24 项覆盖图像、工程、记录、CSV、重载一致性。

`--uitest`：主窗体 + 三栏工作台启动成功（退出码 0）；**启动自动创建空白工程（流程 0 节点、未保存）**；
打开演示工程执行分析 → 评分 67.1（OK）、宽 20.00 mm；
**运行整个工程 → 7/7 步成功且判定 PASS**；选中“缺陷检测”节点后属性面板显示参数/状态/结果；
**每工具分析图独立：依次点开 计数/缺陷/尺寸/定位/识别，右侧 5 张图互不相同且页签提示“分析图：工具 XXX”**；
选中“图像源”节点 → 属性面板出现“选择图像… / 用工程图像”并显示当前图像；
**工具箱拖放数据可被画布接收（新打包 True / 旧打包 True）+ 拖放生成节点成功**；
**运行单个流程（到“定位”）5/5 步成功且“识别”保持未运行**；**运行选中工具（缺陷检测）成功**；
**流程默认纵向排列**（SRC(60,24) → CNT(60,116) → … → REC(60,484)，同一列 y 递增）；
**连线工具开关 开 True / 关 True**；**断开“定位→识别”后用“连接到”重建，连线仍为 6 条**；**纵向排列按钮后仍为纵向**；
**右侧图像双页签：页签 2 个、原图有图 True**；
**中键框选 ROI：框住前 4 个工具 → 全部选中且区域高亮**；**框选单个工具 → 只选中 1 个**；**框选后整理成一列（同列、Y 递增）**；
**框选后居中对齐 + 20 px 网格对齐**；**两个图像窗口右键菜单各 12 项且含适应窗口/实际像素/拖动模式/移动图像/显示像素信息/**
**保存图片/编辑图片**；**右键菜单弹出可见 True → 收起 True**；
**Job 状态栏：判定 PASS、输出值 14 行**、**工具箱分组 4 组 / 13 个工具、运行模式 = 单次运行/连续运行**、
**应用向导：6 步、可逐级前进到第 3 步、参数 2 行**；**帮助文档可定位（`docs\使用帮助文档.md`，帮助菜单 / F1 打开）**；
退出确认弹窗按钮为 **保存 / 取消**；8 个功能页面（含 `app.wizard`）全部以弹窗打开成功。截图：
`Data\uitest_workbench.png`（三栏工作台）、`uitest_workbench_node.png`（选中节点 + 属性面板）、
`uitest_workbench_source.png`（图像源可选图像）、`uitest_workbench_source_alt.png`（换图执行）、
`uitest_workbench_run_menu.png`（三个运行按钮 + 只跑到选中节点）、
`uitest_workbench_vertical.png`（纵向流程画布 + 底部端口连线）、`uitest_workbench_source_tab.png`（原图页签）、
`uitest_workbench_roi.png`（中键框选 4 个工具：橙色框 + 多选描边 + 页脚已选数）、
`uitest_workbench_job.png`（Job 状态栏：判定 + 计数 + 输出值列表）、`uitest_wizard.png`（应用向导第 3 步）、
`uitest_workbench_toolimage.png`（点开“识别”工具：右侧只有识别自己的框 + 页签提示“分析图：工具 识别”）、
`uitest_wizard_page.png`（向导页弹窗）、
`uitest_workbench_blank.png`（启动即有的空白工程：0 节点画布 + 提示文字）、
`uitest_exit_confirm.png`（退出保存确认），
`uitest_analysis.png / uitest_charts.png / uitest_records.png / uitest_logs.png / uitest_projects.png / uitest_property.png / uitest_setting.png`。

> 说明：当前环境未能安装 SQLite 提供程序，持久化统一用 JSON；缺陷/识别为演示级启发式算法；
> 流程执行按单链（每节点最多一进一出、禁止环路），不含分支/并行。

---

## 9. 扩展点

- 新增节点类型：`FlowNodeType` 加枚举 + `FlowCatalog` 补标题/短码/颜色/说明 + `VisionFlowService` 加一个 `ExecuteXxx` 分支，画布与工具箱自动出现新节点。
- 新增算法：在 `VisionAnalysisService` 增加处理方法并在 `VisionMetrics` 补字段，View 侧指标列表自动扩展。
- 新增页面：`PageRegistry` 注册节点 + `PageFactory` 注册工厂 + 新建 `XxxUC`(cs/Designer) + `XxxViewModel`；
  主窗体顶部加一个按钮调用 `ShowPageDialog(PageKeys.Xxx)` 即以弹窗打开，无需改动工作台。
- 新增图像编辑动作：在 `Views/Controls/ImageViewer.cs` 的右键菜单“编辑图片”下加一项，编辑逻辑只操作 `Bitmap`，不影响算法层。
- 换数据库：实现 `IProjectRepository / IRecordRepository / ISettingRepository`（如 SQLite）并在 `AppServices` 替换即可，上层无需改动。
- 接工业相机：在 `ImageAnalysisViewModel.LoadImage` 前注入采集服务，替换图像来源。

<img width="977" height="635" alt="image" src="https://github.com/user-attachments/assets/4f6fcaea-0b05-4fc4-85b6-e98aa7983f06" />
<img width="1280" height="767" alt="屏幕截图 2026-12-27 144017" src="https://github.com/user-attachments/assets/4b6468e6-9242-4c51-a94f-d80e7098165b" />
<img width="1280" height="743" alt="image" src="https://github.com/user-attachments/assets/b50c1d40-d831-4be4-9d9e-0fe33a0506f9" />
<img width="521" height="608" alt="image" src="https://github.com/user-attachments/assets/7fceada4-fce7-4b5d-ad9b-15f095429479" />
<img width="977" height="635" alt="image" src="https://github.com/user-attachments/assets/ede4c19d-8876-449d-bdb7-23d86d5805a8" />

<img width="1280" height="755" alt="image" src="https://github.com/user-attachments/assets/1212f065-35a2-4e20-b42f-fd20d6da5908" />

