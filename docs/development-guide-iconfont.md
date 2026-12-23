# IconFont 系统图标二次开发文档

**适用项目：** `H.Extensions.FontIcon`、`H.Style`、`H.Theme`、业务应用项目  
**核心类型：** `FontIcons`、`IconFontFamilys`、`FontIconTextBlock`、`FontIconButton`、`FontIconToggleButton`、`IconAttribute`、`SystemKeys.FontFamilyIcon`  
**相关能力：** 字体图标、Segoe MDL2 Assets、Segoe Fluent Icons、命令图标、主题图标字体切换、图标浏览和复制

本文介绍 WPF-Control 中 IconFont 系统图标的详细使用方式，重点说明 `Segoe MDL2 Assets` 和 `Segoe Fluent Icons` 是什么、如何在 XAML 和命令中使用字体图标、如何通过主题系统切换图标字体，以及如何扩展自己的图标使用方式。

---

## 1. IconFont 系统定位

IconFont 是用字体字形表示图标的方案。每个图标本质上是字体中的一个 Unicode 字符，例如：

```csharp
FontIcons.Add = "\ue710";
FontIcons.Delete = "\ue74d";
FontIcons.Save = "\ue74e";
```

在 WPF 中，只要控件使用正确的 `FontFamily`，并把对应字符设置到 `Text` 或 `Content`，就能显示图标。

典型使用：

```xaml
<TextBlock FontFamily="Segoe MDL2 Assets" Text="&#xE710;" />
```

或使用框架封装：

```xaml
<FontIconTextBlock Text="{x:Static h:FontIcons.Add}" />
```

---

## 2. 相关项目职责

| 项目 | 说明 |
|---|---|
| `H.Extensions.FontIcon` | 定义 `FontIcons`、图标字体 `IconFontFamilys`、图标枚举浏览扩展。 |
| `H.Style` | 提供 `FontIconTextBlock`、`FontIconButton`、`FontIconToggleButton` 样式。 |
| `H.Theme` | 提供 `SystemKeys.FontFamilyIcon`，用于主题级图标字体切换。 |
| `H.Modules.Theme` | 在 `ThemeOptions` 中维护可选图标字体集合。 |
| `H.Common` | 提供 `IconAttribute`、`IIconable`，用于命令和 Presenter 图标。 |

---

## 3. Segoe MDL2 Assets 是什么

`Segoe MDL2 Assets` 是 Windows 系统中的图标字体，最早广泛用于 UWP / Windows 10 的 MDL2 设计语言图标。

特点：

- Windows 系统内置字体。
- 包含常用系统图标，如添加、删除、保存、设置、搜索、返回、主页等。
- 图标通过 Private Use Area Unicode 码点访问，多数在 `E700` 附近开始。
- 在 WPF 中可以通过 `FontFamily="Segoe MDL2 Assets"` 使用。

示例：

```xaml
<TextBlock FontFamily="Segoe MDL2 Assets" Text="&#xE710;" />
<TextBlock FontFamily="Segoe MDL2 Assets" Text="&#xE74D;" />
<TextBlock FontFamily="Segoe MDL2 Assets" Text="&#xE74E;" />
```

对应：

| 码点 | 常见含义 |
|---|---|
| `E710` | Add |
| `E74D` | Delete |
| `E74E` | Save |

---

## 4. Segoe Fluent Icons 是什么

`Segoe Fluent Icons` 是 Microsoft Fluent Design 图标字体，面向 Windows 11 和新 Fluent 视觉风格。

特点：

- 图标风格更接近 Fluent Design。
- 新系统中通常内置，也可随项目资源嵌入使用。
- 覆盖大量 Fluent 风格系统图标。
- 与 `Segoe MDL2 Assets` 有部分相同或相近码点，但显示效果可能不同。
- 某些旧范围图标被标记为 legacy，不推荐新设计继续使用。

示例：

```xaml
<TextBlock FontFamily="Segoe Fluent Icons" Text="&#xE710;" />
<TextBlock FontFamily="Segoe Fluent Icons" Text="&#xE77B;" />
```

在项目中也可以使用内嵌字体：

```xaml
<TextBlock FontFamily="{x:Static h:IconFontFamilys.ResourceSegoeFluentIcons}" Text="&#xE710;" />
```

---

## 5. `IconFontFamilys` 图标字体来源

`H.Extensions.FontIcon.IconFontFamilys` 提供系统字体和资源字体两类入口：

```csharp
public static class IconFontFamilys
{
    public static FontFamily SystemSegoeMDL2Asset => new FontFamily("Segoe MDL2 Assets");

    public static FontFamily SystemSegoeFluentIcons => new FontFamily("Segoe Fluent Icons");

    public static FontFamily ResourceSegoeMDL2Asset =>
        new FontFamily(new Uri("pack://application:,,,/H.Extensions.FontIcon;component/Assets/SegMDL2.ttf", UriKind.Absolute),
            "./#Segoe MDL2 Assets");

    public static FontFamily ResourceSegoeFluentIcons =>
        new FontFamily(new Uri("pack://application:,,,/H.Extensions.FontIcon;component/Assets/Segoe Fluent Icons.ttf", UriKind.Absolute),
            "./#Segoe Fluent Icons");
}
```

