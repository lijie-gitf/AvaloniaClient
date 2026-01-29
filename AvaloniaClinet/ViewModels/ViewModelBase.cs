using Avalonia;
using ReactiveUI;

namespace AvaloniaClinet.ViewModels;

public class ViewModelBase : ReactiveObject
{
    public GlobalState GlobalState => GlobalState.Instance;

 
}
