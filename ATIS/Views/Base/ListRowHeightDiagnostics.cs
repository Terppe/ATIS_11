using System.Diagnostics;

namespace ATIS.Views.Base;

internal static class ListRowHeightDiagnostics
{
    [Conditional("DEBUG")]
    internal static void Attach(ListView list, string label)
    {
        list.SelectionChanged += (_, _) =>
        {
            var item = list.SelectedItem;
            if (item == null)
                return;

            list.DispatcherQueue.TryEnqueue(Microsoft.UI.Dispatching.DispatcherQueuePriority.Low, () =>
            {
                if (!ReferenceEquals(list.SelectedItem, item))
                    return;

                if (list.ContainerFromItem(item) is ListViewItem row && row.ActualHeight > 0)
                {
                    Debug.WriteLine($"ATIS Zeilenhöhe [{label}]: Zeile={row.ActualHeight}; Liste={list.ActualHeight}; MaxHeight={list.MaxHeight}; Rand oben/unten={list.BorderThickness.Top}/{list.BorderThickness.Bottom}");
                }
                else
                {
                    Debug.WriteLine($"ATIS Zeilenhöhe [{label}]: Zeile noch nicht messbar; bitte erneut auswählen.");
                }
            });
        };
    }
}