| 属性 | 说明 |
|---|---|
| `SystemSegoeMDL2Asset` | 使用操作系统安装的 `Segoe MDL2 Assets`。 |
| `SystemSegoeFluentIcons` | 使用操作系统安装的 `Segoe Fluent Icons`。 |
| `ResourceSegoeMDL2Asset` | 使用项目内嵌的 `SegMDL2.ttf`。 |
| `ResourceSegoeFluentIcons` | 使用项目内嵌的 `Segoe Fluent Icons.ttf`。 |

建议：

- 如果希望跨系统稳定显示，优先使用 `ResourceSegoeMDL2Asset` 或 `ResourceSegoeFluentIcons`。
- 如果只面向确定存在对应字体的 Windows 环境，可使用系统字体。
- 项目默认主题中优先加入资源字体，避免目标机器缺少字体导致图标显示为方块。

---

## 6. `FontIcons` 常量

`FontIcons` 是常用图标码点的 C# 常量集合：

```csharp
public static class FontIcons
{
    public const string Add = "\ue710";
    public const string Cancel = "\ue711";
    public const string Setting = "\ue713";
    public const string Search = "\ue721";
    public const string Delete = "\ue74d";
    public const string Save = "\ue74e";
    public const string Globe = "\ue774";
}
```

XAML 使用：

```xaml
<FontIconTextBlock Text="{x:Static h:FontIcons.Add}" />
<FontIconTextBlock Text="{x:Static h:FontIcons.Delete}" />
<FontIconTextBlock Text="{x:Static h:FontIcons.Save}" />
```

C# 使用：

```csharp
button.Content = FontIcons.Add;
button.FontFamily = IconFontFamilys.ResourceSegoeMDL2Asset;
```

---

## 7. 基础 WPF 使用方式

### 7.1 `TextBlock` 直接使用

```xaml
<TextBlock
    FontFamily="Segoe MDL2 Assets"
    FontSize="24"
    Text="&#xE710;" />
```

或：

```xaml
<TextBlock
    FontFamily="{x:Static h:IconFontFamilys.ResourceSegoeMDL2Asset}"
    FontSize="24"
    Text="{x:Static h:FontIcons.Add}" />
```

### 7.2 `Button` 直接使用

```xaml
<Button
    FontFamily="Segoe MDL2 Assets"
    FontSize="20"
    Content="&#xE74E;" />
```

### 7.3 文本 + 图标组合

```xaml
<Button>
    <StackPanel Orientation="Horizontal">
        <TextBlock
            FontFamily="{DynamicResource {x:Static h:SystemKeys.FontFamilyIcon}}"
            Text="{x:Static h:FontIcons.Save}" />
        <TextBlock Margin="6,0,0,0" Text="保存" />
    </StackPanel>
</Button>
```

---

## 8. 使用 `FontIconTextBlock`

`FontIconTextBlock` 是专门用于显示字体图标的 `TextBlock`：

```csharp
public class FontIconTextBlock : TextBlock
{
    static FontIconTextBlock()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(FontIconTextBlock), new FrameworkPropertyMetadata(typeof(FontIconTextBlock)));
    }
}
```

默认样式：

```xaml
<Style TargetType="{x:Type local:FontIconTextBlock}">
    <Setter Property="FontFamily" Value="{DynamicResource {x:Static SystemKeys.FontFamilyIcon}}" />
    <Setter Property="Text" Value="&#xE700;" />
    <Setter Property="VerticalAlignment" Value="Center" />
    <Setter Property="FontSize" Value="{DynamicResource {x:Static FontSizeKeys.Icon}}" />
</Style>
```

使用示例：

```xaml
<FontIconTextBlock Text="{x:Static h:FontIcons.Add}" />
<FontIconTextBlock Text="{x:Static h:FontIcons.Search}" FontSize="18" />
<FontIconTextBlock Text="&#xE774;" />
```

优点：

- 自动绑定图标字体 `SystemKeys.FontFamilyIcon`。
- 自动使用主题字号 `FontSizeKeys.Icon`。
- 可以随主题系统切换图标字体。

---

## 9. 使用 `FontIconButton`

`FontIconButton` 是用于图标按钮的 `Button`：

```csharp
public class FontIconButton : Button
{
}
```

默认样式：

```xaml
<Setter Property="FontFamily" Value="{DynamicResource {x:Static SystemKeys.FontFamilyIcon}}" />
<Setter Property="Content" Value="&#xE711;" />
<Setter Property="Width" Value="{DynamicResource {x:Static LayoutKeys.ItemHeight}}" />
<Setter Property="Height" Value="{DynamicResource {x:Static LayoutKeys.ItemHeight}}" />
<Setter Property="FontSize" Value="{DynamicResource {x:Static FontSizeKeys.Icon}}" />
```

普通图标按钮：

```xaml
<FontIconButton Content="{x:Static h:FontIcons.Add}" />
<FontIconButton Content="{x:Static h:FontIcons.Delete}" />
```

命令图标按钮：

```xaml
<FontIconButton
    Command="{ShowGlobalizationViewCommand}"
    Style="{DynamicResource {x:Static h:FontIconButtonKeys.Command}}" />
```

`FontIconButtonKeys.Command` 样式会绑定：

```xaml
<Setter Property="Content" Value="{Binding RelativeSource={RelativeSource Mode=Self}, Path=Command.Icon}" />
<Setter Property="ToolTip" Value="{Binding RelativeSource={RelativeSource Mode=Self}, Path=Command.Name}" />
```

也就是说，只要命令实现了 `Icon` 和 `Name`，按钮就能自动显示图标和提示文本。

---

## 10. 使用 `FontIconToggleButton`

`FontIconToggleButton` 是用于开关图标的 `ToggleButton`：

