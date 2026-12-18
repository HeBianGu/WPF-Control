// Copyright (c) HeBianGu Authors. All Rights Reserved. 
// Author: HeBianGu
// Licensed under the MIT License (the "License")

using H.Extensions.Expressions.Base;
using H.Extensions.Expressions.Keys;

namespace H.Extensions.Expressions.Expressions;

/// <summary>
/// 当前节点自身结果的表达式：ToKey 产出 ThisInputExpressionKey，
/// 使求值集合里本节点结果的 DisplayName 为纯属性名，供 ThisInputExpressionKey 按显示名精确匹配。
/// 保留原表达式的 Value/GroupName/Name，因此“分组.名称”形式的键仍可正常命中并读取值。
/// </summary>
public class ThisInputExpression : InputExpression
{
    public ThisInputExpression()
    {
    }

    public ThisInputExpression(IInputExpression source)
    {
        this.Name = source.Name;
        this.GroupName = source.GroupName;
        this.TargetDataType = source.TargetDataType;
        this.SourceDataType = source.SourceDataType;
        this.Value = source.Value;
        if (source is InputExpression inputExpression)
            this.DisplayValue = inputExpression.DisplayValue;
    }

    public override IThisInputExpressionKey ToKey()
    {
        return new ThisInputExpressionKey()
        {
            GroupName = this.GroupName,
            Name = this.Name,
            DisplayValue = this.DisplayValue ?? this.Value,
        };
    }
}
