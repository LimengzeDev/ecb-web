using System;
using System.Drawing;
using System.Windows.Forms.VisualStyles;

namespace System.Windows.Forms
{
	// Token: 0x0200032D RID: 813
	public sealed class RadioButtonRenderer
	{
		// Token: 0x06003253 RID: 12883 RVA: 0x000027DB File Offset: 0x000009DB
		private RadioButtonRenderer()
		{
		}

		// Token: 0x17000C7B RID: 3195
		// (get) Token: 0x06003254 RID: 12884 RVA: 0x000EA9A1 File Offset: 0x000E8BA1
		// (set) Token: 0x06003255 RID: 12885 RVA: 0x000EA9A8 File Offset: 0x000E8BA8
		public static bool RenderMatchingApplicationState
		{
			get
			{
				return RadioButtonRenderer.renderMatchingApplicationState;
			}
			set
			{
				RadioButtonRenderer.renderMatchingApplicationState = value;
			}
		}

		// Token: 0x17000C7C RID: 3196
		// (get) Token: 0x06003256 RID: 12886 RVA: 0x000EA9B0 File Offset: 0x000E8BB0
		private static bool RenderWithVisualStyles
		{
			get
			{
				return !RadioButtonRenderer.renderMatchingApplicationState || Application.RenderWithVisualStyles;
			}
		}

		// Token: 0x06003257 RID: 12887 RVA: 0x000EA9C0 File Offset: 0x000E8BC0
		public static bool IsBackgroundPartiallyTransparent(RadioButtonState state)
		{
			if (RadioButtonRenderer.RenderWithVisualStyles)
			{
				RadioButtonRenderer.InitializeRenderer((int)state);
				return RadioButtonRenderer.visualStyleRenderer.IsBackgroundPartiallyTransparent();
			}
			return false;
		}

		// Token: 0x06003258 RID: 12888 RVA: 0x000EA9DB File Offset: 0x000E8BDB
		public static void DrawParentBackground(Graphics g, Rectangle bounds, Control childControl)
		{
			if (RadioButtonRenderer.RenderWithVisualStyles)
			{
				RadioButtonRenderer.InitializeRenderer(0);
				RadioButtonRenderer.visualStyleRenderer.DrawParentBackground(g, bounds, childControl);
			}
		}

		// Token: 0x06003259 RID: 12889 RVA: 0x000EA9F7 File Offset: 0x000E8BF7
		public static void DrawRadioButton(Graphics g, Point glyphLocation, RadioButtonState state)
		{
			RadioButtonRenderer.DrawRadioButton(g, glyphLocation, state, IntPtr.Zero);
		}

		// Token: 0x0600325A RID: 12890 RVA: 0x000EAA08 File Offset: 0x000E8C08
		internal static void DrawRadioButton(Graphics g, Point glyphLocation, RadioButtonState state, IntPtr hWnd)
		{
			Rectangle rectangle = new Rectangle(glyphLocation, RadioButtonRenderer.GetGlyphSize(g, state, hWnd));
			if (RadioButtonRenderer.RenderWithVisualStyles)
			{
				RadioButtonRenderer.InitializeRenderer((int)state);
				RadioButtonRenderer.visualStyleRenderer.DrawBackground(g, rectangle, hWnd);
				return;
			}
			ControlPaint.DrawRadioButton(g, rectangle, RadioButtonRenderer.ConvertToButtonState(state));
		}

		// Token: 0x0600325B RID: 12891 RVA: 0x000EAA4D File Offset: 0x000E8C4D
		public static void DrawRadioButton(Graphics g, Point glyphLocation, Rectangle textBounds, string radioButtonText, Font font, bool focused, RadioButtonState state)
		{
			RadioButtonRenderer.DrawRadioButton(g, glyphLocation, textBounds, radioButtonText, font, TextFormatFlags.HorizontalCenter | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter, focused, state);
		}

		// Token: 0x0600325C RID: 12892 RVA: 0x000EAA60 File Offset: 0x000E8C60
		public static void DrawRadioButton(Graphics g, Point glyphLocation, Rectangle textBounds, string radioButtonText, Font font, TextFormatFlags flags, bool focused, RadioButtonState state)
		{
			RadioButtonRenderer.DrawRadioButton(g, glyphLocation, textBounds, radioButtonText, font, flags, focused, state, IntPtr.Zero);
		}

