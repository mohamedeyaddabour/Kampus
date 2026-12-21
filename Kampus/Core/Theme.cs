using System.Drawing;

namespace Kampus
{
    // One place for every color and font used in the app
    public static class Theme
    {
        public static readonly Color Navy        = Color.FromArgb(15, 23, 42);
        public static readonly Color NavHover    = Color.FromArgb(30, 41, 59);
        public static readonly Color NavText     = Color.FromArgb(203, 213, 225);
        public static readonly Color Primary     = Color.FromArgb(37, 99, 235);
        public static readonly Color PrimaryDark = Color.FromArgb(30, 58, 138);
        public static readonly Color SoftBlue    = Color.FromArgb(239, 246, 255);
        public static readonly Color Background  = Color.FromArgb(241, 245, 249);
        public static readonly Color Surface     = Color.White;
        public static readonly Color Border      = Color.FromArgb(226, 232, 240);
        public static readonly Color TextDark    = Color.FromArgb(15, 23, 42);
        public static readonly Color TextMuted   = Color.FromArgb(100, 116, 139);
        public static readonly Color Success     = Color.FromArgb(22, 163, 74);
        public static readonly Color Amber       = Color.FromArgb(217, 119, 6);
        public static readonly Color Violet      = Color.FromArgb(124, 58, 237);
        public static readonly Color Danger      = Color.FromArgb(220, 38, 38);

        public static readonly Font TitleFont   = new Font("Segoe UI", 22F, FontStyle.Bold);
        public static readonly Font HeadingFont = new Font("Segoe UI", 12F, FontStyle.Bold);
        public static readonly Font BodyFont    = new Font("Segoe UI", 10F);
        public static readonly Font SmallFont   = new Font("Segoe UI", 9F);
    }
}
