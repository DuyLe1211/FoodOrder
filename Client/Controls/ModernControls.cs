using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Client.Controls
{
    public class BufferedTableLayoutPanel : TableLayoutPanel
    {
        public BufferedTableLayoutPanel()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        }

        internal static Color ResolveOpaqueParentColor(Control control)
        {
            var parent = control.Parent;
            while (parent != null)
            {
                if (parent is RoundedPanel rp && rp.CardBackColor.A == 255)
                    return rp.CardBackColor;
                if (parent.BackColor != Color.Transparent && parent.BackColor.A == 255)
                    return parent.BackColor;
                parent = parent.Parent;
            }
            return SystemColors.Control;
        }
    }

    public class RoundedPanel : Panel
    {
        private int _cornerRadius = 14;
        private Color _cardBackColor = Color.White;
        private Color _borderColor = Color.FromArgb(220, 229, 225);
        private float _borderThickness = 1f;
        private bool _drawShadow;
        private Color _shadowColor = Color.FromArgb(18, 15, 46, 46);

        public RoundedPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = _cardBackColor;
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer,
                true);
        }

        [DefaultValue(14)]
        public int CornerRadius
        {
            get => _cornerRadius;
            set { _cornerRadius = Math.Max(0, value); Invalidate(); }
        }

        [DefaultValue(typeof(Color), "White")]
        public virtual Color CardBackColor
        {
            get => _cardBackColor;
            set { _cardBackColor = value; BackColor = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        [DefaultValue(1f)]
        public float BorderThickness
        {
            get => _borderThickness;
            set { _borderThickness = Math.Max(0f, value); Invalidate(); }
        }

        [DefaultValue(false)]
        public bool DrawShadow
        {
            get => _drawShadow;
            set { _drawShadow = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color ShadowColor
        {
            get => _shadowColor;
            set { _shadowColor = value; Invalidate(); }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Handled cleanly inside OnPaint over the double buffer
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            using (var outerBrush = new SolidBrush(BufferedTableLayoutPanel.ResolveOpaqueParentColor(this)))
            {
                e.Graphics.FillRectangle(outerBrush, ClientRectangle);
            }

            float shadowOffset = _drawShadow ? 3f : 0f;
            float inset = _borderThickness > 0f ? Math.Max(0.5f, _borderThickness / 2f) : 0.5f;

            var cardRect = new RectangleF(
                inset,
                inset,
                Math.Max(1f, Width - 2f - inset * 2f),
                Math.Max(1f, Height - 2f - inset * 2f - shadowOffset));

            if (_drawShadow && Height > 6 && Width > 6)
            {
                var shadowRect = new RectangleF(
                    cardRect.X + 1f,
                    cardRect.Y + 2.5f,
                    cardRect.Width,
                    cardRect.Height);

                using var shadowPath = CreateRoundedPath(shadowRect, _cornerRadius);
                using var shadowBrush = new SolidBrush(_shadowColor);
                e.Graphics.FillPath(shadowBrush, shadowPath);
            }

            using var path = CreateRoundedPath(cardRect, _cornerRadius);
            using (var fillBrush = new SolidBrush(_cardBackColor))
            {
                e.Graphics.FillPath(fillBrush, path);
            }

            if (_borderThickness > 0f && _borderColor.A > 0)
            {
                using var pen = new Pen(_borderColor, _borderThickness);
                e.Graphics.DrawPath(pen, path);
            }
        }

        public static GraphicsPath CreateRoundedPath(RectangleF rect, float radius)
        {
            var path = new GraphicsPath();
            float diameter = Math.Min(radius * 2f, Math.Min(rect.Width, rect.Height));
            if (diameter <= 0.5f)
            {
                path.AddRectangle(rect);
                return path;
            }

            var arc = new RectangleF(rect.X, rect.Y, diameter, diameter);
            path.AddArc(arc, 180, 90);

            arc.X = rect.Right - diameter;
            path.AddArc(arc, 270, 90);

            arc.Y = rect.Bottom - diameter;
            path.AddArc(arc, 0, 90);

            arc.X = rect.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }
    }

    public class RoundedButton : Control, IButtonControl
    {
        private int _cornerRadius = 10;
        private bool _pillShape;
        private Color _normalBackColor = Color.FromArgb(44, 24, 16);
        private Color _hoverBackColor = Color.FromArgb(62, 35, 24);
        private Color _pressedBackColor = Color.FromArgb(28, 15, 10);
        private Color _disabledBackColor = Color.FromArgb(221, 213, 202);
        private Color _disabledForeColor = Color.FromArgb(130, 117, 107);
        private Color _gradientEndColor = Color.Empty;
        private Color _hoverGradientEndColor = Color.Empty;
        private Color _borderColor = Color.Transparent;
        private float _borderThickness;
        private bool _isHovered;
        private bool _isPressed;
        private DialogResult _dialogResult = DialogResult.None;
        private AutoSizeMode _autoSizeMode = AutoSizeMode.GrowAndShrink;

        public RoundedButton()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            TabStop = true;
            Cursor = Cursors.Hand;
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.StandardClick |
                ControlStyles.StandardDoubleClick,
                true);
        }

        [Browsable(true)]
        [DefaultValue(false)]
        public override bool AutoSize
        {
            get => base.AutoSize;
            set
            {
                base.AutoSize = value;
                if (value) AdjustSizeIfAutoSize();
            }
        }

        [DefaultValue(AutoSizeMode.GrowAndShrink)]
        public AutoSizeMode AutoSizeMode
        {
            get => _autoSizeMode;
            set
            {
                _autoSizeMode = value;
                SetAutoSizeMode(value);
                AdjustSizeIfAutoSize();
            }
        }

        [DefaultValue(10)]
        public int CornerRadius
        {
            get => _cornerRadius;
            set { _cornerRadius = Math.Max(0, value); Invalidate(); }
        }

        [DefaultValue(false)]
        public bool PillShape
        {
            get => _pillShape;
            set { _pillShape = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color NormalBackColor
        {
            get => _normalBackColor;
            set { _normalBackColor = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color HoverBackColor
        {
            get => _hoverBackColor;
            set { _hoverBackColor = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color PressedBackColor
        {
            get => _pressedBackColor;
            set { _pressedBackColor = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color DisabledBackColor
        {
            get => _disabledBackColor;
            set { _disabledBackColor = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color DisabledForeColor
        {
            get => _disabledForeColor;
            set { _disabledForeColor = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color GradientEndColor
        {
            get => _gradientEndColor;
            set { _gradientEndColor = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color HoverGradientEndColor
        {
            get => _hoverGradientEndColor;
            set { _hoverGradientEndColor = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        [DefaultValue(0f)]
        public float BorderThickness
        {
            get => _borderThickness;
            set { _borderThickness = Math.Max(0f, value); Invalidate(); }
        }

        [DefaultValue(DialogResult.None)]
        public DialogResult DialogResult
        {
            get => _dialogResult;
            set => _dialogResult = value;
        }

        public void NotifyDefault(bool value)
        {
            Invalidate();
        }

        public void PerformClick()
        {
            if (CanSelect && Enabled)
            {
                OnClick(EventArgs.Empty);
            }
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            var textSize = TextRenderer.MeasureText(
                string.IsNullOrEmpty(Text) ? " " : Text,
                Font,
                Size.Empty,
                TextFormatFlags.SingleLine);

            int w = textSize.Width + Padding.Horizontal + 8;
            int h = textSize.Height + Padding.Vertical + 4;
            return new Size(Math.Max(w, MinimumSize.Width), Math.Max(h, MinimumSize.Height));
        }

        private void AdjustSizeIfAutoSize()
        {
            if (!AutoSize) return;
            var pref = GetPreferredSize(Size.Empty);
            if (_autoSizeMode == AutoSizeMode.GrowOnly)
            {
                pref = new Size(Math.Max(Width, pref.Width), Math.Max(Height, pref.Height));
            }
            Size = pref;
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            AdjustSizeIfAutoSize();
            Invalidate();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            AdjustSizeIfAutoSize();
            Invalidate();
        }

        protected override void OnPaddingChanged(EventArgs e)
        {
            base.OnPaddingChanged(e);
            AdjustSizeIfAutoSize();
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _isHovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _isHovered = false;
            _isPressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && Enabled)
            {
                _isPressed = true;
                Focus();
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _isPressed = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (Enabled && (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter))
            {
                e.Handled = true;
                PerformClick();
            }
            base.OnKeyDown(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            _isHovered = false;
            _isPressed = false;
            Cursor = Enabled ? Cursors.Hand : Cursors.Default;
            Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            // Handled cleanly inside OnPaint over the double buffer
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            pevent.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            using (var outerBrush = new SolidBrush(BufferedTableLayoutPanel.ResolveOpaqueParentColor(this)))
            {
                pevent.Graphics.FillRectangle(outerBrush, ClientRectangle);
            }

            float inset = _borderThickness > 0f ? Math.Max(0.5f, _borderThickness / 2f) : 0.5f;
            var rect = new RectangleF(
                inset,
                inset,
                Math.Max(1f, Width - 1f - inset * 2f),
                Math.Max(1f, Height - 1f - inset * 2f));

            float radius = _pillShape ? rect.Height / 2f : _cornerRadius;
            using var path = RoundedPanel.CreateRoundedPath(rect, radius);

            Color fillStart;
            Color fillEnd = Color.Empty;
            if (!Enabled)
            {
                fillStart = _disabledBackColor;
            }
            else if (_isPressed)
            {
                fillStart = _pressedBackColor;
            }
            else if (_isHovered)
            {
                fillStart = _hoverBackColor;
                fillEnd = _hoverGradientEndColor;
            }
            else
            {
                fillStart = _normalBackColor;
                fillEnd = _gradientEndColor;
            }

            if (Enabled && !_isPressed && fillEnd != Color.Empty && rect.Width > 2f)
            {
                using var gradBrush = new LinearGradientBrush(rect, fillStart, fillEnd, LinearGradientMode.Horizontal);
                pevent.Graphics.FillPath(gradBrush, path);
            }
            else
            {
                using var fillBrush = new SolidBrush(fillStart);
                pevent.Graphics.FillPath(fillBrush, path);
            }

            if (_borderThickness > 0f && _borderColor.A > 0)
            {
                using var pen = new Pen(Enabled ? _borderColor : Color.FromArgb(203, 213, 225), _borderThickness);
                pevent.Graphics.DrawPath(pen, path);
            }

            var textRect = new Rectangle(
                Padding.Left,
                Padding.Top,
                Math.Max(0, Width - Padding.Horizontal),
                Math.Max(0, Height - Padding.Vertical));

            TextRenderer.DrawText(
                pevent.Graphics,
                Text,
                Font,
                textRect,
                Enabled ? ForeColor : _disabledForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    public class ModernInputBox : RoundedPanel
    {
        private readonly TextBox _textBox;
        private bool _isPassword;
        private bool _revealed;

        [DefaultValue(false)]
        public bool IsPassword
        {
            get => _isPassword;
            set
            {
                _isPassword = value;
                ApplyMask();
            }
        }

        private void ApplyMask()
        {
            _textBox.PasswordChar = (_isPassword && !_revealed) ? '*' : '\0';
        }
        private Color _defaultBorderColor = Color.FromArgb(221, 213, 202);
        private Color _focusBorderColor = Color.FromArgb(44, 24, 16);

        public ModernInputBox()
        {
            CornerRadius = 10;
            CardBackColor = Color.FromArgb(250, 248, 245);
            BorderColor = _defaultBorderColor;
            BorderThickness = 1.2f;
            Padding = new Padding(12, 8, 12, 8);
            Cursor = Cursors.IBeam;

            _textBox = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = CardBackColor,
                ForeColor = Color.FromArgb(38, 22, 16),
                Font = new Font("Segoe UI", 9.5F),
                Dock = DockStyle.Fill
            };

            _textBox.Enter += (_, _) =>
            {
                CardBackColor = Color.White;
                _textBox.BackColor = Color.White;
                BorderColor = _focusBorderColor;
                BorderThickness = 1.6f;
            };

            _textBox.Leave += (_, _) =>
            {
                CardBackColor = Color.FromArgb(250, 248, 245);
                _textBox.BackColor = CardBackColor;
                BorderColor = _defaultBorderColor;
                BorderThickness = 1.2f;
            };

            _textBox.TextChanged += (s, e) => OnTextChanged(e);

            Click += (_, _) => _textBox.Focus();
            Controls.Add(_textBox);
        }

        public TextBox InnerTextBox => _textBox;

        public override Color CardBackColor
        {
            get => base.CardBackColor;
            set
            {
                base.CardBackColor = value;
                if (_textBox != null) _textBox.BackColor = value;
            }
        }

        [AllowNull]
        public override string Text
        {
            get => _textBox.Text;
            set => _textBox.Text = value ?? string.Empty;
        }

        [DefaultValue("")]
        public string PlaceholderText
        {
            get => _textBox.PlaceholderText;
            set => _textBox.PlaceholderText = value ?? string.Empty;
        }

        [DefaultValue(false)]
        public bool Multiline
        {
            get => _textBox.Multiline;
            set
            {
                _textBox.Multiline = value;
                _textBox.WordWrap = value;
                _textBox.ScrollBars = ScrollBars.None;
            }
        }

        [AllowNull]
        public override Font Font
        {
            get => base.Font;
            set
            {
                base.Font = value;
                if (_textBox != null)
                {
                    _textBox.Font = value;
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color DefaultBorderColor
        {
            get => _defaultBorderColor;
            set
            {
                _defaultBorderColor = value;
                if (!_textBox.Focused) BorderColor = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color FocusBorderColor
        {
            get => _focusBorderColor;
            set
            {
                _focusBorderColor = value;
                if (_textBox.Focused) BorderColor = value;
            }
        }
    }

    public class RoundedPictureBox : PictureBox
    {
        private int _cornerRadius = 10;
        private string _monogram = "MÓN";
        private Color _accentStart = Color.FromArgb(239, 230, 218);
        private Color _accentEnd = Color.FromArgb(226, 211, 192);
        private Color _monogramColor = Color.FromArgb(74, 44, 29);

        public RoundedPictureBox()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            SizeMode = PictureBoxSizeMode.Zoom;
        }

        [DefaultValue(10)]
        public int CornerRadius
        {
            get => _cornerRadius;
            set { _cornerRadius = Math.Max(0, value); Invalidate(); }
        }

        [DefaultValue("MÓN")]
        public string Monogram
        {
            get => _monogram;
            set { _monogram = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color AccentStart
        {
            get => _accentStart;
            set { _accentStart = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color AccentEnd
        {
            get => _accentEnd;
            set { _accentEnd = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color MonogramColor
        {
            get => _monogramColor;
            set { _monogramColor = value; Invalidate(); }
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            // Handled cleanly inside OnPaint over the double buffer
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            pe.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            using (var outerBrush = new SolidBrush(BufferedTableLayoutPanel.ResolveOpaqueParentColor(this)))
            {
                pe.Graphics.FillRectangle(outerBrush, ClientRectangle);
            }

            var rect = new RectangleF(0.5f, 0.5f, Math.Max(1f, Width - 2f), Math.Max(1f, Height - 2f));
            using var path = RoundedPanel.CreateRoundedPath(rect, _cornerRadius);

            if (Image != null)
            {
                var state = pe.Graphics.Save();
                pe.Graphics.SetClip(path);
                pe.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                pe.Graphics.DrawImage(Image, rect);
                pe.Graphics.Restore(state);
            }
            else
            {
                using var gradBrush = new LinearGradientBrush(rect, _accentStart, _accentEnd, LinearGradientMode.ForwardDiagonal);
                pe.Graphics.FillPath(gradBrush, path);

                using var font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
                TextRenderer.DrawText(
                    pe.Graphics,
                    _monogram,
                    font,
                    Rectangle.Round(rect),
                    _monogramColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            using var borderPen = new Pen(Color.FromArgb(224, 216, 206), 1f);
            pe.Graphics.DrawPath(borderPen, path);
        }
    }
}