```csharp
public class FontIconToggleButton : ToggleButton
{
    public string CheckedGlyph { get; set; }
    public string UncheckedGlyph { get; set; }
}
```

默认样式：

```xaml
<Setter Property="FontFamily" Value="{DynamicResource {x:Static SystemKeys.FontFamilyIcon}}" />
<Setter Property="CheckedGlyph" Value="\ue70e" />
<Setter Property="UncheckedGlyph" Value="\ue70d" />
```

触发器：

```xaml
<Trigger Property="IsChecked" Value="True">
    <Setter Property="Content" Value="{Binding RelativeSource={RelativeSource Mode=Self}, Path=CheckedGlyph}" />
</Trigger>
<Trigger Property="IsChecked" Value="False">
    <Setter Property="Content" Value="{Binding RelativeSource={RelativeSource Mode=Self}, Path=UncheckedGlyph}" />
</Trigger>
```

使用示例：

```xaml
<FontIconToggleButton />

<FontIconToggleButton
    CheckedGlyph="&#xEDB5;"
    UncheckedGlyph="&#xEF3B;" />
```

---

## 11. 命令图标：`IconAttribute`

框架中的命令通常继承 `DisplayMarkupCommandBase`，该基类会读取 `DisplayAttribute` 和 `IconAttribute`：

```csharp
public abstract class DisplayMarkupCommandBase : AsyncMarkupCommandBase, IIconable, INameable, IDescriptionable, IGroupable, IOrderable
{
    protected DisplayMarkupCommandBase()
    {
        DisplayAttribute d = this.GetType().GetCustomAttribute<DisplayAttribute>();
        this.Name = d?.Name;
        this.Description = d?.Description;
        this.GroupName = d?.GroupName;

        IconAttribute icon = this.GetType().GetCustomAttribute<IconAttribute>();
        this.Icon = icon?.Icon;
    }

    public string Name { get; set; }
    public string Icon { get; set; }
}
```

定义命令：

```csharp
[Icon(FontIcons.Globe)]
[Display(Name = "语言设置", Description = "显示设置语言")]
public class ShowGlobalizationViewCommand : ShowIocPresenterCommandBase<IGlobalizationViewPresenter>
{
}
```

XAML 使用：

```xaml
<FontIconButton
    Command="{ShowGlobalizationViewCommand}"
    Style="{DynamicResource {x:Static h:FontIconButtonKeys.Command}}" />
```

显示效果：

- `Content` = `Command.Icon`。
- `ToolTip` = `Command.Name`。
- `FontFamily` = `SystemKeys.FontFamilyIcon`。

---

## 12. 与 Theme 主题系统集成

主题系统通过 `SystemKeys.FontFamilyIcon` 管理图标字体：

```csharp
public static class SystemKeys
{
    public static ComponentResourceKey FontFamilyIcon =>
        new ComponentResourceKey(typeof(SystemKeys), "S.System.FontFamily.Icon");
}
```

图标控件默认使用：

```xaml
FontFamily="{DynamicResource {x:Static SystemKeys.FontFamilyIcon}}"
```

`ThemeOptions` 中维护可选图标字体：

```csharp
iconFontFamilys.Add(IconFontFamilys.ResourceSegoeFluentIcons);
iconFontFamilys.Add(IconFontFamilys.ResourceSegoeMDL2Asset);
iconFontFamilys.Add(IconFontFamilys.SystemSegoeMDL2Asset);
iconFontFamilys.Add(IconFontFamilys.SystemSegoeFluentIcons);
this.IconFontFamilys = iconFontFamilys;
this.IconFontFamily = this.IconFontFamilys.FirstOrDefault();
```

切换图标字体：

```csharp
Application.Current.Resources[SystemKeys.FontFamilyIcon] = this.IconFontFamily;
```

因此，所有使用 `DynamicResource {x:Static SystemKeys.FontFamilyIcon}` 的图标控件都会随主题配置更新。

---

## 13. 图标浏览和复制

### 13.1 `GetFontIcons`

`GetFontIconsExtension` 返回 `FontIcons` 中定义的常量集合：

```csharp
public class GetFontIconsExtension : MarkupExtension
{
    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        return FontIcons.GetValues().OrderBy(x => x.Item1);
    }
}
```

XAML 示例：

```xaml
<ListBox ItemsSource="{GetFontIcons}">
    <ListBox.ItemTemplate>
        <DataTemplate>
            <StackPanel Orientation="Horizontal">
                <FontIconTextBlock Text="{Binding Item2}" />
                <TextBlock Text="{Binding Item1}" />
            </StackPanel>
        </DataTemplate>
    </ListBox.ItemTemplate>
</ListBox>
```

### 13.2 `GetIconSegoes`

`GetIconSegoesExtension` 可按码点范围生成图标列表：

```csharp
public class GetIconSegoesExtension : MarkupExtension
{
    public int From { get; set; } = 0xE000;
    public int To { get; set; } = 0xF8CC;

    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        var ds = IconSegoeProvider.GetIconSegoes(this.From, this.To);
        return new IconSegoes(ds);
    }
}
```

`IconSegoeProvider.GetIconSegoes()` 默认基于 `FontIcons.CodePoints`，只枚举字体中实际存在的 2033 个图标码位，不会输出空白码位。完整码位、常量名与官方名称对照见 `SegoeFluentIcons-完整图标清单.md` / `.csv`。

XAML 示例：