		// Token: 0x0600325D RID: 12893 RVA: 0x000EAA84 File Offset: 0x000E8C84
		internal static void DrawRadioButton(Graphics g, Point glyphLocation, Rectangle textBounds, string radioButtonText, Font font, TextFormatFlags flags, bool focused, RadioButtonState state, IntPtr hWnd)
		{
			Rectangle rectangle = new Rectangle(glyphLocation, RadioButtonRenderer.GetGlyphSize(g, state, hWnd));
			Color foreColor;
			if (RadioButtonRenderer.RenderWithVisualStyles)
			{
				RadioButtonRenderer.InitializeRenderer((int)state);
				RadioButtonRenderer.visualStyleRenderer.DrawBackground(g, rectangle);
				foreColor = RadioButtonRenderer.visualStyleRenderer.GetColor(ColorProperty.TextColor);
			}
			else
			{
				ControlPaint.DrawRadioButton(g, rectangle, RadioButtonRenderer.ConvertToButtonState(state));
				foreColor = SystemColors.ControlText;
			}
			TextRenderer.DrawText(g, radioButtonText, font, textBounds, foreColor, flags);
			if (focused)
			{
				ControlPaint.DrawFocusRectangle(g, textBounds);
			}
		}

		// Token: 0x0600325E RID: 12894 RVA: 0x000EAAFC File Offset: 0x000E8CFC
		public static void DrawRadioButton(Graphics g, Point glyphLocation, Rectangle textBounds, string radioButtonText, Font font, Image image, Rectangle imageBounds, bool focused, RadioButtonState state)
		{
			RadioButtonRenderer.DrawRadioButton(g, glyphLocation, textBounds, radioButtonText, font, TextFormatFlags.HorizontalCenter | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter, image, imageBounds, focused, state);
		}

		// Token: 0x0600325F RID: 12895 RVA: 0x000EAB20 File Offset: 0x000E8D20
		public static void DrawRadioButton(Graphics g, Point glyphLocation, Rectangle textBounds, string radioButtonText, Font font, TextFormatFlags flags, Image image, Rectangle imageBounds, bool focused, RadioButtonState state)
		{
			RadioButtonRenderer.DrawRadioButton(g, glyphLocation, textBounds, radioButtonText, font, flags, image, imageBounds, focused, state, IntPtr.Zero);
		}

		// Token: 0x06003260 RID: 12896 RVA: 0x000EAB48 File Offset: 0x000E8D48
		internal static void DrawRadioButton(Graphics g, Point glyphLocation, Rectangle textBounds, string radioButtonText, Font font, TextFormatFlags flags, Image image, Rectangle imageBounds, bool focused, RadioButtonState state, IntPtr hWnd)
		{
			Rectangle rectangle = new Rectangle(glyphLocation, RadioButtonRenderer.GetGlyphSize(g, state, hWnd));
			Color foreColor;
			if (RadioButtonRenderer.RenderWithVisualStyles)
			{
				RadioButtonRenderer.InitializeRenderer((int)state);
				RadioButtonRenderer.visualStyleRenderer.DrawImage(g, imageBounds, image);
				RadioButtonRenderer.visualStyleRenderer.DrawBackground(g, rectangle);
				foreColor = RadioButtonRenderer.visualStyleRenderer.GetColor(ColorProperty.TextColor);
			}
			else
			{
				g.DrawImage(image, imageBounds);
				ControlPaint.DrawRadioButton(g, rectangle, RadioButtonRenderer.ConvertToButtonState(state));
				foreColor = SystemColors.ControlText;
			}
			TextRenderer.DrawText(g, radioButtonText, font, textBounds, foreColor, flags);
			if (focused)
			{
				ControlPaint.DrawFocusRectangle(g, textBounds);
			}
		}

