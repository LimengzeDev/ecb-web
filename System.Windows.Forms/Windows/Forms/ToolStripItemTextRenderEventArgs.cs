using System;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x020003CD RID: 973
	public class ToolStripItemTextRenderEventArgs : ToolStripItemRenderEventArgs
	{
		// Token: 0x0600407B RID: 16507 RVA: 0x00116788 File Offset: 0x00114988
		public ToolStripItemTextRenderEventArgs(Graphics g, ToolStripItem item, string text, Rectangle textRectangle, Color textColor, Font textFont, TextFormatFlags format) : base(g, item)
		{
			this.text = text;
			this.textRectangle = textRectangle;
			this.defaultTextColor = textColor;
			this.textFont = textFont;
			this.textAlignment = item.TextAlign;
			this.textFormat = format;
			this.textDirection = item.TextDirection;
		}

		// Token: 0x0600407C RID: 16508 RVA: 0x00116804 File Offset: 0x00114A04
		public ToolStripItemTextRenderEventArgs(Graphics g, ToolStripItem item, string text, Rectangle textRectangle, Color textColor, Font textFont, ContentAlignment textAlign) : base(g, item)
		{
			this.text = text;
			this.textRectangle = textRectangle;
			this.defaultTextColor = textColor;
			this.textFont = textFont;
			this.textFormat = ToolStripItemInternalLayout.ContentAlignToTextFormat(textAlign, item.RightToLeft == RightToLeft.Yes);
			this.textFormat = (item.ShowKeyboardCues ? this.textFormat : (this.textFormat | TextFormatFlags.HidePrefix));
			this.textDirection = item.TextDirection;
		}

		// Token: 0x17001019 RID: 4121
		// (get) Token: 0x0600407D RID: 16509 RVA: 0x001168A4 File Offset: 0x00114AA4
		// (set) Token: 0x0600407E RID: 16510 RVA: 0x001168AC File Offset: 0x00114AAC
		public string Text
		{
			get
			{
				return this.text;
			}
			set
			{
				this.text = value;
			}
		}

		// Token: 0x1700101A RID: 4122
		// (get) Token: 0x0600407F RID: 16511 RVA: 0x001168B5 File Offset: 0x00114AB5
		// (set) Token: 0x06004080 RID: 16512 RVA: 0x001168CC File Offset: 0x00114ACC
		public Color TextColor
		{
			get
			{
				if (this.textColorChanged)
				{
					return this.textColor;
				}
				return this.DefaultTextColor;
			}
			set
			{
				this.textColor = value;
				this.textColorChanged = true;
			}
		}

		// Token: 0x1700101B RID: 4123
		// (get) Token: 0x06004081 RID: 16513 RVA: 0x001168DC File Offset: 0x00114ADC
		// (set) Token: 0x06004082 RID: 16514 RVA: 0x001168E4 File Offset: 0x00114AE4
		internal Color DefaultTextColor
		{
			get
			{
				return this.defaultTextColor;
			}
			set
			{
				this.defaultTextColor = value;
			}
		}

		// Token: 0x1700101C RID: 4124
		// (get) Token: 0x06004083 RID: 16515 RVA: 0x001168ED File Offset: 0x00114AED
		// (set) Token: 0x06004084 RID: 16516 RVA: 0x001168F5 File Offset: 0x00114AF5
		public Font TextFont
		{
			get
			{
				return this.textFont;
			}
			set
			{
				this.textFont = value;
			}
		}

		// Token: 0x1700101D RID: 4125
		// (get) Token: 0x06004085 RID: 16517 RVA: 0x001168FE File Offset: 0x00114AFE
		// (set) Token: 0x06004086 RID: 16518 RVA: 0x00116906 File Offset: 0x00114B06
		public Rectangle TextRectangle
		{
			get
			{
				return this.textRectangle;
			}
			set
			{
				this.textRectangle = value;
			}
		}

		// Token: 0x1700101E RID: 4126
		// (get) Token: 0x06004087 RID: 16519 RVA: 0x0011690F File Offset: 0x00114B0F
		// (set) Token: 0x06004088 RID: 16520 RVA: 0x00116917 File Offset: 0x00114B17
		public TextFormatFlags TextFormat
		{
			get
			{
				return this.textFormat;
			}
			set
			{
				this.textFormat = value;
			}
		}

		// Token: 0x1700101F RID: 4127
		// (get) Token: 0x06004089 RID: 16521 RVA: 0x00116920 File Offset: 0x00114B20
		// (set) Token: 0x0600408A RID: 16522 RVA: 0x00116928 File Offset: 0x00114B28
		public ToolStripTextDirection TextDirection
		{
			get
			{
				return this.textDirection;
			}
			set
			{
				this.textDirection = value;
			}
		}

		// Token: 0x040024C6 RID: 9414
		private string text;

		// Token: 0x040024C7 RID: 9415
		private Rectangle textRectangle = Rectangle.Empty;

		// Token: 0x040024C8 RID: 9416
		private Color textColor = SystemColors.ControlText;

		// Token: 0x040024C9 RID: 9417
		private Font textFont;

		// Token: 0x040024CA RID: 9418
		private ContentAlignment textAlignment;

		// Token: 0x040024CB RID: 9419
		private ToolStripTextDirection textDirection = ToolStripTextDirection.Horizontal;

		// Token: 0x040024CC RID: 9420
		private TextFormatFlags textFormat;

		// Token: 0x040024CD RID: 9421
		private Color defaultTextColor = SystemColors.ControlText;

		// Token: 0x040024CE RID: 9422
		private bool textColorChanged;
	}
}
