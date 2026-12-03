using MudBlazor;

namespace LuceneServerNET.Admin.Components.Layout;

/// <summary>Admin theme: neutral grays, one violet accent, dense typography, dark first.</summary>
public static class AdminTheme
{
    public static MudTheme Create()
    {
        const string primary = "#6d5df0", primaryLight = "#8b7ff5";
        var fonts = new[] { "Inter", "Segoe UI Variable Text", "Segoe UI", "system-ui", "sans-serif" };

        return new MudTheme
        {
            PaletteDark = new PaletteDark
            {
                Primary = primaryLight,
                PrimaryContrastText = "#0d0f13",
                Secondary = "#94a3b8",
                Background = "#0e1014",
                BackgroundGray = "#14171c",
                Surface = "#15181e",
                AppbarBackground = "#0e1014",
                AppbarText = "#e6e8eb",
                DrawerBackground = "#0e1014",
                DrawerText = "#b4bcc6",
                DrawerIcon = "#7d8793",
                TextPrimary = "#e6e8eb",
                TextSecondary = "#8b95a1",
                TextDisabled = "#555d68",
                ActionDefault = "#8b95a1",
                LinesDefault = "#23272f",
                LinesInputs = "#2e333c",
                TableLines = "#1e2229",
                TableHover = "#1a1e25",
                Divider = "#23272f",
                OverlayLight = "#0e101480",
                Success = "#22c55e",
                Warning = "#f59e0b",
                Error = "#ef4444",
                Info = "#38bdf8",
            },
            PaletteLight = new PaletteLight
            {
                Primary = primary,
                Secondary = "#64748b",
                Background = "#f6f7f9",
                BackgroundGray = "#eef0f3",
                Surface = "#ffffff",
                AppbarBackground = "#ffffff",
                AppbarText = "#1f2328",
                DrawerBackground = "#f6f7f9",
                DrawerText = "#3d444d",
                TextPrimary = "#1f2328",
                TextSecondary = "#656d76",
                LinesDefault = "#e3e6ea",
                LinesInputs = "#d0d5db",
                TableLines = "#eceef1",
                Divider = "#e3e6ea",
            },
            Typography = new Typography
            {
                Default = new DefaultTypography { FontFamily = fonts, FontSize = ".8125rem", LineHeight = "1.45" },
                H4 = new H4Typography { FontFamily = fonts, FontSize = "1.375rem", FontWeight = "600", LineHeight = "1.3", LetterSpacing = "-.01em" },
                H5 = new H5Typography { FontFamily = fonts, FontSize = "1.125rem", FontWeight = "600" },
                H6 = new H6Typography { FontFamily = fonts, FontSize = ".9375rem", FontWeight = "600", LineHeight = "1.4" },
                Subtitle1 = new Subtitle1Typography { FontFamily = fonts, FontSize = ".875rem", FontWeight = "600" },
                Subtitle2 = new Subtitle2Typography { FontFamily = fonts, FontSize = ".8125rem", FontWeight = "600" },
                Body1 = new Body1Typography { FontFamily = fonts, FontSize = ".875rem" },
                Body2 = new Body2Typography { FontFamily = fonts, FontSize = ".8125rem" },
                Caption = new CaptionTypography { FontFamily = fonts, FontSize = ".75rem" },
                Overline = new OverlineTypography { FontFamily = fonts, FontSize = ".6875rem", FontWeight = "600", LetterSpacing = ".08em" },
                Button = new ButtonTypography { FontFamily = fonts, FontSize = ".8125rem", FontWeight = "500", TextTransform = "none", LetterSpacing = "0" },
            },
            LayoutProperties = new LayoutProperties
            {
                DefaultBorderRadius = "6px",
                AppbarHeight = "48px",
                DrawerWidthLeft = "220px",
                DrawerMiniWidthLeft = "56px",
            },
        };
    }
}