		// Token: 0x06003261 RID: 12897 RVA: 0x000EABD8 File Offset: 0x000E8DD8
		public static Size GetGlyphSize(Graphics g, RadioButtonState state)
		{
			return RadioButtonRenderer.GetGlyphSize(g, state, IntPtr.Zero);
		}

		// Token: 0x06003262 RID: 12898 RVA: 0x000EABE6 File Offset: 0x000E8DE6
		internal static Size GetGlyphSize(Graphics g, RadioButtonState state, IntPtr hWnd)
		{
			if (RadioButtonRenderer.RenderWithVisualStyles)
			{
				RadioButtonRenderer.InitializeRenderer((int)state);
				return RadioButtonRenderer.visualStyleRenderer.GetPartSize(g, ThemeSizeType.Draw, hWnd);
			}
			return new Size(13, 13);
		}

		// Token: 0x06003263 RID: 12899 RVA: 0x000EAC0C File Offset: 0x000E8E0C
		internal static ButtonState ConvertToButtonState(RadioButtonState state)
		{
			switch (state)
			{
			case RadioButtonState.UncheckedPressed:
				return ButtonState.Pushed;
			case RadioButtonState.UncheckedDisabled:
				return ButtonState.Inactive;
			case RadioButtonState.CheckedNormal:
			case RadioButtonState.CheckedHot:
				return ButtonState.Checked;
			case RadioButtonState.CheckedPressed:
				return ButtonState.Checked | ButtonState.Pushed;
			case RadioButtonState.CheckedDisabled:
				return ButtonState.Checked | ButtonState.Inactive;
			default:
				return ButtonState.Normal;
			}
		}

		// Token: 0x06003264 RID: 12900 RVA: 0x000EAC5C File Offset: 0x000E8E5C
		internal static RadioButtonState ConvertFromButtonState(ButtonState state, bool isHot)
		{
			if ((state & ButtonState.Checked) == ButtonState.Checked)
			{
				if ((state & ButtonState.Pushed) == ButtonState.Pushed)
				{
					return RadioButtonState.CheckedPressed;
				}
				if ((state & ButtonState.Inactive) == ButtonState.Inactive)
				{
					return RadioButtonState.CheckedDisabled;
				}
				if (isHot)
				{
					return RadioButtonState.CheckedHot;
				}
				return RadioButtonState.CheckedNormal;
			}
			else
			{
				if ((state & ButtonState.Pushed) == ButtonState.Pushed)
				{
					return RadioButtonState.UncheckedPressed;
				}
				if ((state & ButtonState.Inactive) == ButtonState.Inactive)
				{
					return RadioButtonState.UncheckedDisabled;
				}
				if (isHot)
				{
					return RadioButtonState.UncheckedHot;
				}
				return RadioButtonState.UncheckedNormal;
			}
		}

		// Token: 0x06003265 RID: 12901 RVA: 0x000EACC4 File Offset: 0x000E8EC4
		private static void InitializeRenderer(int state)
		{
			int part = RadioButtonRenderer.RadioElement.Part;
			if (AccessibilityImprovements.Level2 && SystemInformation.HighContrast && (state == 8 || state == 4) && VisualStyleRenderer.IsCombinationDefined(RadioButtonRenderer.RadioElement.ClassName, VisualStyleElement.Button.RadioButton.HighContrastDisabledPart))
			{
				part = VisualStyleElement.Button.RadioButton.HighContrastDisabledPart;
			}
			if (RadioButtonRenderer.visualStyleRenderer == null)
			{
				RadioButtonRenderer.visualStyleRenderer = new VisualStyleRenderer(RadioButtonRenderer.RadioElement.ClassName, part, state);
				return;
			}
			RadioButtonRenderer.visualStyleRenderer.SetParameters(RadioButtonRenderer.RadioElement.ClassName, part, state);
		}

		// Token: 0x04001E46 RID: 7750
		[ThreadStatic]
		private static VisualStyleRenderer visualStyleRenderer = null;

		// Token: 0x04001E47 RID: 7751
		private static readonly VisualStyleElement RadioElement = VisualStyleElement.Button.RadioButton.UncheckedNormal;

		// Token: 0x04001E48 RID: 7752
		private static bool renderMatchingApplicationState = true;
	}
}
