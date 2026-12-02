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

        // Navy surfaces, darkest to lightest (same hue as the logo blue)
        public static readonly Color Deep = Color.FromArgb(8, 20, 33);
        public static readonly Color Well = Color.FromArgb(10, 24, 39);
        public static readonly Color Base = Color.FromArgb(12, 27, 44);
        public static readonly Color Sunken = Color.FromArgb(14, 31, 50);
        public static readonly Color Surface = Color.FromArgb(17, 36, 57);
        public static readonly Color Raised = Color.FromArgb(25, 49, 77);
        public static readonly Color RaisedHigh = Color.FromArgb(33, 61, 94);
        public static readonly Color MutedText = Color.FromArgb(140, 166, 192);
        public static readonly Color HoverLight = Color.FromArgb(214, 233, 247);
        public static readonly Color PressedLight = Color.FromArgb(176, 212, 238);

        private static readonly Dictionary<int, Color> BackMap = new Dictionary<int, Color>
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
            { Color.RoyalBlue.ToArgb(), BrandBlue }
        };

        private static readonly Dictionary<int, Color> ForeMap = new Dictionary<int, Color>
        {
            { Color.FromArgb(120, 120, 120).ToArgb(), MutedText },
            { Color.RoyalBlue.ToArgb(), BrandBlue }
        };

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
