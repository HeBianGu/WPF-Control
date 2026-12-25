using System.Windows.Threading;

namespace H.Modules.MCP.Base;

/// <summary>
/// 将 MCP 后台线程的操作调度回 WPF UI 线程。
/// </summary>
public interface IUIDispatcher
{
    Task<T> InvokeAsync<T>(Func<T> action, CancellationToken cancellationToken = default);
}

public sealed class WpfUiDispatcher : IUIDispatcher
{
    private readonly Dispatcher _dispatcher;

    public WpfUiDispatcher(Dispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    public Task<T> InvokeAsync<T>(Func<T> action, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (_dispatcher.CheckAccess())
            return Task.FromResult(action());

        return _dispatcher.InvokeAsync(action, DispatcherPriority.Normal, cancellationToken).Task;
    }
}
