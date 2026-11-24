// Copyright (c) HeBianGu Authors. All Rights Reserved. 
// Author: HeBianGu 
// Github: https://github.com/HeBianGu/WPF-Control 
// Document: https://hebiangu.github.io/WPF-Control-Docs  
// QQ:908293466 Group:971261058 
// bilibili: https://space.bilibili.com/370266611 
// Licensed under the MIT License (the "License")

using H.Mvvm.Commands;

namespace H.Extensions.Mvvm.ViewModels.Base;


/// <summary>
/// 提供显示相关功能的可绑定基类。
/// </summary>
public abstract class DisplayBindableBase : CommandsBindableBase, IDable, IDisplayBindable
{
    /// <summary>
    /// 初始化 <see cref="DisplayBindableBase"/> 类的新实例。
    /// </summary>
    public DisplayBindableBase()
    {
        Type type = this.GetType();
        //this.Name = type.Name;
        DisplayAttribute display = type.GetCustomAttribute<DisplayAttribute>(true);
        if (display != null)
        {
            this.Name = display.Name ?? this.Name;
            this.GroupName = display.GroupName;
            this.Description = display.Description;
            int? od = display.GetOrder();
            if (od.HasValue)
                this.Order = od.Value;
            this.ShortName = display.ShortName;
            this.Prompt = display.Prompt;
        }
        IDAttribute id = type.GetCustomAttribute<IDAttribute>(true);
        this.ID = id?.ID ?? Guid.NewGuid().ToString();
        IconAttribute icon = type.GetCustomAttribute<IconAttribute>(true);
        this.Icon = icon?.Icon;
        GeometryIconAttribute geometryIcon = type.GetCustomAttribute<GeometryIconAttribute>(true);
        this.GeometryIcon = geometryIcon?.GeometryIcon;
        LoadDefault();
    }

    /// <summary>
    /// 当对象加载完成时调用。
    /// </summary>
    /// <param name="obj">加载完成的对象。</param>
    protected override void Loaded(object obj)
    {
        base.Loaded(obj);
        this.IsLoaded = true;
    }

    private string _id;
    /// <summary>
    /// 获取或设置对象的唯一标识符。
    /// </summary>
    [Browsable(false)]
    public virtual string ID
    {
        get { return _id; }
        set
        {
            _id = value;
            RaisePropertyChanged();
        }
    }

    private string _name;
    /// <summary>
    /// 获取或设置对象的名称。
    /// </summary>
    [Browsable(false)]
    public virtual string Name
    {
        get { return _name; }
        set
        {
            _name = value;
            RaisePropertyChanged();
        }
    }

    [Browsable(false)]
    [JsonIgnore]
    public virtual string Icon { get; set; }

    [JsonIgnore]
    [Browsable(false)]
    public virtual string GeometryIcon { get; set; }

    private string _shortName;

    /// <summary>
    /// 获取或设置对象的简称。
    /// </summary>
    [JsonIgnore]
    [XmlIgnore]
    [Browsable(false)]
    public virtual string ShortName
    {
        get { return _shortName; }
        set
        {
            _shortName = value;
            RaisePropertyChanged();
        }
    }


    private string _Prompt;
    [JsonIgnore]
    [XmlIgnore]
    [Browsable(false)]
    public string Prompt
    {
        get { return _Prompt; }
        set
        {
            _Prompt = value;
            RaisePropertyChanged();
        }
    }


    private string _groupName;
    /// <summary>
    /// 获取或设置对象的分组名称。
    /// </summary>
    [JsonIgnore]
    [XmlIgnore]
    [Browsable(false)]
    public virtual string GroupName
    {
        get { return _groupName; }
        set
        {
            _groupName = value;
            RaisePropertyChanged();
        }
    }

    private string _description;
    /// <summary>
    /// 获取或设置对象的描述。
    /// </summary>
    [JsonIgnore]
    [XmlIgnore]
    [Browsable(false)]
    public virtual string Description
    {
        get { return _description; }
        set
        {
            _description = value;
            RaisePropertyChanged();
        }
    }

    private int _order;
    /// <summary>
    /// 获取或设置对象的顺序。
    /// </summary>
    [JsonIgnore]
    [XmlIgnore]
    [Browsable(false)]
    public virtual int Order
    {
        get { return _order; }
        set
        {
            _order = value;
            RaisePropertyChanged();
        }
    }

    /// <summary>
    /// 获取加载默认值的命令。
    /// </summary>
    [JsonIgnore]
    [XmlIgnore]
    //[Display(Name = "恢复默认")]
    public virtual RelayCommand LoadDefaultCommand => new RelayCommand(x =>
    {
        LoadDefault();
    });

    /// <summary>
    /// 加载默认值。
    /// </summary>
    public virtual void LoadDefault()
    {
        this.LoadDefault(this);
    }

    public virtual void LoadDefault(object obj)
    {
        PropertyInfo[] ps = obj.GetType().GetProperties();
        foreach (PropertyInfo p in ps)
        {
            DefaultValueAttribute d = p.GetCustomAttribute<DefaultValueAttribute>();
            if (d == null)
                continue;
            if (typeof(IConvertible).IsAssignableFrom(p.PropertyType))
            {
                object value = Convert.ChangeType(d.Value, p.PropertyType);
                p.SetValue(obj, value);
            }
            else
            {
                p.SetValue(obj, d.Value);
            }
        }
    }
}
