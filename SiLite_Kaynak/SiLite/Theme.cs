using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace SiLite
{
    /// <summary>
    /// Akım Metal colour theme. The forms were designed with neutral dark greys; this
    /// class maps those greys (and the old RoyalBlue accent) to navy shades derived
    /// from the Akım Metal logo blue, at runtime, for every form and control,
    /// including controls added or recoloured later. Status colours (green/red
    /// pass-fail, lime values, warnings) are not in the map and stay as they are.
    /// </summary>
    internal static class Theme
    {
        // Akım Metal logo colours
        public static readonly Color BrandBlue = Color.FromArgb(49, 141, 199);      // #318DC7 "AKIM METAL"
        public static readonly Color BrandBlueDark = Color.FromArgb(40, 104, 168);  // #2868A8 globe "A"
        public static readonly Color BrandBlueDeep = Color.FromArgb(40, 92, 152);   // #285C98 subtitle

        // Surfaces, darkest to lightest. Set from the active palette (see Palettes / LoadPalette).
        public static Color Deep { get; private set; }
        public static Color Well { get; private set; }
        public static Color Base { get; private set; }
        public static Color Sunken { get; private set; }
        public static Color Surface { get; private set; }
        public static Color Raised { get; private set; }
        public static Color RaisedHigh { get; private set; }
        public static Color MutedText { get; private set; }
        public static Color Accent { get; private set; }
        public static Color HoverLight { get; private set; }
        public static Color PressedLight { get; private set; }

        /// <summary>Active palette name (from tema.txt next to the exe; default "lacivert").</summary>
        public static string PaletteName { get; private set; }

        // name -> Deep, Well, Base, Sunken, Surface, Raised, RaisedHigh, MutedText, Accent
        private static readonly Dictionary<string, int[]> Palettes = new Dictionary<string, int[]>(StringComparer.OrdinalIgnoreCase)
        {
            // Navy from the Akım Metal logo blue (the original theme)
            { "lacivert", new[] { 0x081421, 0x0A1827, 0x0C1B2C, 0x0E1F32, 0x112439, 0x19314D, 0x213D5E, 0x8CA6C0, 0x318DC7 } },
            // Exactly the splash screen: neutral graphite #22252b -> #15171b, border #3a3d43, blue accent
            { "grafit", new[] { 0x111317, 0x15171B, 0x1B1E23, 0x181A1F, 0x22252B, 0x2F3238, 0x3A3D43, 0x8A9099, 0x3FA9F5 } },
            // Graphite with a slight blue tint (between splash and navy)
            { "grafit-mavi", new[] { 0x10141A, 0x141920, 0x1A2029, 0x171C24, 0x212833, 0x2D3542, 0x394352, 0x8D99A8, 0x3FA9F5 } },
            // Darker charcoal, higher contrast, bright blue accent
            { "komur", new[] { 0x0C0D0F, 0x0F1012, 0x141518, 0x111215, 0x1A1C1F, 0x282A2E, 0x34373C, 0x8A9099, 0x1D6FB8 } }
        };

        private static Dictionary<int, Color> BackMap;

        private static Dictionary<int, Color> ForeMap;

        static Theme()
        {
            // Varsayılan: grafit-mavi (2026-12-02'de seçildi). tema.txt ile değiştirilebilir:
            // lacivert, grafit, grafit-mavi, komur
            string name = "grafit-mavi";
            try
            {
                string file = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Application.ExecutablePath), "tema.txt");
                if (System.IO.File.Exists(file))
                {
                    string text = System.IO.File.ReadAllText(file).Trim();
                    if (Palettes.ContainsKey(text))
                    {
                        name = text;
                    }
                }
            }
            catch (Exception)
            {
                // unreadable file: default palette
            }
            LoadPalette(name);
        }

        private static void LoadPalette(string name)
        {
            int[] p = Palettes[name];
            PaletteName = name;
            Deep = FromRgb(p[0]);
            Well = FromRgb(p[1]);
            Base = FromRgb(p[2]);
            Sunken = FromRgb(p[3]);
            Surface = FromRgb(p[4]);
            Raised = FromRgb(p[5]);
            RaisedHigh = FromRgb(p[6]);
            MutedText = FromRgb(p[7]);
            Accent = FromRgb(p[8]);
            HoverLight = Color.FromArgb(214, 233, 247);
            PressedLight = Color.FromArgb(176, 212, 238);
            BackMap = new Dictionary<int, Color>
            {
                { Color.FromArgb(20, 20, 20).ToArgb(), Deep },
                { Color.FromArgb(25, 25, 25).ToArgb(), Well },
                { Color.FromArgb(30, 30, 30).ToArgb(), Sunken },
                { Color.FromArgb(30, 30, 38).ToArgb(), Sunken },
                { Color.FromArgb(36, 36, 49).ToArgb(), Base },
                { Color.FromArgb(35, 35, 35).ToArgb(), Surface },
                { Color.FromArgb(36, 36, 36).ToArgb(), Surface },
                { Color.FromArgb(36, 36, 40).ToArgb(), Surface },
                { Color.FromArgb(45, 45, 49).ToArgb(), Raised },
                { Color.FromArgb(36, 45, 49).ToArgb(), Raised },
                { Color.FromArgb(50, 50, 55).ToArgb(), RaisedHigh },
                { Color.FromArgb(60, 60, 60).ToArgb(), RaisedHigh },
                { Color.RoyalBlue.ToArgb(), Accent }
            };
            ForeMap = new Dictionary<int, Color>
            {
                { Color.FromArgb(120, 120, 120).ToArgb(), MutedText },
                { Color.RoyalBlue.ToArgb(), Accent }
            };
        }

        private static Color FromRgb(int rgb)
        {
            return Color.FromArgb((rgb >> 16) & 0xFF, (rgb >> 8) & 0xFF, rgb & 0xFF);
        }

        private static readonly Dictionary<int, Color> ButtonHoverMap = new Dictionary<int, Color>
        {
            { Color.FromArgb(255, 255, 192).ToArgb(), HoverLight },
            { Color.FromArgb(192, 255, 192).ToArgb(), PressedLight }
        };

        private static readonly ConditionalWeakTable<Control, object> Hooked = new ConditionalWeakTable<Control, object>();

        private static readonly object Marker = new object();

        [ThreadStatic]
        private static bool _remapping;

        private static bool _installed;

        /// <summary>Call once at startup, before Application.Run.</summary>
        public static void Install()
        {
            if (_installed)
            {
                return;
            }
            _installed = true;
            Application.Idle += (s, e) => ApplyToOpenForms();
        }

        public static void ApplyToOpenForms()
        {
            try
            {
                foreach (Form form in Application.OpenForms)
                {
                    Apply(form);
                }
            }
            catch (InvalidOperationException)
            {
                // the collection changed while a form was opening; the next Idle picks it up
            }
        }

        /// <summary>Themes a control tree and keeps it themed as it changes.</summary>
        public static void Apply(Control root)
        {
            if (root == null || root.IsDisposed)
            {
                return;
            }
            object dummy;
            if (Hooked.TryGetValue(root, out dummy))
            {
                return;
            }
            ApplyTree(root);
        }

        public static Color Map(Color color)
        {
            Color mapped;
            return BackMap.TryGetValue(color.ToArgb(), out mapped) ? mapped : color;
        }

        private static void ApplyTree(Control control)
        {
            Hook(control);
            foreach (Control child in control.Controls)
            {
                ApplyTree(child);
            }
        }

        private static void Hook(Control control)
        {
            object dummy;
            if (Hooked.TryGetValue(control, out dummy))
            {
                return;
            }
            Hooked.Add(control, Marker);
            Remap(control);
            control.BackColorChanged += OnColorChanged;
            control.ForeColorChanged += OnColorChanged;
            control.ControlAdded += OnControlAdded;
        }

        private static void OnControlAdded(object sender, ControlEventArgs e)
        {
            if (e.Control != null)
            {
                ApplyTree(e.Control);
            }
        }

        private static void OnColorChanged(object sender, EventArgs e)
        {
            if (_remapping)
            {
                return;
            }
            Control control = sender as Control;
            if (control != null)
            {
                Remap(control);
            }
        }

        private static void Remap(Control control)
        {
            _remapping = true;
            try
            {
                Color mapped;
                if (BackMap.TryGetValue(control.BackColor.ToArgb(), out mapped))
                {
                    control.BackColor = mapped;
                }
                if (ForeMap.TryGetValue(control.ForeColor.ToArgb(), out mapped))
                {
                    control.ForeColor = mapped;
                }
                ButtonBase button = control as ButtonBase;
                if (button != null && button.FlatStyle == FlatStyle.Flat)
                {
                    FlatButtonAppearance fa = button.FlatAppearance;
                    if (!fa.MouseOverBackColor.IsEmpty && ButtonHoverMap.TryGetValue(fa.MouseOverBackColor.ToArgb(), out mapped))
                    {
                        fa.MouseOverBackColor = mapped;
                    }
                    if (!fa.MouseDownBackColor.IsEmpty && ButtonHoverMap.TryGetValue(fa.MouseDownBackColor.ToArgb(), out mapped))
                    {
                        fa.MouseDownBackColor = mapped;
                    }
                    if (!fa.BorderColor.IsEmpty && BackMap.TryGetValue(fa.BorderColor.ToArgb(), out mapped))
                    {
                        fa.BorderColor = mapped;
                    }
                }
            }
            catch (Exception)
            {
                // a control that rejects a colour (e.g. transparent not supported) keeps its own
            }
            finally
            {
                _remapping = false;
            }
        }
    }
}