```xaml
<ContentPresenter Content="{GetIconSegoes From=0xE700, To=0xE900}" />
<ContentPresenter Content="{GetIconSegoes From=0xEA00, To=0xEC00}" />
<ContentPresenter Content="{GetIconSegoes From=0xF000, To=0xF200}" />
```

生成项 `IconSegoe` 包含：

| 属性 | 说明 |
|---|---|
| `CodePoint` | 十进制码点。 |
| `Key` | XAML 实体形式，如 `&#xE710;`。 |
| `Value` | 实际 Unicode 字符。 |
| `CodeKey` | C# 字符串形式，如 `\xE710`。 |
| `CopyCommand` | 复制 `Key`。 |
| `CopyCodeKeyCommand` | 复制 `CodeKey`。 |

---

## 14. 码点写法说明

同一个图标码点在不同场景写法不同。

| 场景 | 写法 | 示例 |
|---|---|---|
| XAML 字符实体 | `&#xE710;` | `<TextBlock Text="&#xE710;" />` |
| C# 字符串 Unicode 转义 | `"\ue710"` | `button.Content = "\ue710";` |
| C# 十六进制字符串 | `"\xE710"` | 属性或复制展示场景。 |
| 常量 | `FontIcons.Add` | `Text="{x:Static h:FontIcons.Add}"` |

推荐：

- 业务代码和 XAML 中优先使用 `FontIcons.xxx`。
- 临时测试或复制自官方文档时使用 `&#xE710;`。
- 自定义新图标常量时使用 `"\ue710"`。

---

## 15. 使用 Segoe MDL2 Assets 和 Segoe Fluent Icons 的区别

| 对比项 | Segoe MDL2 Assets | Segoe Fluent Icons |
|---|---|---|
| 设计体系 | MDL2 / Windows 10 风格 | Fluent / Windows 11 风格 |
| 常见环境 | Windows 10+ | Windows 11 新环境更常见 |
| 图标风格 | 线性、系统传统图标 | Fluent 风格，更现代 |
| 兼容性 | 老项目兼容性较好 | 新项目视觉更统一 |
| 使用方式 | `FontFamily="Segoe MDL2 Assets"` | `FontFamily="Segoe Fluent Icons"` |
| 项目资源 | `ResourceSegoeMDL2Asset` | `ResourceSegoeFluentIcons` |

注意：

- 相同码点在两个字体中可能显示不同图标。
- 某些码点在某个字体中不存在，会显示为空白或方块。
- 如果切换图标字体后发现图标含义变化，应固定使用指定字体或调整码点。

---

## 16. 自定义图标常量

如果官方字体中存在新图标，但 `FontIcons` 中没有常量，可以在业务项目中定义扩展常量：

```csharp
public static class MyFontIcons
{
    public const string Robot = "\ue99a";
    public const string Dashboard = "\ue9d2";
}
```

XAML 使用：

```xaml
<FontIconTextBlock Text="{x:Static local:MyFontIcons.Robot}" />
```

如果希望贡献到框架，可以将常用码点加入 `H.Extensions.FontIcon.FontIcons`。

---

## 17. 自定义图标字体

除了 Segoe 系列，也可以使用业务自己的图标字体。

### 17.1 引入字体文件

例如：

```text
Assets/MyIcons.ttf
```

设置为资源后定义：

```csharp
public static class MyIconFontFamilys
{
    public static FontFamily MyIcons =>
        new FontFamily(new Uri("pack://application:,,,/MyApp;component/Assets/MyIcons.ttf", UriKind.Absolute),
            "./#MyIcons");
}
```

### 17.2 设置为全局图标字体

```csharp
Application.Current.Resources[SystemKeys.FontFamilyIcon] = MyIconFontFamilys.MyIcons;
```

或加入主题选项：

```csharp
app.UseThemeOptions(x =>
{
    x.IconFontFamilys.Add(MyIconFontFamilys.MyIcons);
});
```

> 是否可以直接添加取决于当前 `IIconFontFamilysOptions` 暴露的集合类型。若集合只读，可通过自定义 `ThemeOptions` 或应用启动时直接设置 `SystemKeys.FontFamilyIcon`。

### 17.3 定义自定义码点

```csharp
public static class MyIcons
{
    public const string Home = "\ue001";
    public const string Report = "\ue002";
}
```

使用：

```xaml
<FontIconTextBlock
    FontFamily="{x:Static local:MyIconFontFamilys.MyIcons}"
    Text="{x:Static local:MyIcons.Home}" />
```

---

## 18. 常见使用场景

### 18.1 菜单命令图标

```csharp
[Icon(FontIcons.Save)]
[Display(Name = "保存")]
public class SaveCommand : DisplayMarkupCommandBase
{
    public override Task ExecuteAsync(object parameter)
    {
        return Task.CompletedTask;
    }
}
```

```xaml
<MenuItem Command="{local:SaveCommand}" />
```

如果菜单样式绑定 `Command.Icon`，即可自动显示图标。

### 18.2 工具栏按钮

```xaml
<StackPanel Orientation="Horizontal">
    <FontIconButton Content="{x:Static h:FontIcons.Add}" ToolTip="新增" />
    <FontIconButton Content="{x:Static h:FontIcons.Edit}" ToolTip="编辑" />
    <FontIconButton Content="{x:Static h:FontIcons.Delete}" ToolTip="删除" />
    <FontIconButton Content="{x:Static h:FontIcons.Save}" ToolTip="保存" />
</StackPanel>
```

### 18.3 状态提示图标

