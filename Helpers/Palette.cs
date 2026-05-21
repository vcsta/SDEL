using System.Drawing;

namespace CSFEnrollmentSystem.Helpers
{
    /// <summary>
    /// Central color and font palette that mirrors the HTML CSS variables exactly.
    /// --maroon:#6B1A2A  --maroon-dark:#4A1019  --maroon-light:#8B2A3E
    /// --gold:#C8961E    --gold-light:#E8B84B    --gold-pale:#FDF3DC
    /// --bg:#F5F4F2      --surface:#FFFFFF       --border:#D8D0C8
    /// --text:#1E1A18    --muted:#6B6460
    /// </summary>
    public static class Palette
    {
        // ── Brand ────────────────────────────────────────────────────────
        public static readonly Color Maroon      = ColorTranslator.FromHtml("#6B1A2A");
        public static readonly Color MaroonDark  = ColorTranslator.FromHtml("#4A1019");
        public static readonly Color MaroonLight = ColorTranslator.FromHtml("#8B2A3E");

        public static readonly Color Gold      = ColorTranslator.FromHtml("#C8961E");
        public static readonly Color GoldLight = ColorTranslator.FromHtml("#E8B84B");
        public static readonly Color GoldPale  = ColorTranslator.FromHtml("#FDF3DC");

        // ── Neutrals ─────────────────────────────────────────────────────
        public static readonly Color Background = ColorTranslator.FromHtml("#F5F4F2");
        public static readonly Color Surface    = Color.White;
        public static readonly Color Border     = ColorTranslator.FromHtml("#D8D0C8");
        public static readonly Color TextPrimary= ColorTranslator.FromHtml("#1E1A18");
        public static readonly Color TextMuted  = ColorTranslator.FromHtml("#6B6460");

        // ── Status ───────────────────────────────────────────────────────
        public static readonly Color Success    = ColorTranslator.FromHtml("#2D6B2D");
        public static readonly Color Info       = ColorTranslator.FromHtml("#1A5A8B");
        public static readonly Color Warning    = ColorTranslator.FromHtml("#92400E");
        public static readonly Color Danger     = ColorTranslator.FromHtml("#991B1B");

        public static readonly Color BadgePendingBg  = ColorTranslator.FromHtml("#FEF3C7");
        public static readonly Color BadgeSuccessBg  = ColorTranslator.FromHtml("#D1FAE5");
        public static readonly Color BadgeDangerBg   = ColorTranslator.FromHtml("#FEE2E2");
        public static readonly Color BadgeInfoBg     = ColorTranslator.FromHtml("#DBEAFE");

        // ── Sidebar ──────────────────────────────────────────────────────
        public static readonly Color SidebarBg          = ColorTranslator.FromHtml("#6B1A2A");
        public static readonly Color SidebarActiveItem  = Color.FromArgb(50, 200, 150, 30);
        public static readonly Color SidebarHoverItem   = Color.FromArgb(20, 255, 255, 255);
        public static readonly Color SidebarText        = Color.FromArgb(190, 255, 255, 255);
        public static readonly Color SidebarActiveText  = ColorTranslator.FromHtml("#E8B84B");

        // ── Fonts ────────────────────────────────────────────────────────
        public static readonly Font FontBase      = new Font("Segoe UI", 9f,  FontStyle.Regular);
        public static readonly Font FontSmall     = new Font("Segoe UI", 8f,  FontStyle.Regular);
        public static readonly Font FontBold      = new Font("Segoe UI", 9f,  FontStyle.Bold);
        public static readonly Font FontTitle     = new Font("Segoe UI", 11f, FontStyle.Bold);
        public static readonly Font FontLarge     = new Font("Segoe UI", 14f, FontStyle.Bold);
        public static readonly Font FontTiny      = new Font("Segoe UI", 7.5f,FontStyle.Regular);
        public static readonly Font FontTinyBold  = new Font("Segoe UI", 7.5f,FontStyle.Bold);
        public static readonly Font FontNav       = new Font("Segoe UI", 8.5f,FontStyle.Regular);
        public static readonly Font FontNavBold   = new Font("Segoe UI", 8.5f,FontStyle.Bold);
    }
}
