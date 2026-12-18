// Copyright (c) HeBianGu Authors. All Rights Reserved. 
// Author: HeBianGu
// Licensed under the MIT License (the "License")

using H.Extensions.Expressions.Base;
using H.Extensions.Expressions.Expressions;

namespace H.Extensions.Expressions.Keys;

public interface IThisInputExpressionKey : IInputExpressionKey
{

}

/// <summary>
/// 当前节点自身结果的表达式键：GroupName 仅参与下拉分组显示，DisplayName 只暴露属性名（Name）。
/// 这样格式化文本中的纯名称占位符（如 {半径}）按显示文本匹配时只会命中当前节点自身结果，
/// 不会与前序节点的同名结果串值。
/// 纯名称占位符的匹配规则（查找+取值）也统一收敛在本类：按 DisplayName == Name 从表达式集合命中并取值。
/// Equals/GetHashCode 沿用 InputExpressionKey（Name+GroupName），因此不影响按“分组.名称”精确匹配的老逻辑。
/// </summary>
public class ThisInputExpressionKey : InputExpressionKey, IThisInputExpressionKey
{
    public override string DisplayName => this.Name;

    public override IEnumerable<IInputExpression> GetInputExpressions(IEnumerable<IInputExpression> exps)
    {
        if (exps == null || string.IsNullOrEmpty(this.Name))
            return Enumerable.Empty<IInputExpression>();
        // 优先当前节点自身结果：ThisInputExpression 按 Name 精确匹配，Name 支持带点嵌套属性名（如 尺寸.宽）。
        var self = exps.Where(x => x is ThisInputExpression && x.Name == this.Name).ToList();
        if (self.Count > 0)
            return self;
        // 回退前序节点：按“组名.名称”显示名匹配（如 圆查找1.半径）。
        return exps.Where(x => x.ToKey().DisplayName == this.Name);
    }

    public override (bool success, object value) GetInputValue(IEnumerable<IInputExpression> exps, Type hitType = null)
    {
        var match = this.GetInputExpressions(exps).FirstOrDefault();
        if (match == null)
            return (false, default);
        return (true, match.Value);
    }
}
