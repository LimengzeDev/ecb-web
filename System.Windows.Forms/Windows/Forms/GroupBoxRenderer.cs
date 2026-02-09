using System;
using System.Drawing;
using System.Windows.Forms.VisualStyles;

namespace System.Windows.Forms
{
	// Token: 0x0200025D RID: 605
	public sealed class GroupBoxRenderer
	{
		// Token: 0x0600249C RID: 9372 RVA: 0x000027DB File Offset: 0x000009DB
		private GroupBoxRenderer()
		{
		}

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x0600249D RID: 9373 RVA: 0x000B1968 File Offset: 0x000AFB68
		// (set) Token: 0x0600249E RID: 9374 RVA: 0x000B196F File Offset: 0x000AFB6F
		public static bool RenderMatchingApplicationState
		{
			get
			{
				return GroupBoxRenderer.renderMatchingApplicationState;
			}
			set
			{
				GroupBoxRenderer.renderMatchingApplicationState = value;
			}
		}

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x0600249F RID: 9375 RVA: 0x000B1977 File Offset: 0x000AFB77
		private static bool RenderWithVisualStyles
		{
			get
			{
				return !GroupBoxRenderer.renderMatchingApplicationState || Application.RenderWithVisualStyles;
			}
		}

		// Token: 0x060024A0 RID: 9376 RVA: 0x000B1987 File Offset: 0x000AFB87
		public static bool IsBackgroundPartiallyTransparent(GroupBoxState state)
		{
			if (GroupBoxRenderer.RenderWithVisualStyles)
			{
				GroupBoxRenderer.InitializeRenderer((int)state);
				return GroupBoxRenderer.visualStyleRenderer.IsBackgroundPartiallyTransparent();
			}
			return false;
		}

		// Token: 0x060024A1 RID: 9377 RVA: 0x000B19A2 File Offset: 0x000AFBA2
		public static void DrawParentBackground(Graphics g, Rectangle bounds, Control childControl)
		{
			if (GroupBoxRenderer.RenderWithVisualStyles)
			{
				GroupBoxRenderer.InitializeRenderer(0);
				GroupBoxRenderer.visualStyleRenderer.DrawParentBackground(g, bounds, childControl);
			}
		}

		// Token: 0x060024A2 RID: 9378 RVA: 0x000B19BE File Offset: 0x000AFBBE
		public static void DrawGroupBox(Graphics g, Rectangle bounds, GroupBoxState state)
		{
			if (GroupBoxRenderer.RenderWithVisualStyles)
			{
				GroupBoxRenderer.DrawThemedGroupBoxNoText(g, bounds, state);
				return;
			}
			GroupBoxRenderer.DrawUnthemedGroupBoxNoText(g, bounds, state);
		}

		// Token: 0x060024A3 RID: 9379 RVA: 0x000B19D8 File Offset: 0x000AFBD8
		public static void DrawGroupBox(Graphics g, Rectangle bounds, string groupBoxText, Font font, GroupBoxState state)
		{
			GroupBoxRenderer.DrawGroupBox(g, bounds, groupBoxText, font, TextFormatFlags.Default, state);
		}

		// Token: 0x060024A4 RID: 9380 RVA: 0x000B19E6 File Offset: 0x000AFBE6
		public static void DrawGroupBox(Graphics g, Rectangle bounds, string groupBoxText, Font font, Color textColor, GroupBoxState state)
		{
			GroupBoxRenderer.DrawGroupBox(g, bounds, groupBoxText, font, textColor, TextFormatFlags.Default, state);
		}

		// Token: 0x060024A5 RID: 9381 RVA: 0x000B19F6 File Offset: 0x000AFBF6
		public static void DrawGroupBox(Graphics g, Rectangle bounds, string groupBoxText, Font font, TextFormatFlags flags, GroupBoxState state)
		{
			if (GroupBoxRenderer.RenderWithVisualStyles)
			{
				GroupBoxRenderer.DrawThemedGroupBoxWithText(g, bounds, groupBoxText, font, GroupBoxRenderer.DefaultTextColor(state), flags, state);
				return;
			}
			GroupBoxRenderer.DrawUnthemedGroupBoxWithText(g, bounds, groupBoxText, font, GroupBoxRenderer.DefaultTextColor(state), flags, state);
		}

		// Token: 0x060024A6 RID: 9382 RVA: 0x000B1A28 File Offset: 0x000AFC28
		public static void DrawGroupBox(Graphics g, Rectangle bounds, string groupBoxText, Font font, Color textColor, TextFormatFlags flags, GroupBoxState state)
		{
			if (GroupBoxRenderer.RenderWithVisualStyles)
			{
				GroupBoxRenderer.DrawThemedGroupBoxWithText(g, bounds, groupBoxText, font, textColor, flags, state);
				return;
			}
			GroupBoxRenderer.DrawUnthemedGroupBoxWithText(g, bounds, groupBoxText, font, textColor, flags, state);
		}

