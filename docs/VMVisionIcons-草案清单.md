# VMVisionIcons 自有图标字体 · 100 图标草案清单

> 面向机器视觉通用平台（参考海康 VisionMaster 业务流程）与 2D 绘图/ROI 编辑场景。
> 本清单为**草案**，用于确认命名、分类、码位和图形语义；确认后再绘制 SVG 并生成 TTF。

## 约定

- 字体家族名暂定 `VMVisionIcons`，版本 `1.00`，码位从 `U+E000` 起按分类分段，全部位于 Unicode 私有使用区（PUA）。
- 绘制风格默认：24×24 画布网格、1.5 单位线宽、圆头圆角、单色线性描边；需要实心变体时成对扩展。
- 「迁移对照」列标出与现有 `ShapeFontIcons` / `ShapeBox` 类型的对应关系，便于后续替换微软字体码位。
- 图标轮廓需原创绘制，不描摹 Segoe Fluent Icons 或海康 VisionMaster 的现成图形。

## 统计

- 一、2D 几何 / ROI：**28** 个（`U+E000`–`U+E01B`）
- 二、绘图与编辑工具：**24** 个（`U+E100`–`U+E117`）
- 三、视觉算子 / 流程节点：**28** 个（`U+E200`–`U+E21B`）
- 四、运行与硬件：**20** 个（`U+E300`–`U+E313`）
- 合计：**100** 个

## 待确认

1. 风格参考：是否有 VisionMaster 或自有 UI 截图 / 图标规范可供对齐？
2. 视觉风格：统一线性，还是线性 + 实心成对？线宽与圆角有无要求？
3. 字体命名：家族名 `VMVisionIcons` 是否合适，或改用项目前缀 `HVisionIcons`？
4. 集成策略：新字体与 Segoe Fluent Icons 并存（推荐），还是逐步替换 `ShapeFontIcons`？

## 图标清单

### 一、2D 几何 / ROI

| 码位 | 常量名 | 中文名称 | 图形建议 | 迁移对照 |
|---|---|---|---|---|
| `U+E000` | `Point` | 点 | 实心小圆点 + 十字定位线 | ShapeFontIcons.Point |
| `U+E001` | `MultiPoint` | 多点 | 3 个以上离散点，虚线相连 | ShapeFontIcons.Points |
| `U+E002` | `Line` | 直线 | 斜向线段 + 两端控制点 | ShapeFontIcons.Line |
| `U+E003` | `PolyLine` | 折线 | 三段折线 + 顶点小方块 | ShapeFontIcons.PolyLine |
| `U+E004` | `Polygon` | 多边形 | 闭合五边形 + 顶点控制点 | ShapeFontIcons.Polygon |
| `U+E005` | `Rectangle` | 矩形 | 矩形轮廓 + 四角控制点 | ShapeFontIcons.Rect |
| `U+E006` | `RotatedRectangle` | 旋转矩形 | 倾斜矩形 + 旋转手柄 | ShapeFontIcons.RotateRect |
| `U+E007` | `RoundedRectangle` | 圆角矩形 | 圆角矩形轮廓 | — |
| `U+E008` | `Square` | 正方形 | 等边正方形 + 中心十字 | — |
| `U+E009` | `Circle` | 圆 | 圆形轮廓 + 圆心与半径点 | ShapeFontIcons.Circle |
| `U+E00A` | `Ring` | 圆环 | 同心双圆，内外半径可辨 | — |
| `U+E00B` | `Arc` | 圆弧 | 约 120° 圆弧 + 两端点 | ShapeFontIcons.Arc |
| `U+E00C` | `Ellipse` | 椭圆 | 横长椭圆 + 长短轴虚线 | ShapeFontIcons.Ellipse |
| `U+E00D` | `Sector` | 扇形 | 圆心引出两条半径 + 弧边 | — |
| `U+E00E` | `AnnularSector` | 环形扇区 | 内外双弧 + 两条径向边 | AnnularSectorShape |
| `U+E00F` | `Runway` | 跑道形 | 两端半圆的长条闭合轮廓 | GeometryFactory.Runway |
| `U+E010` | `Crosshair` | 十字准星 | 长十字 + 中心小圆 | — |
| `U+E011` | `Origin` | 坐标原点 | X/Y 箭头轴 + 原点圆 | — |
| `U+E012` | `Axis` | 坐标轴 | 带刻度的双向坐标轴 | — |
| `U+E013` | `RectangleROI` | 矩形 ROI | 虚线矩形 + 四角拉手 | ROIRectStateStyleSetting |
| `U+E014` | `CircleROI` | 圆形 ROI | 虚线圆 + 圆心十字 | ICircleROIShape |
| `U+E015` | `RingROI` | 圆环 ROI | 虚线双圆 + 内外调节点 | IRingROIShape |
| `U+E016` | `PolygonROI` | 多边形 ROI | 虚线多边形 + 顶点拉手 | IExclusionPolygonShape |
| `U+E017` | `ExclusionROI` | 排除区域 | 斜线填充区域 + 禁行斜杠 | IExclusionPolygonShape |
| `U+E018` | `CaliperRegion` | 卡尺区域 | 平行双线 + 垂直测量箭头 | CaliperCircleShapeStyleSetting |
| `U+E019` | `CalibrationBoard` | 标定板 | 棋盘格矩形 + 角点标记 | — |
| `U+E01A` | `Grid` | 网格 | 3×3 等分方格 | — |
| `U+E01B` | `BoundingBox` | 外接包围盒 | 点划线矩形 + 四角括号 | IBoundingBoxShape |

