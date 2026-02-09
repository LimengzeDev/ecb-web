using System;
using System.Drawing;
using System.Windows.Forms.VisualStyles;

namespace System.Windows.Forms
{
	// Token: 0x0200038D RID: 909
	public sealed class TabRenderer
	{
		// Token: 0x06003942 RID: 14658 RVA: 0x000027DB File Offset: 0x000009DB
		private TabRenderer()
		{
		}

		// Token: 0x17000E51 RID: 3665
		// (get) Token: 0x06003943 RID: 14659 RVA: 0x00023CD7 File Offset: 0x00021ED7
		public static bool IsSupported
		{
			get
			{
				return VisualStyleRenderer.IsSupported;
			}
		}

		// Token: 0x06003944 RID: 14660 RVA: 0x000FF117 File Offset: 0x000FD317
		public static void DrawTabItem(Graphics g, Rectangle bounds, TabItemState state)
		{
			TabRenderer.InitializeRenderer(VisualStyleElement.Tab.TabItem.Normal, (int)state);
			TabRenderer.visualStyleRenderer.DrawBackground(g, bounds);
		}

		// Token: 0x06003945 RID: 14661 RVA: 0x000FF130 File Offset: 0x000FD330
		public static void DrawTabItem(Graphics g, Rectangle bounds, bool focused, TabItemState state)
		{
			TabRenderer.InitializeRenderer(VisualStyleElement.Tab.TabItem.Normal, (int)state);
			TabRenderer.visualStyleRenderer.DrawBackground(g, bounds);
			Rectangle rectangle = Rectangle.Inflate(bounds, -3, -3);
			if (focused)
			{
				ControlPaint.DrawFocusRectangle(g, rectangle);
			}
		}

		// Token: 0x06003946 RID: 14662 RVA: 0x000FF169 File Offset: 0x000FD369
		public static void DrawTabItem(Graphics g, Rectangle bounds, string tabItemText, Font font, TabItemState state)
		{
			TabRenderer.DrawTabItem(g, bounds, tabItemText, font, false, state);
		}

		// Token: 0x06003947 RID: 14663 RVA: 0x000FF177 File Offset: 0x000FD377
		public static void DrawTabItem(Graphics g, Rectangle bounds, string tabItemText, Font font, bool focused, TabItemState state)
		{
			TabRenderer.DrawTabItem(g, bounds, tabItemText, font, TextFormatFlags.HorizontalCenter | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter, focused, state);
		}

		// Token: 0x06003948 RID: 14664 RVA: 0x000FF188 File Offset: 0x000FD388
		public static void DrawTabItem(Graphics g, Rectangle bounds, string tabItemText, Font font, TextFormatFlags flags, bool focused, TabItemState state)
		{
			TabRenderer.InitializeRenderer(VisualStyleElement.Tab.TabItem.Normal, (int)state);
			TabRenderer.visualStyleRenderer.DrawBackground(g, bounds);
			Rectangle rectangle = Rectangle.Inflate(bounds, -3, -3);
			Color color = TabRenderer.visualStyleRenderer.GetColor(ColorProperty.TextColor);
			TextRenderer.DrawText(g, tabItemText, font, rectangle, color, flags);
			if (focused)
			{
				ControlPaint.DrawFocusRectangle(g, rectangle);
			}
		}

		// Token: 0x06003949 RID: 14665 RVA: 0x000FF1E0 File Offset: 0x000FD3E0
		public static void DrawTabItem(Graphics g, Rectangle bounds, Image image, Rectangle imageRectangle, bool focused, TabItemState state)
		{
			TabRenderer.InitializeRenderer(VisualStyleElement.Tab.TabItem.Normal, (int)state);
			TabRenderer.visualStyleRenderer.DrawBackground(g, bounds);
			Rectangle rectangle = Rectangle.Inflate(bounds, -3, -3);
			TabRenderer.visualStyleRenderer.DrawImage(g, imageRectangle, image);
			if (focused)
			{
				ControlPaint.DrawFocusRectangle(g, rectangle);
			}
		}

		// Token: 0x0600394A RID: 14666 RVA: 0x000FF228 File Offset: 0x000FD428
		public static void DrawTabItem(Graphics g, Rectangle bounds, string tabItemText, Font font, Image image, Rectangle imageRectangle, bool focused, TabItemState state)
		{
			TabRenderer.DrawTabItem(g, bounds, tabItemText, font, TextFormatFlags.HorizontalCenter | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter, image, imageRectangle, focused, state);
		}

		// Token: 0x0600394B RID: 14667 RVA: 0x000FF248 File Offset: 0x000FD448
		public static void DrawTabItem(Graphics g, Rectangle bounds, string tabItemText, Font font, TextFormatFlags flags, Image image, Rectangle imageRectangle, bool focused, TabItemState state)
		{
			TabRenderer.InitializeRenderer(VisualStyleElement.Tab.TabItem.Normal, (int)state);
			TabRenderer.visualStyleRenderer.DrawBackground(g, bounds);
			Rectangle rectangle = Rectangle.Inflate(bounds, -3, -3);
			TabRenderer.visualStyleRenderer.DrawImage(g, imageRectangle, image);
			Color color = TabRenderer.visualStyleRenderer.GetColor(ColorProperty.TextColor);
			TextRenderer.DrawText(g, tabItemText, font, rectangle, color, flags);
			if (focused)
			{
				ControlPaint.DrawFocusRectangle(g, rectangle);
			}
		}

		// Token: 0x0600394C RID: 14668 RVA: 0x000FF2AE File Offset: 0x000FD4AE
		public static void DrawTabPage(Graphics g, Rectangle bounds)
		{
			TabRenderer.InitializeRenderer(VisualStyleElement.Tab.Pane.Normal, 0);
			TabRenderer.visualStyleRenderer.DrawBackground(g, bounds);
		}

		// Token: 0x0600394D RID: 14669 RVA: 0x000FF2C7 File Offset: 0x000FD4C7
		private static void InitializeRenderer(VisualStyleElement element, int state)
		{
			if (TabRenderer.visualStyleRenderer == null)
			{
				TabRenderer.visualStyleRenderer = new VisualStyleRenderer(element.ClassName, element.Part, state);
				return;
			}
			TabRenderer.visualStyleRenderer.SetParameters(element.ClassName, element.Part, state);
		}

		// Token: 0x04002285 RID: 8837
		[ThreadStatic]
		private static VisualStyleRenderer visualStyleRenderer;
	}
}
