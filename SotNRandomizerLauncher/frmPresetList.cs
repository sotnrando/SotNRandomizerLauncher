using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Avalonia.Controls.Primitives;

namespace SotNRandomizerLauncher;

internal sealed class ResultsTable : ScrollViewer
{
    private readonly StackPanel rows = new();
    private int[] widths;
    private readonly List<Label[]> cells = new();
    public event Action<int> Sort;
    protected override Type StyleKeyOverride => typeof(ScrollViewer);

    public ResultsTable()
    {
        Content = rows;
        Background = Brushes.White;
        HorizontalScrollBarVisibility = ScrollBarVisibility.Auto;
        VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
    }

    public void SetColumns(string[] headers, int[] sizes)
    {
        widths = sizes;
        var row = new StackPanel { Orientation = Orientation.Horizontal };
        rows.Children.Add(row);
        for (int i = 0; i < headers.Length; i++)
        {
            int index = i;
            var header = new Button { Text = headers[i], Width = sizes[i], Height = 28,
                Background = Sort == null ? Brushes.Gainsboro : Brushes.RoyalBlue,
                Foreground = Sort == null ? Brushes.Black : Brushes.White };
            header.Click += (_, _) => Sort?.Invoke(index);
            row.Children.Add(header);
        }
    }

    public void SetCount(int count)
    {
        while (cells.Count > count)
        {
            rows.Children.RemoveAt(cells.Count);
            cells.RemoveAt(cells.Count - 1);
        }
        while (cells.Count < count)
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal,
                Background = cells.Count % 2 == 0 ? Brushes.White : Layout.Rgb(247, 249, 253) };
            var values = widths.Select(w => new Label { Width = w, Height = 26, AutoEllipsis = true,
                Padding = new Thickness(3, 0), VerticalContentAlignment = VerticalAlignment.Center }).ToArray();
            row.Children.AddRange(values);
            rows.Children.Add(row);
            cells.Add(values);
        }
    }

    public void SetRow(int index, object[] values, IBrush brush)
    {
        for (int i = 0; i < values.Length; i++)
        {
            var cell = cells[index][i];
            cell.Text = values[i]?.ToString() ?? "";
            cell.Foreground = brush;
        }
    }
}

public sealed class frmPresetList : LauncherWindow
{
    public frmPresetList()
    {
        Title = "List of Presets and Categories";
        Width = 919;
        Height = 412;
        CanResize = true;
        var table = new ResultsTable();
        Content = table;
        var path = Path.Combine(LauncherClient.GetConfigValue("RandomizerPath"), "Randomizer", "preset-data.json");
        var presets = JsonConvert.DeserializeObject<List<PresetInfo>>(File.ReadAllText(path));
        var rows = presets.Select(p => new string[] { p.Name, string.Join(", ", p.Author ?? []), p.MetaComplexity,
            p.MetaExtension, p.KnowledgeCheck, p.TimeFrame, p.ModdedLevel, p.CastleType, p.ItemStats, p.TransformEarly,
            p.TransformFocus, p.WinCondition }).ToList();
        string[] headers = ["Name", "Author", "Complexity", "Extension", "Knowledge Required", "Pace", "Mod Level",
            "Castle Type", "Random Stats", "Early Transforms", "Transform Focus", "Win Condition"];
        int last = -1;
        bool ascending = false;
        void Sort(int column)
        {
            ascending = last != column || !ascending;
            last = column;
            var sorted = rows.OrderBy(row => row[column]).ThenBy(row => row[0]);
            int i = 0;
            foreach (var row in ascending ? sorted.AsEnumerable() : sorted.Reverse()) table.SetRow(i++, row, Brushes.Black);
        }
        table.Sort += Sort;
        table.SetColumns(headers, headers.Select((title, i) => Math.Clamp(14 + 7 * Math.Max(title.Length,
            rows.Select(r => r[i]?.Length ?? 0).DefaultIfEmpty().Max()), 80, 650)).ToArray());
        table.SetCount(rows.Count);
        Sort(0);
    }
}
