// Copyright (c) HeBianGu Authors. All Rights Reserved. 
// Author: HeBianGu 
// Github: https://github.com/HeBianGu/WPF-Control 
// Document: https://hebiangu.github.io/WPF-Control-Docs  
// QQ:908293466 Group:971261058 
// bilibili: https://space.bilibili.com/370266611 
// Licensed under the MIT License (the "License")

using H.Extensions.Expressions.Base;
using System.Collections;

namespace H.Extensions.Expressions.Keys;

public class CollectionInputExpressionKey : InputExpressionKey, ICollectionInputExpressionKey
{
    public IInputExpressionKey IndexKey { get; set; }

    public override string DisplayName => $"{this.GroupName}.{this.Name}[{(this.IndexKey is IInputStringExpressionKey primitiveKey ? primitiveKey.Value : this.IndexKey?.DisplayName)}]";

    public override (bool success, object value) GetInputValue(IEnumerable<IInputExpression> exps, Type hitType = null)
    {
        //在[]内的文本解析成int类型的参数表达式，如果没有解析成功，则返回false，[]空值代表索引0
        var r = this.GetInputExpressions(exps).FirstOrDefault();
        if (r == null)
            return (false, default);
        (bool success, int value) indexresult = this.IndexKey == null ? (true, 0) : this.IndexKey.GetInputValue<int>(exps);
        if (!indexresult.success)
            return (false, default);
        int idx = indexresult.value;
        if (idx < 0)
            return (false, default);
        if (r.Value is IList list)
        {
            if (r.Value?.GetType().IsAssignableFrom(hitType) == true)
                return (true, r.Value);
            if (idx >= list.Count)
                return (false, default);
            return (true, list[idx]);
        }
        if (r.Value is IEnumerable objects)
        {
            var ds = objects.Cast<object>();
            if (idx >= ds.Count())
                return (false, default);
            return (true, ds.ElementAt(idx));
        }
        return (false, default);
    }

    public IInputExpression GetInputExpression(IEnumerable<IInputExpression> exps)
    {
        return this.GetInputExpressions(exps).FirstOrDefault();
    }
}