```xaml
<StackPanel Orientation="Horizontal">
    <FontIconTextBlock Text="{x:Static h:FontIcons.Warning}" Foreground="Orange" />
    <TextBlock Margin="6,0,0,0" Text="存在未保存的更改" />
</StackPanel>
```

### 18.4 图标开关

```xaml
<FontIconToggleButton
    CheckedGlyph="{x:Static h:FontIcons.ChevronUp}"
    UncheckedGlyph="{x:Static h:FontIcons.ChevronDown}" />
```

---

## 19. 二次开发建议

- 优先使用 `FontIconTextBlock`、`FontIconButton`、`FontIconToggleButton`，避免重复设置字体和字号。
- 图标字体优先使用 `SystemKeys.FontFamilyIcon`，便于主题统一切换。
- 常用图标优先使用 `FontIcons` 常量，避免散落硬编码码点。
- 命令类使用 `[Icon(FontIcons.xxx)]`，配合 `FontIconButtonKeys.Command` 自动显示。
- 如果要求跨机器一致显示，优先使用资源字体 `ResourceSegoeMDL2Asset` 或 `ResourceSegoeFluentIcons`。
- 切换 `Segoe MDL2 Assets` 与 `Segoe Fluent Icons` 后要检查码点含义是否一致。
- 图标只表达辅助含义，重要操作仍建议保留文字或 `ToolTip`。
- 不建议用图标字体承载业务图片、复杂彩色图标或品牌 Logo。

---

## 20. 常见问题

### 图标显示为方块

检查：

1. `FontFamily` 是否正确。
2. 当前字体是否包含该码点。
3. 是否使用了系统不存在的字体。
4. 是否应改用 `IconFontFamilys.ResourceSegoeMDL2Asset` 或 `ResourceSegoeFluentIcons`。

### XAML 中 `\ue710` 不显示

XAML 属性中通常应写字符实体：

```xaml
<TextBlock Text="&#xE710;" />
```

或使用常量：

```xaml
<TextBlock Text="{x:Static h:FontIcons.Add}" />
```

`\ue710` 是 C# 字符串写法，不是普通 XAML 属性写法。

### 切换图标字体后图标变了

同一码点在 `Segoe MDL2 Assets` 和 `Segoe Fluent Icons` 中可能对应不同图形。解决方式：

- 固定使用某一个字体。
- 选择两个字体中都一致的码点。
- 针对不同字体定义不同图标常量。

### 命令按钮没有图标

检查：

1. 命令是否设置了 `Icon`。
2. 命令类是否标注 `[Icon(FontIcons.xxx)]`。
3. 按钮是否使用 `FontIconButtonKeys.Command` 样式。
4. 按钮 `FontFamily` 是否为图标字体。

### 图标大小不一致

图标字体不同，视觉边界可能不同。可通过：

```xaml
FontSize="20"
Width="32"
Height="32"
HorizontalContentAlignment="Center"
VerticalContentAlignment="Center"
```

统一显示。

---

## 21. 扩展资料

- Microsoft Learn：Segoe Fluent Icons font  
  `https://learn.microsoft.com/windows/apps/design/style/segoe-fluent-icons-font`

- Microsoft Learn：Segoe MDL2 Assets icons  
  `https://learn.microsoft.com/windows/apps/design/style/segoe-ui-symbol-font`

- WPF FontFamily 文档  
  `https://learn.microsoft.com/dotnet/api/system.windows.media.fontfamily`

- WPF 字体资源打包说明  
  `https://learn.microsoft.com/dotnet/desktop/wpf/advanced/packaging-fonts-with-applications`

- Unicode Private Use Area 说明  
  `https://learn.microsoft.com/windows/apps/design/style/segoe-fluent-icons-font#how-do-i-get-this-font`

---
---

## 22. 图标字体分层与拆分

图标字体按职责拆成三份，由依赖注入提供字体 URI 并组装成回退链，主题设置中不再提供图标字体下拉选择：

| 字体 | 承载程序集 | 码位段 | 数量 | 常量类 |
|---|---|---|---|---|
| `GeometryIcons.ttf` | `H.Controls.ShapeBox` | `U+E000–U+E01B`、`U+E100–U+E11F` | 60 | `H.Controls.ShapeBox.Base.ShapeIcons` |
| `VisionIcons.ttf` | `H.VisionDiagram.Vision` | `U+E200–U+E21B`、`U+E300–U+E313` | 48 | `H.VisionDiagram.Vision.VisionIcons` |
| `Segoe Fluent Icons.ttf` | `H.Extensions.FontIcon` | `U+E700–U+F8CC`（官方命名） | 1574 | `H.Extensions.FontIcon.FontIcons` |

- `FontIcons.cs`：微软官方 1.56 全量常量（含旧版保留字形与兼容别名），配合 `IconFontFamilys.ResourceSegoeFluentIcons` 显示。
- `ShapeIcons.cs` 与 `GeometryIcons.ttf` 均在 `H.Controls.ShapeBox`：通用 2D 几何 / ROI（28）与绘图编辑工具（32，含删除/清空/编辑/显示对象/上下箭头/圆弧卡尺/全屏），设计期可通过 `ShapeIcons.ResourceGeometryIcons` 固定使用该字体。
- `VisionIcons.cs`：视觉算子 / 流程节点（28）与运行硬件状态（20），字体资源与常量类均在 `H.VisionDiagram.Vision`。
- `H.Controls.ShapeBox` 与 `H.Controls.ShapeBox.Presenter` 中所有 `[Icon(...)]` 及下拉箭头统一使用 `ShapeIcons`，`ShapeFontIcons` 已移除；其它业务模块仍可使用 `VisionIcons` / `FontIcons`。