		// Token: 0x060024A7 RID: 9383 RVA: 0x000B1A50 File Offset: 0x000AFC50
		private static void DrawThemedGroupBoxNoText(Graphics g, Rectangle bounds, GroupBoxState state)
		{
			GroupBoxRenderer.InitializeRenderer((int)state);
			GroupBoxRenderer.visualStyleRenderer.DrawBackground(g, bounds);
		}

		// Token: 0x060024A8 RID: 9384 RVA: 0x000B1A64 File Offset: 0x000AFC64
		private static void DrawThemedGroupBoxWithText(Graphics g, Rectangle bounds, string groupBoxText, Font font, Color textColor, TextFormatFlags flags, GroupBoxState state)
		{
			GroupBoxRenderer.InitializeRenderer((int)state);
			Rectangle bounds2 = bounds;
			bounds2.Width -= 14;
			Size size = TextRenderer.MeasureText(g, groupBoxText, font, new Size(bounds2.Width, bounds2.Height), flags);
			bounds2.Width = size.Width;
			bounds2.Height = size.Height;
			if ((flags & TextFormatFlags.Right) == TextFormatFlags.Right)
			{
				bounds2.X = bounds.Right - bounds2.Width - 7 + 1;
			}
			else
			{
				bounds2.X += 6;
			}
			TextRenderer.DrawText(g, groupBoxText, font, bounds2, textColor, flags);
			Rectangle rectangle = bounds;
			rectangle.Y += font.Height / 2;
			rectangle.Height -= font.Height / 2;
			Rectangle clipRectangle = rectangle;
			Rectangle clipRectangle2 = rectangle;
			Rectangle clipRectangle3 = rectangle;
			clipRectangle.Width = 7;
			clipRectangle2.Width = Math.Max(0, bounds2.Width - 3);
			if ((flags & TextFormatFlags.Right) == TextFormatFlags.Right)
			{
				clipRectangle.X = rectangle.Right - 7;
				clipRectangle2.X = clipRectangle.Left - clipRectangle2.Width;
				clipRectangle3.Width = clipRectangle2.X - rectangle.X;
			}
			else
			{
				clipRectangle2.X = clipRectangle.Right;
				clipRectangle3.X = clipRectangle2.Right;
				clipRectangle3.Width = rectangle.Right - clipRectangle3.X;
			}
			clipRectangle2.Y = bounds2.Bottom;
			clipRectangle2.Height -= bounds2.Bottom - rectangle.Top;
			GroupBoxRenderer.visualStyleRenderer.DrawBackground(g, rectangle, clipRectangle);
			GroupBoxRenderer.visualStyleRenderer.DrawBackground(g, rectangle, clipRectangle2);
			GroupBoxRenderer.visualStyleRenderer.DrawBackground(g, rectangle, clipRectangle3);
		}

		// Token: 0x060024A9 RID: 9385 RVA: 0x000B1C24 File Offset: 0x000AFE24
		private static void DrawUnthemedGroupBoxNoText(Graphics g, Rectangle bounds, GroupBoxState state)
		{
			Color control = SystemColors.Control;
			Pen pen = new Pen(ControlPaint.Light(control, 1f));
			Pen pen2 = new Pen(ControlPaint.Dark(control, 0f));
			try
			{
				g.DrawLine(pen, bounds.Left + 1, bounds.Top + 1, bounds.Left + 1, bounds.Height - 1);
				g.DrawLine(pen2, bounds.Left, bounds.Top + 1, bounds.Left, bounds.Height - 2);
				g.DrawLine(pen, bounds.Left, bounds.Height - 1, bounds.Width - 1, bounds.Height - 1);
				g.DrawLine(pen2, bounds.Left, bounds.Height - 2, bounds.Width - 1, bounds.Height - 2);
				g.DrawLine(pen, bounds.Left + 1, bounds.Top + 1, bounds.Width - 1, bounds.Top + 1);
				g.DrawLine(pen2, bounds.Left, bounds.Top, bounds.Width - 2, bounds.Top);
				g.DrawLine(pen, bounds.Width - 1, bounds.Top, bounds.Width - 1, bounds.Height - 1);
				g.DrawLine(pen2, bounds.Width - 2, bounds.Top, bounds.Width - 2, bounds.Height - 2);
			}
			finally
			{
				if (pen != null)
				{
					pen.Dispose();
				}
				if (pen2 != null)
				{
					pen2.Dispose();
				}
			}
		}

