using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using Avalonia.Controls;

namespace TechyGeeksHome.Common;

/// <summary>
/// The Guides menu and the "See what's new" button. Everything is built in: nothing is fetched,
/// and a page only opens in the browser when it is clicked.
/// </summary>
public static class Extras
{
    /// <summary>Wires the buttons named GuidesButton and WhatsNewButton in <paramref name="root"/>.</summary>
    public static void Attach(Control root, string app, string productUrl, IReadOnlyList<Guide> guides)
    {
        if (root.FindControl<Button>("GuidesButton") is { } guidesButton)
            guidesButton.Flyout = Menu(app, guides);

        if (root.FindControl<Button>("WhatsNewButton") is not { } whatsNew) return;
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var v = (Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly()).GetName().Version;
        whatsNew.IsVisible = v is not null && WhatsNew.JustUpdated(v.ToString(3),
            Path.Combine(local, "TechyGeeksHome", app), Path.Combine(local, app));
        whatsNew.Click += (_, _) => Open(productUrl, app, "whats-new");
    }

    private static MenuFlyout Menu(string app, IReadOnlyList<Guide> guides)
    {
        var menu = new MenuFlyout();
        foreach (var guide in guides) Add(guide.Title, guide.Url);
        menu.Items.Add(new Separator());
        Add("More guides at techygeekshome.info", "https://techygeekshome.info/");
        return menu;

        void Add(string title, string url)
        {
            var item = new MenuItem { Header = title };
            item.Click += (_, _) => Open(url, app, "guides");
            menu.Items.Add(item);
        }
    }

    private static void Open(string url, string app, string place)
    {
        try
        {
            Process.Start(new ProcessStartInfo(SiteLinks.Label(url, app, place)) { UseShellExecute = true });
        }
        catch
        {
            // No default browser. Not worth crashing over.
        }
    }
}