两份自有字体均为原创绘制（MIT 许可、`fsType=0`），码位互不重叠；v1.10 起按 Segoe Fluent Icons 1.56 的度量对齐：`unitsPerEm=2048`、`ascent=2048 / descent=0`、图标视觉框约 `1792×1792`（占 em 的 87.5%，常见区间 `128–1920`）、笔画约 128 字体单位、圆头圆角，与 Segoe 混排时无需再单独放大字号：

```xaml
<!-- 局部固定使用某一字体（设计期或特殊场景） -->
<FontIconTextBlock FontFamily="{x:Static sb:ShapeIcons.ResourceGeometryIcons}"
                   Text="{x:Static sb:ShapeIcons.Circle}" />
```

```csharp
// 通用 2D 几何 / 绘图（H.Controls.ShapeBox.Base）
public const string Circle = "\ue009";            // ShapeIcons
public const string RectangleROI = "\ue013";      // ShapeIcons
// 机器视觉业务（H.VisionDiagram.Vision）
public const string TemplateMatch = "\ue20b";     // VisionIcons
public const string ResultOK = "\ue305";          // VisionIcons
```

预览见 `GeometryIcons-图标预览.html`、`VisionIcons-图标预览.html`，完整草案见 `VMVisionIcons-草案清单.md` / `.csv`。

## 23. 依赖注入方式与自动回退

运行时全局图标字体由 `IIconFontSource` 契约驱动（`H.Extensions.FontIcon/IconFontSource.cs`）。契约只要求提供一个字体资源的绝对 pack URI（含 `#字体家族名`）：

```csharp
public interface IIconFontSource
{
    Uri Uri { get; }
}
```

`IconFontSource` 是其最简实现，注册时直接传入 URI 字符串或 `Uri`；工厂 `IconFontFallbackFactory.Create` 将全部来源按注册顺序拼接为逗号分隔的 `FontFamily` 回退链，并保证 `Segoe Fluent Icons` 始终排在末尾（避免其 `U+E001–U+E6FF` 旧版保留字形覆盖自有图标）：

```csharp
var chain = string.Join(", ", sources.Select(x => x.Uri.OriginalString));
return new FontFamily(new Uri("pack://application:,,,/"), chain);
```

### 23.1 各层注册

```csharp
// H.Extensions.FontIcon（由 AddDefaultThemeServices / AddThemeSegoeFluentIconFont 自动注册，兜底）
services.AddSegoeFluentIconFont();
//   Uri: pack://application:,,,/H.Extensions.FontIcon;component/Assets/Segoe Fluent Icons.ttf#Segoe Fluent Icons

// H.Controls.ShapeBox
services.AddGeometryIconFont();
//   Uri: pack://application:,,,/H.Controls.ShapeBox;component/Assets/GeometryIcons.ttf#GeometryIcons

// H.VisionDiagram.Vision
services.AddVisionIconFont();
//   Uri: pack://application:,,,/H.VisionDiagram.Vision;component/Assets/VisionIcons.ttf#VisionIcons
```

`AddApplicationServices()` 内部已通过 `AddDefaultThemeServices() → AddThemeSegoeFluentIconFont()` 注册 Segoe 兜底字体，应用一般无需重复调用 `AddSegoeFluentIconFont()`。

### 23.2 主 APP 注入

真正的机器视觉主 APP 在 `Apps/H.App.VisionMaster.UI/AppUIBase.cs`：

```csharp
protected override void ConfigureServices(IServiceCollection services)
{
    base.ConfigureServices(services);
    services.AddApplicationServices();   // 已注册 Segoe Fluent Icons
    services.AddGeometryIconFont();      // H.Controls.ShapeBox
    services.AddVisionIconFont();        // H.VisionDiagram.Vision
}

protected override void Configure(IApplicationBuilder app)
{
    base.Configure(app);
    // UseApplicationOptions() 内部经 UseDefaultThemeOptions() 调用 UseThemeIconFont()
    app.UseApplicationOptions();
}
```

`UseThemeIconFont()`（`H.Modules.Theme.Extension`，别名 `UseIconFontFallback()`）从 `Ioc.Services` 取出全部 `IIconFontSource`，调用 `IconFontFallbackFactory.Apply` 生成 `FontFamily` 回退链并写入 `Application.Current.Resources[SystemKeys.FontFamilyIcon]`。所有使用 `DynamicResource SystemKeys.FontFamilyIcon` 的控件自动生效，无需在 XAML 中指定 FontFamily：

```xaml
<FontIconTextBlock Text="{x:Static sb:ShapeIcons.Circle}" />
<FontIconButton Content="{x:Static v:VisionIcons.TemplateMatch}" />
<FontIconButton Content="{x:Static h:FontIcons.Save}" />
```

### 23.3 组装规则与约束

