using Avalonia;
using ReactiveUI;

namespace AvaloniaClinet.ViewModels;

public class ViewModelBase : ReactiveObject
{
    public GlobalState GlobalState => GlobalState.Instance;

    /// <summary>
    /// 圆角设置，后续用转换器可能好些
    /// </summary>
    public CornerRadius _borderCornerRadius = new CornerRadius(10, 10, 10, 10);
    public CornerRadius BorderCornerRadius
    {
        get => _borderCornerRadius;
        set => this.RaiseAndSetIfChanged(ref _borderCornerRadius, value);
    }
}
