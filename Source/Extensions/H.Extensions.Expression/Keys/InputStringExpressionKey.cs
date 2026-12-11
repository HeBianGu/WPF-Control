// Copyright (c) HeBianGu Authors. All Rights Reserved. 
// Author: HeBianGu 
// Github: https://github.com/HeBianGu/WPF-Control 
// Document: https://hebiangu.github.io/WPF-Control-Docs  
// QQ:908293466 Group:971261058 
// bilibili: https://space.bilibili.com/370266611 
// Licensed under the MIT License (the "License")

using H.Extensions.Common;
using H.Extensions.Expressions.Base;

namespace H.Extensions.Expressions.Keys;

public class InputStringExpressionKey : InputExpressionKey, IInputStringExpressionKey
{
    public object Value { get; set; }
    public override bool Equals(object obj)
    {
        if (obj is IInputStringExpressionKey expression)
            return this.Value == expression.Value;
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(this.Value);
    }

    public (bool success, T value) TryParse<T>()
    {
        var r = this.Value.TryChangeType(out T result);
        return (r, result);
    }

    public override (bool success, object value) GetInputValue(IEnumerable<IInputExpression> exps, Type hitType = null)
    {
        return (true, this.Value);
    }
}