		// Token: 0x060024AA RID: 9386 RVA: 0x000B1DD0 File Offset: 0x000AFFD0
		private static void DrawUnthemedGroupBoxWithText(Graphics g, Rectangle bounds, string groupBoxText, Font font, Color textColor, TextFormatFlags flags, GroupBoxState state)
		{
			Rectangle bounds2 = bounds;
			bounds2.Width -= 8;
			Size size = TextRenderer.MeasureText(g, groupBoxText, font, new Size(bounds2.Width, bounds2.Height), flags);
			bounds2.Width = size.Width;
			bounds2.Height = size.Height;
			if ((flags & TextFormatFlags.Right) == TextFormatFlags.Right)
			{
				bounds2.X = bounds.Right - bounds2.Width - 8;
			}
			else
			{
				bounds2.X += 8;
			}
			TextRenderer.DrawText(g, groupBoxText, font, bounds2, textColor, flags);
			if (bounds2.Width > 0)
			{
				bounds2.Inflate(2, 0);
			}
			Pen pen = new Pen(SystemColors.ControlLight);
			Pen pen2 = new Pen(SystemColors.ControlDark);
			int num = bounds.Top + font.Height / 2;
			g.DrawLine(pen, bounds.Left + 1, num, bounds.Left + 1, bounds.Height - 1);
			g.DrawLine(pen2, bounds.Left, num - 1, bounds.Left, bounds.Height - 2);
			g.DrawLine(pen, bounds.Left, bounds.Height - 1, bounds.Width, bounds.Height - 1);
			g.DrawLine(pen2, bounds.Left, bounds.Height - 2, bounds.Width - 1, bounds.Height - 2);
			g.DrawLine(pen, bounds.Left + 1, num, bounds2.X - 2, num);
			g.DrawLine(pen2, bounds.Left, num - 1, bounds2.X - 3, num - 1);
			g.DrawLine(pen, bounds2.X + bounds2.Width + 1, num, bounds.Width - 1, num);
			g.DrawLine(pen2, bounds2.X + bounds2.Width + 2, num - 1, bounds.Width - 2, num - 1);
			g.DrawLine(pen, bounds.Width - 1, num, bounds.Width - 1, bounds.Height - 1);
			g.DrawLine(pen2, bounds.Width - 2, num - 1, bounds.Width - 2, bounds.Height - 2);
			pen.Dispose();
			pen2.Dispose();
		}

		// Token: 0x060024AB RID: 9387 RVA: 0x000B2016 File Offset: 0x000B0216
		private static Color DefaultTextColor(GroupBoxState state)
		{
			if (GroupBoxRenderer.RenderWithVisualStyles)
			{
				GroupBoxRenderer.InitializeRenderer((int)state);
				return GroupBoxRenderer.visualStyleRenderer.GetColor(ColorProperty.TextColor);
			}
			return SystemColors.ControlText;
		}

		// Token: 0x060024AC RID: 9388 RVA: 0x000B203C File Offset: 0x000B023C
		private static void InitializeRenderer(int state)
		{
			int part = GroupBoxRenderer.GroupBoxElement.Part;
			if (AccessibilityImprovements.Level2 && SystemInformation.HighContrast && state == 2 && VisualStyleRenderer.IsCombinationDefined(GroupBoxRenderer.GroupBoxElement.ClassName, VisualStyleElement.Button.GroupBox.HighContrastDisabledPart))
			{
				part = VisualStyleElement.Button.GroupBox.HighContrastDisabledPart;
			}
			if (GroupBoxRenderer.visualStyleRenderer == null)
			{
				GroupBoxRenderer.visualStyleRenderer = new VisualStyleRenderer(GroupBoxRenderer.GroupBoxElement.ClassName, part, state);
				return;
			}
			GroupBoxRenderer.visualStyleRenderer.SetParameters(GroupBoxRenderer.GroupBoxElement.ClassName, part, state);
		}

		// Token: 0x04000FA9 RID: 4009
		[ThreadStatic]
		private static VisualStyleRenderer visualStyleRenderer = null;

		// Token: 0x04000FAA RID: 4010
		private static readonly VisualStyleElement GroupBoxElement = VisualStyleElement.Button.GroupBox.Normal;

		// Token: 0x04000FAB RID: 4011
		private const int textOffset = 8;

		// Token: 0x04000FAC RID: 4012
		private const int boxHeaderWidth = 7;

		// Token: 0x04000FAD RID: 4013
		private static bool renderMatchingApplicationState = true;
	}
}