### 二、绘图与编辑工具

| 码位 | 常量名 | 中文名称 | 图形建议 | 迁移对照 |
|---|---|---|---|---|
| `U+E100` | `Select` | 选择 | 箭头指针 + 虚线选框 | — |
| `U+E101` | `Move` | 移动 | 四向箭头十字 | ShapeFontIcons.SIPMove |
| `U+E102` | `Rotate` | 旋转 | 环形箭头 + 中心点 | ShapeFontIcons.Rotate |
| `U+E103` | `Scale` | 缩放 | 对角双箭头 + 角点方框 | — |
| `U+E104` | `Pan` | 平移/抓手 | 张开手掌 | ShapeFontIcons.Hand |
| `U+E105` | `Draw` | 自由绘制 | 铅笔沿曲线书写 | ShapeFontIcons.Draw |
| `U+E106` | `Pen` | 画笔/像素笔刷 | 笔尖 + 短笔触 | ShapeFontIcons.CalligraphyPen |
| `U+E107` | `Eraser` | 橡皮擦 | 倾斜橡皮块 + 擦除痕迹 | ShapeFontIcons.Erase |
| `U+E108` | `Eyedropper` | 吸管/取色 | 滴管 + 下方色滴 | ShapeFontIcons.Eyedropper |
| `U+E109` | `PickPixel` | 拾取像素 | 取色十字 + 像素方格 | PickPixelShapeStyleSetting |
| `U+E10A` | `Ruler` | 标尺 | 带刻度直尺斜放 | ShapeFontIcons.Ruler |
| `U+E10B` | `CaliperLine` | 线卡尺 | 两条平行测量线 + 双向箭头 | RulerLineShapeStyleSetting |
| `U+E10C` | `CaliperCircle` | 圆卡尺 | 同心圆 + 径向测量箭头 | CaliperCircleShapeStyleSetting |
| `U+E10D` | `AngleMeasure` | 角度测量 | 两条射线 + 角度弧线 | AngleShape |
| `U+E10E` | `Crop` | 裁剪 | 裁切角框 + 虚线边缘 | ShapeFontIcons.Crop |
| `U+E10F` | `ZoomIn` | 放大 | 放大镜 + 加号 | — |
| `U+E110` | `ZoomOut` | 缩小 | 放大镜 + 减号 | — |
| `U+E111` | `FitToView` | 适应窗口 | 四角向内的箭头 + 画框 | — |
| `U+E112` | `Snap` | 吸附 | 磁铁 + 网格交点 | — |
| `U+E113` | `Undo` | 撤销 | 向左回弯箭头 | — |
| `U+E114` | `Redo` | 重做 | 向右回弯箭头 | — |
| `U+E115` | `TextAnnotation` | 文字标注 | 大写 T + 文本光标 | — |
| `U+E116` | `ArrowAnnotation` | 箭头标注 | 带实心箭头的指引线 | ShapeFontIcons.Arrow |
| `U+E117` | `Layer` | 图层 | 两张错叠的平行四边形 | — |

### 三、视觉算子 / 流程节点