1. **必须使用绝对 pack URI 并带 `#字体家族名`**：WPF 的 `FontFamily(string)` 无法直接解析逗号分隔的绝对 pack URI，因此工厂以 `pack://application:,,,/` 为基 URI 调用 `FontFamily(Uri, string)`；传入相对 URI 或遗漏 `#FamilyName` 会导致静默回退到系统字体。
2. **兜底顺序**：`Segoe Fluent Icons` 始终排在回退链末尾；自有字体之间按 DI 注册顺序排列且码位互不重叠。`IconFontFallbackFactory.SegoeFluentIconsUri` 是判定兜底字体的唯一依据，各层注册时应复用该常量。
3. **字体资源 Build Action 必须为 `Resource`**：`GeometryIcons.ttf` 在 `H.Controls.ShapeBox`、`VisionIcons.ttf` 在 `H.VisionDiagram.Vision`、`Segoe Fluent Icons.ttf` 在 `H.Extensions.FontIcon` 的 csproj 中分别以 `<Resource Include="Assets\...ttf" />` 声明；pack URI 中的程序集名必须与实际程序集名完全一致。
4. **时序**：`ApplicationBase` 构造函数中已完成 `ConfigureServices → Ioc.Build`，早于 `OnStartup → Configure → App.xaml 资源加载`，因此 DI 注入在 `UseThemeIconFont()` 执行时已就绪。
5. **设计器**：XAML 设计器不执行 Startup，IoC 注入的字体在设计时不可见；如需设计时预览，可临时使用 `ShapeIcons.ResourceGeometryIcons` / `IconFontFamilys.ResourceSegoeFluentIcons` 静态属性。
6. **容错建议**：可在启动时用 `GlyphTypeface.CharacterToGlyphMap` 校验每个注入字体的特征码位（如 `E000`、`E200`、`E700`），避免 URI 写错后静默失效。

### 23.4 已移除的配置

`ThemeOptions` 中的 `IconFontFamily` / `IconFontFamilys` / `IconFontFamilySelectedIndex`、`IIconFontFamilysOptions`、`UseIconFontFamilysOptions`、`UseDefaultIconFontFamilys` 及 19 个多语言资源键已移除；`ThemeOptions.RefreshTheme` 也不再改写 `SystemKeys.FontFamilyIcon`。

### 23.5 与 Segoe Fluent Icons 风格/尺寸一致性

`GeometryIcons.ttf` 与 `VisionIcons.ttf` v1.10 已按 Segoe Fluent Icons 的实际字形度量校准：

| 项目 | Segoe Fluent Icons 1.56 | GeometryIcons / VisionIcons v1.10 |
|---|---|---|
| `unitsPerEm` | 2048 | 2048 |
| `hhea` ascent / descent | 2048 / 0 | 2048 / 0 |
| `OS/2` WinAscent / WinDescent | 2048 / 0 | 2048 / 0 |
| 图标视觉框（中位数） | 1920 × 1792 | 1766 × 1710 / 1766 × 1624 |
| 典型边距 | 128 左右 | 约 128–192 |
| 笔画粗细 | 约 128 单位 | 约 128 单位 |
| 风格 | 单色线性、圆头圆角 | 单色线性、圆头圆角 |

因此三款字体在同一 `FontSize` 下基线、行高与视觉大小一致，可放心混排，无需为 VisionIcons 单独设置字号系数。
## 24. Halcon 插件节点图标迁移至 VisionIcons

`VisionMaster/Plugins/Halcons`、`VisionMaster/Halcons`、`VisionMaster/H.VisionMaster.Halcons` 下 21 个项目的 180 处 `[Icon(...)]` 已统一改为 `VisionIcons.*`，不再使用 `FontIcons.*` 或裸 `\x` 码位；缺少 `using H.VisionDiagram.Vision;` 的源文件已补齐。各插件通过 `H.VisionMaster.Halcon` 传递引用 `H.VisionDiagram.Vision`，无需逐个修改 csproj。

语义映射原则：

| 算子类别 | VisionIcons 常量 |
|---|---|
| 标定 / 采集 / 输入输出 | `Calibration`、`CameraAcquire`、`ImageSource`、`ImageOutput` |
| 预处理 / 滤波 / 阈值 / 形态学 / 边缘轮廓 | `ImagePreprocess`、`Filter`、`Threshold`、`Morphology`、`EdgeDetect` |
| 定位 / 匹配 / 几何查找 / 测量 / Blob | `Locate`、`TemplateMatch`、`FeatureMatch`、`FindLine`、`FindCircle`、`Measure`、`BlobAnalysis` |
| 识别 / 颜色 / 缺陷 / 深度学习 | `OCR`、`Barcode`、`QRCode`、`DeepLearning`、`ColorDetect`、`DefectDetect` |
| 统计 / 评估 / 分支 / 模板命令 | `Statistics`、`Confidence`、`LogicBranch`、`Parameter`、`Reset` |
| 方案示例 | `SolutionLoad` |

8 个 Presenter XAML 中的 `Add` / `Delete` / `Up` / `Down` / `OpenFile` 属通用 UI 命令按钮，继续由 Segoe Fluent Icons 兜底，不纳入视觉算子字体。
## 25. ROI / 形状绘制 Presenter 图标迁移至 ShapeIcons

`H.VisionDiagram.Vision/Base` 下的 ROI 绘制入口 Presenter 与 ShapeBox.Presenter 属于同一套 2D 绘图工具，其图标已全部改为 `ShapeIcons.*`，清除 `FontIcons.*` 与裸 `\x` 码位；缺少的「圆弧卡尺」「全屏」按 v1.10 度量补为 `U+E11E`、`U+E11F`，`GeometryIcons.ttf` 扩充至 60 个图标。

