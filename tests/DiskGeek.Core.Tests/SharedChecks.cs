using System;
using System.Collections.Generic;
using System.IO;
using TechyGeeksHome.Common;

/// <summary>Checks for the files every app shares: the website link labels and the what's new notice.</summary>
internal static class SharedChecks
{
    public static IEnumerable<(string Name, bool Ok)> All()
    {
        const string label = "utm_source=app&utm_medium=referral&utm_campaign=some-app&utm_content=guides";
        yield return ("our page gets the label", SiteLinks.Label("https://techygeekshome.info/a/", "Some App", "guides") == "https://techygeekshome.info/a/?" + label);
        yield return ("the label goes before the #", SiteLinks.Label("https://techygeekshome.info/a/?x=1#n", "Some App", "guides") == "https://techygeekshome.info/a/?x=1&" + label + "#n");
        foreach (var other in new[] { "https://github.com/techygeekshome", "https://nottechygeekshome.info/", "https://techygeekshome.info/?utm_source=x" })
            yield return ("left alone: " + other, SiteLinks.Label(other, "Some App", "guides") == other);

        var root = Path.Combine(Path.GetTempPath(), "whatsnew-" + Guid.NewGuid().ToString("N"));
        string mine = Path.Combine(root, "mine"), old = Path.Combine(root, "old");
        yield return ("a new user is not told what's new", !WhatsNew.JustUpdated("1.1.0", mine, old));
        yield return ("nor the second time", !WhatsNew.JustUpdated("1.1.0", mine, old));
        yield return ("an update is offered", WhatsNew.JustUpdated("1.2.0", mine, old));
        yield return ("only once", !WhatsNew.JustUpdated("1.2.0", mine, old));
        Directory.Delete(mine, true);
        Directory.CreateDirectory(old);
        File.WriteAllText(Path.Combine(old, "settings.json"), "{}");
        yield return ("an update from before this was added is offered", WhatsNew.JustUpdated("1.2.0", mine, old));
        Directory.Delete(root, true);
    }
}