| 码位 | 常量名 | 中文名称 | 图形建议 | 迁移对照 |
|---|---|---|---|---|
| `U+E200` | `ImageSource` | 图像输入 | 图像框 + 向内箭头 | ShapeFontIcons.Image |
| `U+E201` | `ImageOutput` | 图像输出 | 图像框 + 向外箭头 | — |
| `U+E202` | `CameraAcquire` | 相机采集 | 相机机身 + 快门/入射光 | — |
| `U+E203` | `Trigger` | 触发 | 闪电符号 + 信号脉冲 | — |
| `U+E204` | `LightControl` | 光源控制 | 条形光源 + 亮度射线 | — |
| `U+E205` | `Calibration` | 标定 | 棋盘格 + 标定十字 | — |
| `U+E206` | `ImagePreprocess` | 图像预处理 | 图像框 + 齿轮/调节滑块 | — |
| `U+E207` | `Filter` | 滤波 | 像素网格 + 卷积核高亮 | — |
| `U+E208` | `Threshold` | 阈值二值化 | 直方图 + 分割竖线 | — |
| `U+E209` | `Morphology` | 形态学 | 膨胀/腐蚀对比方块 | — |
| `U+E20A` | `EdgeDetect` | 边缘检测 | 物体轮廓 + 高亮边缘线 | — |
| `U+E20B` | `TemplateMatch` | 模板匹配 | 模板小框 + 大图定位框 | MyShapeTemplateMatch |
| `U+E20C` | `FeatureMatch` | 特征匹配 | 多个特征点 + 连线对应 | — |
| `U+E20D` | `Locate` | 定位 | 目标框 + 中心十字准星 | — |
| `U+E20E` | `FindLine` | 查找直线 | 直线 + 两侧搜索带 | — |
| `U+E20F` | `FindCircle` | 查找圆 | 圆 + 搜索环带 | — |
| `U+E210` | `FindArc` | 查找圆弧 | 圆弧 + 半径标注 | — |
| `U+E211` | `Measure` | 测量 | 双箭头尺寸线 + 数值刻度 | — |
| `U+E212` | `BlobAnalysis` | Blob 分析 | 连通区域轮廓 + 质心点 | — |
| `U+E213` | `OCR` | 字符识别 | 字符框 + 识别光标/ABC | — |
| `U+E214` | `Barcode` | 条码识别 | 竖向条纹码 + 扫描线 | — |
| `U+E215` | `QRCode` | 二维码识别 | 方形二维码定位角 + 扫描线 | — |
| `U+E216` | `ColorDetect` | 颜色检测 | 色块 + 吸管/色环 | — |
| `U+E217` | `DefectDetect` | 缺陷检测 | 工件轮廓 + 红色缺陷标记 | — |
| `U+E218` | `DeepLearning` | 深度学习 | 神经网络节点连线 | — |
| `U+E219` | `LogicBranch` | 逻辑分支 | 菱形判断 + 是/否两路 | — |
| `U+E21A` | `Loop` | 循环 | 环形箭头 + 次数标记 | — |
| `U+E21B` | `ResultOutput` | 结果输出 | 文档/结果卡 + 向外箭头 | — |

### 四、运行与硬件

| 码位 | 常量名 | 中文名称 | 图形建议 | 迁移对照 |
|---|---|---|---|---|
| `U+E300` | `Run` | 运行 | 实心右三角 | — |
| `U+E301` | `Step` | 单步 | 右三角 + 竖线 | — |
| `U+E302` | `Stop` | 停止 | 实心正方形 | — |
| `U+E303` | `Pause` | 暂停 | 双竖条 | — |
| `U+E304` | `Reset` | 复位 | 回环箭头 + 原点 | — |
| `U+E305` | `ResultOK` | 结果 OK | 圆形对勾 | — |
| `U+E306` | `ResultNG` | 结果 NG | 圆形叉号 | — |
| `U+E307` | `Confidence` | 置信度 | 仪表盘 + 百分比刻度 | — |
| `U+E308` | `ElapsedTime` | 耗时统计 | 秒表 + 计时指针 | — |
| `U+E309` | `Statistics` | 统计 | 柱状图 + 坐标轴 | — |
| `U+E30A` | `Log` | 日志 | 列表文档 + 时间行 | — |
| `U+E30B` | `Alarm` | 报警 | 警示三角 + 感叹号 | — |
| `U+E30C` | `SolutionSave` | 方案保存 | 软盘/方案卡 + 向下箭头 | — |
| `U+E30D` | `SolutionLoad` | 方案加载 | 文件夹 + 向上箭头 | — |
| `U+E30E` | `Parameter` | 参数 | 调节滑块 + 齿轮 | — |
| `U+E30F` | `Camera` | 相机 | 工业相机机身 + 镜头 | — |
| `U+E310` | `Lens` | 镜头 | 多层镜片剖面 + 光线 | — |
| `U+E311` | `IOTrigger` | IO/触发器 | 接线端子 + 脉冲波形 | — |
| `U+E312` | `PLC` | PLC 通信 | 控制器模块 + 总线接口 | — |
| `U+E313` | `MotionAxis` | 运动轴/机械手 | 导轨滑块 + 运动箭头 | — |