| Presenter | 原图标 | ShapeIcons 常量 |
|---|---|---|
| `AddROICaliperArcPresenter` | `"\xF460"` | `CaliperArc` |
| `AddROICaliperCirclePresenter` | `"\xF0B4"` | `CaliperCircle` |
| `AddROICaliperLinePresenter` | `FontIcons.LeftStick` | `CaliperLine` |
| `AddROICirclePresenter` | `FontIcons.CircleRing` | `CircleROI` |
| `AddROIFullScreenPresenter` | `FontIcons.FitPage` | `FullScreen` |
| `AddROIPolygonPresenter` | `FontIcons.AddPolygon` | `PolygonROI` |
| `AddROIRotatedRectPresenter` | `FontIcons.AddRect` | `RectangleROI` |
| `AddVisionROIRingPresenter` | `FontIcons.CircleRing` | `RingROI` |
| `AddVisionROISectorPresenter` | `FontIcons.Radar` | `Sector` |
| `PolygonExclusionGotoStatePresenter` | `"\xF408"` | `ExclusionROI` |

其余项目管理、相机、通信、报表等 Presenter 中的通用 UI 图标仍由 Segoe Fluent Icons 兜底，不属于 2D 几何/ROI 字体范围。
## 26. 通用视觉算子 / 分组与 OpenCV 部分图标迁移

按「视觉相关的通用算子与分组」范围，将 `H.VisionDiagram.Vision` 剩余视觉图标、`H.VisionDiagram.OpenCV` 及 18 个 OpenCV 插件/模块共 **224 处** `[Icon(...)]` 迁移至自有字体（`VisionIcons` 217 处、`ShapeIcons` 7 处），涉及 188 个 `.cs` 文件；缺少的 `using H.VisionDiagram.Vision;` / `using H.Controls.ShapeBox.Base;` 已补齐，不再使用的 `using H.Extensions.FontIcon;` 已移除。

分层映射原则：

| 场景 | 目标常量 |
|---|---|
| 图像输入 / 输出 / 采集 | `ImageSource`、`ImageOutput`、`CameraAcquire`、`Camera` |
| 标定 / 畸变校正 / 光源模拟 | `Calibration`、`LightControl` |
| 预处理 / 滤波 / 阈值 / 形态学 / 边缘 | `ImagePreprocess`、`Filter`、`Threshold`、`Morphology`、`EdgeDetect` |
| 定位 / 匹配 / 查找 / 测量 / Blob | `Locate`、`TemplateMatch`、`FeatureMatch`、`FindLine`、`FindCircle`、`Measure`、`BlobAnalysis` |
| 颜色 / 缺陷 / 深度学习 / 二维码 | `ColorDetect`、`DefectDetect`、`DeepLearning`、`QRCode` |
| 分支 / 循环 / 结果 / 参数与模板命令 | `LogicBranch`、`Loop`、`ResultOutput`、`Parameter`、`Reset`、`Statistics`、`ResultOK` |
| 2D 绘图 / ROI 与像素拾取 | `ShapeIcons.Crop`、`ShapeIcons.PickPixel`、`ShapeIcons.Clear`、`ShapeIcons.CalibrationBoard` |

WPF-Control 中登录、帮助、项目、设置、消息等纯通用 UI 框架图标仍由 Segoe Fluent Icons 兜底；`Nugets/H.App.VisionMaster.OpenCV4` 为 NuGet 包项目，其 3 处节点图标亦未纳入本次迁移。

## 27. 图标字体 v2.0 风格精修（拉满 / 居中 / 圆润 / 箭头统一）

针对 v1.10 图标相对 Segoe Fluent Icons 偏小、重心偏左、箭头偏小且样式不一致的问题，重建两份字体（GeometryIcons.ttf 60 个、VisionIcons.ttf 48 个，码位与常量名均不变）：

1. **视觉框拉满**：逐图标按墨迹 bbox 等比归一化至 93.3% em（最大边 1911/2048 字体单位，中位 1912），视觉体量与 Segoe Fluent Icons 主流量级一致；保留字形原有宽高比。
2. **重心严格居中**：逐图标将墨迹中心对齐到 (1024, 1024)；同时修正 `hmtx` 左偏移（LSB = 真实轮廓 `xMin`）。v1.10 中 LSB 恒为 0 而 `xMin≈141`，导致所有字形在 WPF / FreeType 渲染时整体左移约 141 单位。
3. **笔画与圆润度**：统一圆头（round cap）与圆角连接（round join），矩形/三角形轻度圆角，最终笔画约 128–145 字体单位；度量仍为 `unitsPerEm=2048`、`ascent=2048 / descent=0`，与 Segoe 混排同基线。
4. **箭头统一**：改为圆角实心等腰箭头（主干止于箭头底边，圆头不会顶出尖端），头部下限放大到 2.4 设计单位；弧线末端箭头按切线方向对齐（Undo / Redo / Rotate / Loop / Reset）；`FullScreen` 使用向外粗圆头 V 形箭头并与四角框分离；`CaliperArc` 使用水平圆角双箭头；`ChevronUp/Down` 加粗并与 Segoe Chevron 风格一致；`Move` 四向与 `ResultOutput` 箭头同步放大。

所有 108 个字形已校验：cmap 与 `CodePoints` 一致、墨迹中心误差 ≤3 单位、零越界、LSB 与 `xMin` 一致；两份字体已重新打包进 `H.Controls.ShapeBox.dll` 与 `H.VisionDiagram.Vision.dll`。预览与对比页：`GeometryIcons-图标预览.html`、`VisionIcons-图标预览.html`、`VMVisionIcons-图标预览.html`、`图标风格一致性对比.html`。
