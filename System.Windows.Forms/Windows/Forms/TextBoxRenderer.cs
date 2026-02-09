using System;
using System.Drawing;
using System.Windows.Forms.VisualStyles;

namespace System.Windows.Forms
{
	// Token: 0x02000392 RID: 914
	public sealed class TextBoxRenderer
	{
		// Token: 0x06003A0B RID: 14859 RVA: 0x000027DB File Offset: 0x000009DB
		private TextBoxRenderer()
		{
		}

		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x06003A0C RID: 14860 RVA: 0x00023CD7 File Offset: 0x00021ED7
		public static bool IsSupported
		{
			get
			{
				return VisualStyleRenderer.IsSupported;
			}
		}

		// Token: 0x06003A0D RID: 14861 RVA: 0x00101B90 File Offset: 0x000FFD90
		private static void DrawBackground(Graphics g, Rectangle bounds, TextBoxState state)
		{
			TextBoxRenderer.visualStyleRenderer.DrawBackground(g, bounds);
			if (state != TextBoxState.Disabled)
			{
				Color color = TextBoxRenderer.visualStyleRenderer.GetColor(ColorProperty.FillColor);
				if (color != SystemColors.Window)
				{
					Rectangle backgroundContentRectangle = TextBoxRenderer.visualStyleRenderer.GetBackgroundContentRectangle(g, bounds);
					using (SolidBrush solidBrush = new SolidBrush(SystemColors.Window))
					{
						g.FillRectangle(solidBrush, backgroundContentRectangle);
					}
				}
			}
		}

		// Token: 0x06003A0E RID: 14862 RVA: 0x00101C08 File Offset: 0x000FFE08
		public static void DrawTextBox(Graphics g, Rectangle bounds, TextBoxState state)
		{
			TextBoxRenderer.InitializeRenderer((int)state);
			TextBoxRenderer.DrawBackground(g, bounds, state);
		}

		// Token: 0x06003A0F RID: 14863 RVA: 0x00101C18 File Offset: 0x000FFE18
		public static void DrawTextBox(Graphics g, Rectangle bounds, string textBoxText, Font font, TextBoxState state)
		{
			TextBoxRenderer.DrawTextBox(g, bounds, textBoxText, font, TextFormatFlags.TextBoxControl, state);
		}

		// Token: 0x06003A10 RID: 14864 RVA: 0x00101C2A File Offset: 0x000FFE2A
		public static void DrawTextBox(Graphics g, Rectangle bounds, string textBoxText, Font font, Rectangle textBounds, TextBoxState state)
		{
			TextBoxRenderer.DrawTextBox(g, bounds, textBoxText, font, textBounds, TextFormatFlags.TextBoxControl, state);
		}

		// Token: 0x06003A11 RID: 14865 RVA: 0x00101C40 File Offset: 0x000FFE40
		public static void DrawTextBox(Graphics g, Rectangle bounds, string textBoxText, Font font, TextFormatFlags flags, TextBoxState state)
		{
			TextBoxRenderer.InitializeRenderer((int)state);
			Rectangle backgroundContentRectangle = TextBoxRenderer.visualStyleRenderer.GetBackgroundContentRectangle(g, bounds);
			backgroundContentRectangle.Inflate(-2, -2);
			TextBoxRenderer.DrawTextBox(g, bounds, textBoxText, font, backgroundContentRectangle, flags, state);
		}

		// Token: 0x06003A12 RID: 14866 RVA: 0x00101C7C File Offset: 0x000FFE7C
		public static void DrawTextBox(Graphics g, Rectangle bounds, string textBoxText, Font font, Rectangle textBounds, TextFormatFlags flags, TextBoxState state)
		{
			TextBoxRenderer.InitializeRenderer((int)state);
			TextBoxRenderer.DrawBackground(g, bounds, state);
			Color color = TextBoxRenderer.visualStyleRenderer.GetColor(ColorProperty.TextColor);
			TextRenderer.DrawText(g, textBoxText, font, textBounds, color, flags);
		}

		// Token: 0x06003A13 RID: 14867 RVA: 0x00101CB8 File Offset: 0x000FFEB8
		private static void InitializeRenderer(int state)
		{
			if (TextBoxRenderer.visualStyleRenderer == null)
			{
				TextBoxRenderer.visualStyleRenderer = new VisualStyleRenderer(TextBoxRenderer.TextBoxElement.ClassName, TextBoxRenderer.TextBoxElement.Part, state);
				return;
			}
			TextBoxRenderer.visualStyleRenderer.SetParameters(TextBoxRenderer.TextBoxElement.ClassName, TextBoxRenderer.TextBoxElement.Part, state);
		}

		// Token: 0x040022B2 RID: 8882
		[ThreadStatic]
		private static VisualStyleRenderer visualStyleRenderer = null;

		// Token: 0x040022B3 RID: 8883
		private static readonly VisualStyleElement TextBoxElement = VisualStyleElement.TextBox.TextEdit.Normal;
	}
}
