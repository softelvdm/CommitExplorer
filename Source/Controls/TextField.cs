using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace CommitExplorer.Controls {

    // A text box with a thin border that shows in dark mode as well and takes the accent color with the focus.
    internal partial class TextField : UserControl {

        public TextField() {
            InitializeComponent();
            SetStyle(ControlStyles.ResizeRedraw, true);
        }

        internal TextBox Box => box;

        [Category("Accessibility")]
        [Description("What screen readers call the text box.")]
        [DefaultValue("")]
        public string FieldName {
            get => box.AccessibleName ?? "";
            set => box.AccessibleName = value;
        }

        [Category("Appearance")]
        [Description("What the text box shows while it is empty.")]
        [DefaultValue("")]
        public string PlaceholderText {
            get => box.PlaceholderText;
            set => box.PlaceholderText = value;
        }

        [Category("Behavior")]
        [Description("The text can have several lines.")]
        [DefaultValue(false)]
        public bool Multiline {
            get => box.Multiline;
            set {
                box.Multiline = box.AcceptsReturn = value;
                box.ScrollBars = value ? ScrollBars.Vertical : ScrollBars.None;
                PerformLayout();
            }
        }

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue("")]
        public override string Text {
            get => box == null ? "" : box.Text;
            set => box.Text = value;
        }

        [Browsable(true)]
        [EditorBrowsable(EditorBrowsableState.Always)]
        public new event EventHandler TextChanged {
            add => base.TextChanged += value;
            remove => base.TextChanged -= value;
        }

        private void Box_TextChanged(object sender, EventArgs e) {
            OnTextChanged(e);
        }

        private void Box_KeyDown(object sender, KeyEventArgs e) {
            OnKeyDown(e);
        }

        private void Box_FocusChanged(object sender, EventArgs e) {
            Invalidate();
        }

        private void TextField_Click(object sender, EventArgs e) {
            box.Focus();
        }

        protected override void OnLayout(LayoutEventArgs e) {
            base.OnLayout(e);
            int margin = this.Dip(5);
            if (box.Multiline)
                box.Bounds = new Rectangle(margin, this.Dip(3), Math.Max(0, Width - margin - this.Dip(1)), Math.Max(0, Height - this.Dip(4)));
            else
                box.Bounds = new Rectangle(margin, (Height - box.PreferredHeight) / 2, Math.Max(0, Width - 2 * margin), box.PreferredHeight);
        }

        protected override void OnEnabledChanged(EventArgs e) {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        // A disabled text box has the color of the window around it, but not in dark mode.
        protected override void OnPaintBackground(PaintEventArgs e) {
            e.Graphics.Clear(Enabled || Theme.Dark ? box.BackColor : SystemColors.Control);
            ControlPaint.DrawBorder(e.Graphics, ClientRectangle, box.Focused ? Theme.Accent : Theme.FieldBorder, ButtonBorderStyle.Solid);
        }
    }
}
