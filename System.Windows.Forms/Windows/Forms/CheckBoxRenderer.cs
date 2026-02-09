using System;
using System.Drawing;
using System.Windows.Forms.VisualStyles;

namespace System.Windows.Forms
{
	// Token: 0x0200013C RID: 316
	public sealed class CheckBoxRenderer
	{
		// Token: 0x060009BE RID: 2494 RVA: 0x000027DB File Offset: 0x000009DB
		private CheckBoxRenderer()
		{
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x060009BF RID: 2495 RVA: 0x0001D548 File Offset: 0x0001B748
		// (set) Token: 0x060009C0 RID: 2496 RVA: 0x0001D54F File Offset: 0x0001B74F
		public static bool RenderMatchingApplicationState
		{
			get
			{
				return CheckBoxRenderer.renderMatchingApplicationState;
			}
			set
			{
				CheckBoxRenderer.renderMatchingApplicationState = value;
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x060009C1 RID: 2497 RVA: 0x0001D557 File Offset: 0x0001B757
		private static bool RenderWithVisualStyles
		{
			get
			{
				return !CheckBoxRenderer.renderMatchingApplicationState || Application.RenderWithVisualStyles;
			}
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x0001D567 File Offset: 0x0001B767
		public static bool IsBackgroundPartiallyTransparent(CheckBoxState state)
		{
			if (CheckBoxRenderer.RenderWithVisualStyles)
			{
				CheckBoxRenderer.InitializeRenderer((int)state);
				return CheckBoxRenderer.visualStyleRenderer.IsBackgroundPartiallyTransparent();
			}
			return false;
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x0001D582 File Offset: 0x0001B782
		public static void DrawParentBackground(Graphics g, Rectangle bounds, Control childControl)
		{
			if (CheckBoxRenderer.RenderWithVisualStyles)
			{
				CheckBoxRenderer.InitializeRenderer(0);
				CheckBoxRenderer.visualStyleRenderer.DrawParentBackground(g, bounds, childControl);
			}
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x0001D59E File Offset: 0x0001B79E
		public static void DrawCheckBox(Graphics g, Point glyphLocation, CheckBoxState state)
		{
			CheckBoxRenderer.DrawCheckBox(g, glyphLocation, state, IntPtr.Zero);
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x0001D5B0 File Offset: 0x0001B7B0
		internal static void DrawCheckBox(Graphics g, Point glyphLocation, CheckBoxState state, IntPtr hWnd)
		{
			Rectangle rectangle = new Rectangle(glyphLocation, CheckBoxRenderer.GetGlyphSize(g, state, hWnd));
			if (CheckBoxRenderer.RenderWithVisualStyles)
			{
				CheckBoxRenderer.InitializeRenderer((int)state);
				CheckBoxRenderer.visualStyleRenderer.DrawBackground(g, rectangle, hWnd);
				return;
			}
			if (CheckBoxRenderer.IsMixed(state))
			{
				ControlPaint.DrawMixedCheckBox(g, rectangle, CheckBoxRenderer.ConvertToButtonState(state));
				return;
			}
			ControlPaint.DrawCheckBox(g, rectangle, CheckBoxRenderer.ConvertToButtonState(state));
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x0001D60B File Offset: 0x0001B80B
		public static void DrawCheckBox(Graphics g, Point glyphLocation, Rectangle textBounds, string checkBoxText, Font font, bool focused, CheckBoxState state)
		{
			CheckBoxRenderer.DrawCheckBox(g, glyphLocation, textBounds, checkBoxText, font, TextFormatFlags.HorizontalCenter | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter, focused, state);
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x0001D620 File Offset: 0x0001B820
		public static void DrawCheckBox(Graphics g, Point glyphLocation, Rectangle textBounds, string checkBoxText, Font font, TextFormatFlags flags, bool focused, CheckBoxState state)
		{
			CheckBoxRenderer.DrawCheckBox(g, glyphLocation, textBounds, checkBoxText, font, flags, focused, state, IntPtr.Zero);
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x0001D644 File Offset: 0x0001B844
		internal static void DrawCheckBox(Graphics g, Point glyphLocation, Rectangle textBounds, string checkBoxText, Font font, TextFormatFlags flags, bool focused, CheckBoxState state, IntPtr hWnd)
		{
			Rectangle rectangle = new Rectangle(glyphLocation, CheckBoxRenderer.GetGlyphSize(g, state, hWnd));
			Color foreColor;
			if (CheckBoxRenderer.RenderWithVisualStyles)
			{
				CheckBoxRenderer.InitializeRenderer((int)state);
				CheckBoxRenderer.visualStyleRenderer.DrawBackground(g, rectangle);
				foreColor = CheckBoxRenderer.visualStyleRenderer.GetColor(ColorProperty.TextColor);
			}
			else
			{
				if (CheckBoxRenderer.IsMixed(state))
				{
					ControlPaint.DrawMixedCheckBox(g, rectangle, CheckBoxRenderer.ConvertToButtonState(state));
				}
				else
				{
					ControlPaint.DrawCheckBox(g, rectangle, CheckBoxRenderer.ConvertToButtonState(state));
				}
				foreColor = SystemColors.ControlText;
			}
			TextRenderer.DrawText(g, checkBoxText, font, textBounds, foreColor, flags);
			if (focused)
			{
				ControlPaint.DrawFocusRectangle(g, textBounds);
			}
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x0001D6D4 File Offset: 0x0001B8D4
		public static void DrawCheckBox(Graphics g, Point glyphLocation, Rectangle textBounds, string checkBoxText, Font font, Image image, Rectangle imageBounds, bool focused, CheckBoxState state)
		{
			CheckBoxRenderer.DrawCheckBox(g, glyphLocation, textBounds, checkBoxText, font, TextFormatFlags.HorizontalCenter | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter, image, imageBounds, focused, state);
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x0001D6F8 File Offset: 0x0001B8F8
		public static void DrawCheckBox(Graphics g, Point glyphLocation, Rectangle textBounds, string checkBoxText, Font font, TextFormatFlags flags, Image image, Rectangle imageBounds, bool focused, CheckBoxState state)
		{
			Rectangle rectangle = new Rectangle(glyphLocation, CheckBoxRenderer.GetGlyphSize(g, state));
			Color foreColor;
			if (CheckBoxRenderer.RenderWithVisualStyles)
			{
				CheckBoxRenderer.InitializeRenderer((int)state);
				CheckBoxRenderer.visualStyleRenderer.DrawImage(g, imageBounds, image);
				CheckBoxRenderer.visualStyleRenderer.DrawBackground(g, rectangle);
				foreColor = CheckBoxRenderer.visualStyleRenderer.GetColor(ColorProperty.TextColor);
			}
			else
			{
				g.DrawImage(image, imageBounds);
				if (CheckBoxRenderer.IsMixed(state))
				{
					ControlPaint.DrawMixedCheckBox(g, rectangle, CheckBoxRenderer.ConvertToButtonState(state));
				}
				else
				{
					ControlPaint.DrawCheckBox(g, rectangle, CheckBoxRenderer.ConvertToButtonState(state));
				}
				foreColor = SystemColors.ControlText;
			}
			TextRenderer.DrawText(g, checkBoxText, font, textBounds, foreColor, flags);
			if (focused)
			{
				ControlPaint.DrawFocusRectangle(g, textBounds);
			}
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x0001D79F File Offset: 0x0001B99F
		public static Size GetGlyphSize(Graphics g, CheckBoxState state)
		{
			return CheckBoxRenderer.GetGlyphSize(g, state, IntPtr.Zero);
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x0001D7AD File Offset: 0x0001B9AD
		internal static Size GetGlyphSize(Graphics g, CheckBoxState state, IntPtr hWnd)
		{
			if (CheckBoxRenderer.RenderWithVisualStyles)
			{
				CheckBoxRenderer.InitializeRenderer((int)state);
				return CheckBoxRenderer.visualStyleRenderer.GetPartSize(g, ThemeSizeType.Draw, hWnd);
			}
			return new Size(13, 13);
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x0001D7D4 File Offset: 0x0001B9D4
		internal static ButtonState ConvertToButtonState(CheckBoxState state)
		{
			switch (state)
			{
			case CheckBoxState.UncheckedPressed:
				return ButtonState.Pushed;
			case CheckBoxState.UncheckedDisabled:
				return ButtonState.Inactive;
			case CheckBoxState.CheckedNormal:
			case CheckBoxState.CheckedHot:
				return ButtonState.Checked;
			case CheckBoxState.CheckedPressed:
				return ButtonState.Checked | ButtonState.Pushed;
			case CheckBoxState.CheckedDisabled:
				return ButtonState.Checked | ButtonState.Inactive;
			case CheckBoxState.MixedNormal:
			case CheckBoxState.MixedHot:
				return ButtonState.Checked;
			case CheckBoxState.MixedPressed:
				return ButtonState.Checked | ButtonState.Pushed;
			case CheckBoxState.MixedDisabled:
				return ButtonState.Checked | ButtonState.Inactive;
			default:
				return ButtonState.Normal;
			}
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x0001D844 File Offset: 0x0001BA44
		internal static CheckBoxState ConvertFromButtonState(ButtonState state, bool isMixed, bool isHot)
		{
			if (isMixed)
			{
				if ((state & ButtonState.Pushed) == ButtonState.Pushed)
				{
					return CheckBoxState.MixedPressed;
				}
				if ((state & ButtonState.Inactive) == ButtonState.Inactive)
				{
					return CheckBoxState.MixedDisabled;
				}
				if (isHot)
				{
					return CheckBoxState.MixedHot;
				}
				return CheckBoxState.MixedNormal;
			}
			else if ((state & ButtonState.Checked) == ButtonState.Checked)
			{
				if ((state & ButtonState.Pushed) == ButtonState.Pushed)
				{
					return CheckBoxState.CheckedPressed;
				}
				if ((state & ButtonState.Inactive) == ButtonState.Inactive)
				{
					return CheckBoxState.CheckedDisabled;
				}
				if (isHot)
				{
					return CheckBoxState.CheckedHot;
				}
				return CheckBoxState.CheckedNormal;
			}
			else
			{
				if ((state & ButtonState.Pushed) == ButtonState.Pushed)
				{
					return CheckBoxState.UncheckedPressed;
				}
				if ((state & ButtonState.Inactive) == ButtonState.Inactive)
				{
					return CheckBoxState.UncheckedDisabled;
				}
				if (isHot)
				{
					return CheckBoxState.UncheckedHot;
				}
				return CheckBoxState.UncheckedNormal;
			}
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x0001D8DA File Offset: 0x0001BADA
		private static bool IsMixed(CheckBoxState state)
		{
			return state - CheckBoxState.MixedNormal <= 3;
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x0001D8E6 File Offset: 0x0001BAE6
		private static bool IsDisabled(CheckBoxState state)
		{
			return state == CheckBoxState.UncheckedDisabled || state == CheckBoxState.CheckedDisabled || state == CheckBoxState.MixedDisabled;
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x0001D8F8 File Offset: 0x0001BAF8
		private static void InitializeRenderer(int state)
		{
			int part = CheckBoxRenderer.CheckBoxElement.Part;
			if (AccessibilityImprovements.Level2 && SystemInformation.HighContrast && CheckBoxRenderer.IsDisabled((CheckBoxState)state) && VisualStyleRenderer.IsCombinationDefined(CheckBoxRenderer.CheckBoxElement.ClassName, VisualStyleElement.Button.CheckBox.HighContrastDisabledPart))
			{
				part = VisualStyleElement.Button.CheckBox.HighContrastDisabledPart;
			}
			if (CheckBoxRenderer.visualStyleRenderer == null)
			{
				CheckBoxRenderer.visualStyleRenderer = new VisualStyleRenderer(CheckBoxRenderer.CheckBoxElement.ClassName, part, state);
				return;
			}
			CheckBoxRenderer.visualStyleRenderer.SetParameters(CheckBoxRenderer.CheckBoxElement.ClassName, part, state);
		}

		// Token: 0x040006B9 RID: 1721
		[ThreadStatic]
		private static VisualStyleRenderer visualStyleRenderer = null;

		// Token: 0x040006BA RID: 1722
		private static readonly VisualStyleElement CheckBoxElement = VisualStyleElement.Button.CheckBox.UncheckedNormal;

		// Token: 0x040006BB RID: 1723
		private static bool renderMatchingApplicationState = true;
	}
}
