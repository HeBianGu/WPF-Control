// Copyright (c) HeBianGu Authors. All Rights Reserved.
// Author: HeBianGu
// Github: https://github.com/HeBianGu/WPF-Control
// Document: https://hebiangu.github.io/WPF-Control-Docs
// QQ:908293466 Group:971261058
// bilibili: https://space.bilibili.com/370266611
// Licensed under the MIT License (the "License")

using H.Extensions.Expressions.Base;
using System.Globalization;
using System.Text;

namespace H.Extensions.Expressions.Keys;

/// <summary>
/// 格式化文本表达式：一段文本模板，其中 {组名.名称} 占位符在运行时逐个求值并替换成实际结果值。
/// 占位符内容沿用 <see cref="InputExpressionKeyTypeConverter"/> 的可解析文本（即 DisplayName）。
/// 未匹配的占位符原样保留，便于排查配置错误；单个表达式键行为不受影响。
/// </summary>
public class TextFormatExpressionKey : IInputExpressionKey
{
    public const char OpenBrace = '{';
    public const char CloseBrace = '}';

    public string Name { get; set; }

    public string GroupName { get; set; }

    private string _Format;

    /// <summary>文本模板，例如：状态:{模块状态},耗时:{耗时（ms）}(ms)</summary>
    public string Format
    {
        get => _Format;
        set => _Format = value;
    }

    public string DisplayName => this.Format ?? string.Empty;

    public override string ToString() => this.DisplayName;

    public override bool Equals(object obj)
    {
        if (obj is TextFormatExpressionKey other)
            return this.Format == other.Format;
        if (obj is IInputExpressionKey key)
            return this.DisplayName == key.DisplayName;
        return false;
    }

    public override int GetHashCode() => HashCode.Combine(this.Format);

    /// <summary>解析模板中所有 {占位符} 为表达式键。</summary>
    public IEnumerable<IInputExpressionKey> GetInnerKeys()
    {
        string format = this.Format;
        if (string.IsNullOrEmpty(format))
            yield break;
        var converter = new InputExpressionKeyTypeConverter();
        int index = 0;
        while (index < format.Length)
        {
            int open = format.IndexOf(OpenBrace, index);
            if (open < 0)
                yield break;
            int close = format.IndexOf(CloseBrace, open + 1);
            if (close < 0)
                yield break;
            string inner = format.Substring(open + 1, close - open - 1).Trim();
            index = close + 1;
            if (inner.Length == 0)
                continue;
            string expressionText = SplitFormat(inner, out _);
            yield return ParseKey(expressionText, converter);
        }
    }

    /// <summary>汇总模板内所有占位符命中的表达式，用于 DisplayValue 与订阅刷新。</summary>
    public IEnumerable<IInputExpression> GetInputExpressions(IEnumerable<IInputExpression> exps)
    {
        foreach (var key in this.GetInnerKeys())
            foreach (var exp in key.GetInputExpressions(exps))
                yield return exp;
    }

    /// <summary>逐个求值占位符并替换，返回拼装后的文本。</summary>
    public (bool success, object value) GetInputValue(IEnumerable<IInputExpression> exps, Type hitType = null)
    {
        string format = this.Format;
        if (format == null)
            return (false, default);
        var builder = new StringBuilder(format.Length);
        var converter = new InputExpressionKeyTypeConverter();
        int index = 0;
        while (index < format.Length)
        {
            int open = format.IndexOf(OpenBrace, index);
            if (open < 0)
            {
                builder.Append(format, index, format.Length - index);
                break;
            }
            builder.Append(format, index, open - index);
            int close = format.IndexOf(CloseBrace, open + 1);
            if (close < 0)
            {
                builder.Append(format, open, format.Length - open);
                break;
            }
            string inner = format.Substring(open + 1, close - open - 1).Trim();
            if (inner.Length == 0)
            {
                builder.Append(format, open, close - open + 1);
            }
            else
            {
                string expressionText = SplitFormat(inner, out string formatSpec);
                var key = ParseKey(expressionText, converter);
                var result = key.GetInputValue(exps);
                if (result.success)
                    builder.Append(FormatValue(result.value, formatSpec));
                else
                    builder.Append(format, open, close - open + 1);
            }
            index = close + 1;
        }
        return (true, builder.ToString());
    }

    /// <summary>
    /// 从占位符文本中剥离格式说明符，例如 "圆查找1.半径:F2" -> 表达式 "圆查找1.半径"，格式 "F2"。
    /// 仅当冒号后是常见的数值格式串（F/N/G/C/P/E/X/D 或自定义 0#.,% 组合）时才识别，
    /// 避免误伤 DisplayName 中本身带冒号的情况。
    /// </summary>
    private static string SplitFormat(string inner, out string formatSpec)
    {
        formatSpec = null;
        if (string.IsNullOrEmpty(inner))
            return inner;
        int colon = inner.LastIndexOf(':');
        if (colon <= 0 || colon == inner.Length - 1)
            return inner;
        string candidate = inner[(colon + 1)..].Trim();
        if (!IsFormatSpecifier(candidate))
            return inner;
        formatSpec = candidate;
        return inner[..colon].TrimEnd();
    }

    /// <summary>
    /// 解析花括号占位符文本为表达式键。
    /// 花括号内统一按当前节点优先匹配：先 This（按 Name，支持带点嵌套名），没有再回退前序（按“组名.名称”）。
    /// 集合索引引用（含方括号，如 组名.名称[0]）仍走原有的限定名解析。
    /// </summary>
    private static IInputExpressionKey ParseKey(string text, InputExpressionKeyTypeConverter converter)
    {
        if (string.IsNullOrWhiteSpace(text))
            return (IInputExpressionKey)converter.ConvertFrom(null, CultureInfo.InvariantCulture, text);
        string trimmed = text.Trim();
        if (trimmed.Contains('[') && trimmed.Contains(']'))
            return (IInputExpressionKey)converter.ConvertFrom(null, CultureInfo.InvariantCulture, trimmed);
        return new ThisInputExpressionKey() { Name = trimmed };
    }

    private static bool IsFormatSpecifier(string text)
    {
        if (string.IsNullOrEmpty(text))
            return false;
        // 标准单字符格式，如 F2 / N2 / G / C / P / X / D
        if (text.Length >= 1 && text.Length <= 2 && (char.ToUpperInvariant(text[0]) is 'F' or 'N' or 'G' or 'C' or 'P' or 'E' or 'X' or 'D'))
            return text.Length == 1 || char.IsDigit(text[1]);
        // 自定义数值格式串，如 0.00 / #,##0.00 / 0%
        foreach (char c in text)
        {
            if (!(char.IsDigit(c) || c is '0' or '#' or '.' or ',' or '%' or '_' or ' ' or '+' or '-'))
                return false;
        }
        return true;
    }

    private static string FormatValue(object value, string formatSpec = null)
    {
        if (value == null)
            return string.Empty;
        if (!string.IsNullOrEmpty(formatSpec) && value is IFormattable specified)
            return specified.ToString(formatSpec, CultureInfo.InvariantCulture);
        return value switch
        {
            double d => d.ToString("F2", CultureInfo.InvariantCulture),
            float f => f.ToString("F2", CultureInfo.InvariantCulture),
            string s => s,
            IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
            _ => value.ToString()
        };
    }
}
