using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace MapleMacro
{
    /// <summary>
    /// 統一按鈕的停用樣式：停用時改為灰底灰字，恢復可用時換回原本的顏色。
    /// 整個區塊停用時，區塊內的按鈕也會一起套用。
    /// </summary>
    internal static class ButtonStyles
    {
        private static readonly Color DisabledBack = Color.FromArgb(229, 233, 239);
        private static readonly Color DisabledFore = Color.FromArgb(148, 158, 170);
        private static readonly Color DisabledBorder = Color.FromArgb(213, 220, 229);
        private static readonly ConditionalWeakTable<Button, Look> looks = new();

        private sealed class Look
        {
            internal Color Back, Fore, Border, MouseOver, MouseDown;
            // 標題列按鈕停用時只把文字變灰，保留標題列的底色。
            internal bool TextOnly;
        }

        internal static void AttachAll(Control root, params Button[] textOnly)
        {
            foreach (Control control in root.Controls)
            {
                if (control is Button button)
                    Attach(button, System.Array.IndexOf(textOnly, button) >= 0);
                AttachAll(control, textOnly);
            }
        }

        internal static void Attach(Button button, bool textOnly = false)
        {
            if (looks.TryGetValue(button, out _))
                return;

            looks.Add(button, new Look
            {
                Back = button.BackColor,
                Fore = button.ForeColor,
                Border = button.FlatAppearance.BorderColor,
                MouseOver = button.FlatAppearance.MouseOverBackColor,
                MouseDown = button.FlatAppearance.MouseDownBackColor,
                TextOnly = textOnly
            });
            button.EnabledChanged += (sender, args) => Apply((Button)sender);
            Apply(button);
        }

        /// <summary>變更按鈕可用時的顏色，停用時仍套用灰色樣式。</summary>
        internal static void SetEnabledLook(Button button, Color back, Color fore, Color border, Color mouseOver)
        {
            Attach(button);
            var look = looks.GetValue(button, key => new Look());
            look.Back = back;
            look.Fore = fore;
            look.Border = border;
            look.MouseOver = mouseOver;
            Apply(button);
        }

        private static void Apply(Button button)
        {
            if (!looks.TryGetValue(button, out var look))
                return;

            bool enabled = button.Enabled;
            button.ForeColor = enabled ? look.Fore : DisabledFore;
            if (look.TextOnly)
                return;

            button.BackColor = enabled ? look.Back : DisabledBack;
            button.FlatAppearance.BorderColor = enabled ? look.Border : DisabledBorder;
            button.FlatAppearance.MouseOverBackColor = enabled ? look.MouseOver : DisabledBack;
            button.FlatAppearance.MouseDownBackColor = enabled ? look.MouseDown : DisabledBack;
        }
    }
}
