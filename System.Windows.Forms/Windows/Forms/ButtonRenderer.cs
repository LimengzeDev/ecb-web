using System;
using System.Drawing;
using System.Windows.Forms.VisualStyles;

namespace System.Windows.Forms
{
	// Token: 0x02000135 RID: 309
	public sealed class ButtonRenderer
	{
		// Token: 0x06000977 RID: 2423 RVA: 0x000027DB File Offset: 0x000009DB
		private ButtonRenderer()
		{
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000978 RID: 2424 RVA: 0x0001CA74 File Offset: 0x0001AC74
		// (set) Token: 0x06000979 RID: 2425 RVA: 0x0001CA7B File Offset: 0x0001AC7B
		public static bool RenderMatchingApplicationState
		{
			get
			{
				return ButtonRenderer.renderMatchingApplicationState;
			}
			set
			{
				ButtonRenderer.renderMatchingApplicationState = value;
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x0600097A RID: 2426 RVA: 0x0001CA83 File Offset: 0x0001AC83
		private static bool RenderWithVisualStyles
		{
			get
			{
				return !ButtonRenderer.renderMatchingApplicationState || Application.RenderWithVisualStyles;
			}
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x0001CA93 File Offset: 0x0001AC93
		public static bool IsBackgroundPartiallyTransparent(PushButtonState state)
		{
			if (ButtonRenderer.RenderWithVisualStyles)
			{
				ButtonRenderer.InitializeRenderer((int)state);
				return ButtonRenderer.visualStyleRenderer.IsBackgroundPartiallyTransparent();
			}
			return false;
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x0001CAAE File Offset: 0x0001ACAE
		public static void DrawParentBackground(Graphics g, Rectangle bounds, Control childControl)
		{
			if (ButtonRenderer.RenderWithVisualStyles)
			{
				ButtonRenderer.InitializeRenderer(0);
				ButtonRenderer.visualStyleRenderer.DrawParentBackground(g, bounds, childControl);
			}
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x0001CACA File Offset: 0x0001ACCA
		public static void DrawButton(Graphics g, Rectangle bounds, PushButtonState state)
		{
			if (ButtonRenderer.RenderWithVisualStyles)
			{
				ButtonRenderer.InitializeRenderer((int)state);
				ButtonRenderer.visualStyleRenderer.DrawBackground(g, bounds);
				return;
			}
			ControlPaint.DrawButton(g, bounds, ButtonRenderer.ConvertToButtonState(state));
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x0001CAF4 File Offset: 0x0001ACF4
		internal static void DrawButtonForHandle(Graphics g, Rectangle bounds, bool focused, PushButtonState state, IntPtr handle)
		{
			Rectangle rectangle;
			if (ButtonRenderer.RenderWithVisualStyles)
			{
				ButtonRenderer.InitializeRenderer((int)state);
				ButtonRenderer.visualStyleRenderer.DrawBackground(g, bounds, handle);
				rectangle = ButtonRenderer.visualStyleRenderer.GetBackgroundContentRectangle(g, bounds);
			}
			else
			{
				ControlPaint.DrawButton(g, bounds, ButtonRenderer.ConvertToButtonState(state));
				rectangle = Rectangle.Inflate(bounds, -3, -3);
			}
			if (focused)
			{
				ControlPaint.DrawFocusRectangle(g, rectangle);
			}
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x0001CB4D File Offset: 0x0001AD4D
		public static void DrawButton(Graphics g, Rectangle bounds, bool focused, PushButtonState state)
		{
			ButtonRenderer.DrawButtonForHandle(g, bounds, focused, state, IntPtr.Zero);
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x0001CB5D File Offset: 0x0001AD5D
		public static void DrawButton(Graphics g, Rectangle bounds, string buttonText, Font font, bool focused, PushButtonState state)
		{
			ButtonRenderer.DrawButton(g, bounds, buttonText, font, TextFormatFlags.HorizontalCenter | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter, focused, state);
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x0001CB70 File Offset: 0x0001AD70
		public static void DrawButton(Graphics g, Rectangle bounds, string buttonText, Font font, TextFormatFlags flags, bool focused, PushButtonState state)
		{
			Rectangle rectangle;
			Color foreColor;
			if (ButtonRenderer.RenderWithVisualStyles)
			{
				ButtonRenderer.InitializeRenderer((int)state);
				ButtonRenderer.visualStyleRenderer.DrawBackground(g, bounds);
				rectangle = ButtonRenderer.visualStyleRenderer.GetBackgroundContentRectangle(g, bounds);
				foreColor = ButtonRenderer.visualStyleRenderer.GetColor(ColorProperty.TextColor);
			}
			else
			{
				ControlPaint.DrawButton(g, bounds, ButtonRenderer.ConvertToButtonState(state));
				rectangle = Rectangle.Inflate(bounds, -3, -3);
				foreColor = SystemColors.ControlText;
			}
			TextRenderer.DrawText(g, buttonText, font, rectangle, foreColor, flags);
			if (focused)
			{
				ControlPaint.DrawFocusRectangle(g, rectangle);
			}
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x0001CBEC File Offset: 0x0001ADEC
		public static void DrawButton(Graphics g, Rectangle bounds, Image image, Rectangle imageBounds, bool focused, PushButtonState state)
		{
			Rectangle rectangle;
			if (ButtonRenderer.RenderWithVisualStyles)
			{
				ButtonRenderer.InitializeRenderer((int)state);
				ButtonRenderer.visualStyleRenderer.DrawBackground(g, bounds);
				ButtonRenderer.visualStyleRenderer.DrawImage(g, imageBounds, image);
				rectangle = ButtonRenderer.visualStyleRenderer.GetBackgroundContentRectangle(g, bounds);
			}
			else
			{
				ControlPaint.DrawButton(g, bounds, ButtonRenderer.ConvertToButtonState(state));
				g.DrawImage(image, imageBounds);
				rectangle = Rectangle.Inflate(bounds, -3, -3);
			}
			if (focused)
			{
				ControlPaint.DrawFocusRectangle(g, rectangle);
			}
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x0001CC5C File Offset: 0x0001AE5C
		public static void DrawButton(Graphics g, Rectangle bounds, string buttonText, Font font, Image image, Rectangle imageBounds, bool focused, PushButtonState state)
		{
			ButtonRenderer.DrawButton(g, bounds, buttonText, font, TextFormatFlags.HorizontalCenter | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter, image, imageBounds, focused, state);
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x0001CC7C File Offset: 0x0001AE7C
		public static void DrawButton(Graphics g, Rectangle bounds, string buttonText, Font font, TextFormatFlags flags, Image image, Rectangle imageBounds, bool focused, PushButtonState state)
		{
			Rectangle rectangle;
			Color foreColor;
			if (ButtonRenderer.RenderWithVisualStyles)
			{
				ButtonRenderer.InitializeRenderer((int)state);
				ButtonRenderer.visualStyleRenderer.DrawBackground(g, bounds);
				ButtonRenderer.visualStyleRenderer.DrawImage(g, imageBounds, image);
				rectangle = ButtonRenderer.visualStyleRenderer.GetBackgroundContentRectangle(g, bounds);
				foreColor = ButtonRenderer.visualStyleRenderer.GetColor(ColorProperty.TextColor);
			}
			else
			{
				ControlPaint.DrawButton(g, bounds, ButtonRenderer.ConvertToButtonState(state));
				g.DrawImage(image, imageBounds);
				rectangle = Rectangle.Inflate(bounds, -3, -3);
				foreColor = SystemColors.ControlText;
			}
			TextRenderer.DrawText(g, buttonText, font, rectangle, foreColor, flags);
			if (focused)
			{
				ControlPaint.DrawFocusRectangle(g, rectangle);
			}
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x0001CD11 File Offset: 0x0001AF11
		internal static ButtonState ConvertToButtonState(PushButtonState state)
		{
			if (state == PushButtonState.Pressed)
			{
				return ButtonState.Pushed;
			}
			if (state != PushButtonState.Disabled)
			{
				return ButtonState.Normal;
			}
			return ButtonState.Inactive;
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x0001CD2C File Offset: 0x0001AF2C
		private static void InitializeRenderer(int state)
		{
			if (ButtonRenderer.visualStyleRenderer == null)
			{
				ButtonRenderer.visualStyleRenderer = new VisualStyleRenderer(ButtonRenderer.ButtonElement.ClassName, ButtonRenderer.ButtonElement.Part, state);
				return;
			}
			ButtonRenderer.visualStyleRenderer.SetParameters(ButtonRenderer.ButtonElement.ClassName, ButtonRenderer.ButtonElement.Part, state);
		}

		// Token: 0x04000695 RID: 1685
		[ThreadStatic]
		private static VisualStyleRenderer visualStyleRenderer = null;

		// Token: 0x04000696 RID: 1686
		private static readonly VisualStyleElement ButtonElement = VisualStyleElement.Button.PushButton.Normal;

		// Token: 0x04000697 RID: 1687
		private static bool renderMatchingApplicationState = true;
	}
}
