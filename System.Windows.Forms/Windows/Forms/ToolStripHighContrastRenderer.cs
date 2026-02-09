using System;
using System.Collections.Specialized;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace System.Windows.Forms
{
	// Token: 0x020003B4 RID: 948
	internal class ToolStripHighContrastRenderer : ToolStripSystemRenderer
	{
		// Token: 0x06003E88 RID: 16008 RVA: 0x001110EF File Offset: 0x0010F2EF
		public ToolStripHighContrastRenderer(bool systemRenderMode)
		{
			this.options[ToolStripHighContrastRenderer.optionsDottedBorder | ToolStripHighContrastRenderer.optionsDottedGrip | ToolStripHighContrastRenderer.optionsFillWhenSelected] = !systemRenderMode;
		}

		// Token: 0x17000F9B RID: 3995
		// (get) Token: 0x06003E89 RID: 16009 RVA: 0x00111117 File Offset: 0x0010F317
		public bool DottedBorder
		{
			get
			{
				return this.options[ToolStripHighContrastRenderer.optionsDottedBorder];
			}
		}

		// Token: 0x17000F9C RID: 3996
		// (get) Token: 0x06003E8A RID: 16010 RVA: 0x00111129 File Offset: 0x0010F329
		public bool DottedGrip
		{
			get
			{
				return this.options[ToolStripHighContrastRenderer.optionsDottedGrip];
			}
		}

		// Token: 0x17000F9D RID: 3997
		// (get) Token: 0x06003E8B RID: 16011 RVA: 0x0011113B File Offset: 0x0010F33B
		public bool FillWhenSelected
		{
			get
			{
				return this.options[ToolStripHighContrastRenderer.optionsFillWhenSelected];
			}
		}

		// Token: 0x17000F9E RID: 3998
		// (get) Token: 0x06003E8C RID: 16012 RVA: 0x0000DE8C File Offset: 0x0000C08C
		internal override ToolStripRenderer RendererOverride
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06003E8D RID: 16013 RVA: 0x0011114D File Offset: 0x0010F34D
		protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
		{
			base.OnRenderArrow(e);
		}

		// Token: 0x06003E8E RID: 16014 RVA: 0x00111158 File Offset: 0x0010F358
		protected override void OnRenderGrip(ToolStripGripRenderEventArgs e)
		{
			if (this.DottedGrip)
			{
				Graphics graphics = e.Graphics;
				Rectangle gripBounds = e.GripBounds;
				ToolStrip toolStrip = e.ToolStrip;
				int num = (toolStrip.Orientation == Orientation.Horizontal) ? gripBounds.Height : gripBounds.Width;
				int num2 = (toolStrip.Orientation == Orientation.Horizontal) ? gripBounds.Width : gripBounds.Height;
				int num3 = (num - 8) / 4;
				if (num3 > 0)
				{
					Rectangle[] array = new Rectangle[num3];
					int num4 = 4;
					int num5 = num2 / 2;
					for (int i = 0; i < num3; i++)
					{
						array[i] = ((toolStrip.Orientation == Orientation.Horizontal) ? new Rectangle(num5, num4, 2, 2) : new Rectangle(num4, num5, 2, 2));
						num4 += 4;
					}
					graphics.FillRectangles(SystemBrushes.ControlLight, array);
					return;
				}
			}
			else
			{
				base.OnRenderGrip(e);
			}
		}

		// Token: 0x06003E8F RID: 16015 RVA: 0x0011122C File Offset: 0x0010F42C
		protected override void OnRenderDropDownButtonBackground(ToolStripItemRenderEventArgs e)
		{
			if (this.FillWhenSelected)
			{
				this.RenderItemInternalFilled(e, false);
				return;
			}
			base.OnRenderDropDownButtonBackground(e);
			if (e.Item.Pressed)
			{
				e.Graphics.DrawRectangle(SystemPens.ButtonHighlight, new Rectangle(0, 0, e.Item.Width - 1, e.Item.Height - 1));
			}
		}

		// Token: 0x06003E90 RID: 16016 RVA: 0x00111290 File Offset: 0x0010F490
		protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
		{
			if (AccessibilityImprovements.Level1)
			{
				Color oldColor = Color.FromArgb(255, 4, 2, 4);
				ColorMap[] array = new ColorMap[]
				{
					new ColorMap()
				};
				array[0].OldColor = oldColor;
				array[0].NewColor = (((e.Item.Selected || e.Item.Pressed) && e.Item.Enabled) ? SystemColors.HighlightText : SystemColors.MenuText);
				ImageAttributes imageAttributes = e.ImageAttributes ?? new ImageAttributes();
				imageAttributes.SetRemapTable(array, ColorAdjustType.Bitmap);
				e.ImageAttributes = imageAttributes;
			}
			base.OnRenderItemCheck(e);
		}

		// Token: 0x06003E91 RID: 16017 RVA: 0x0000704A File Offset: 0x0000524A
		protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
		{
		}

		// Token: 0x06003E92 RID: 16018 RVA: 0x0011132E File Offset: 0x0010F52E
		protected override void OnRenderItemBackground(ToolStripItemRenderEventArgs e)
		{
			base.OnRenderItemBackground(e);
		}

		// Token: 0x06003E93 RID: 16019 RVA: 0x00111338 File Offset: 0x0010F538
		protected override void OnRenderSplitButtonBackground(ToolStripItemRenderEventArgs e)
		{
			ToolStripSplitButton toolStripSplitButton = e.Item as ToolStripSplitButton;
			Rectangle rect = new Rectangle(Point.Empty, e.Item.Size);
			Graphics graphics = e.Graphics;
			if (toolStripSplitButton != null)
			{
				Rectangle dropDownButtonBounds = toolStripSplitButton.DropDownButtonBounds;
				if (toolStripSplitButton.Pressed)
				{
					graphics.DrawRectangle(SystemPens.ButtonHighlight, rect.X, rect.Y, rect.Width - 1, rect.Height - 1);
				}
				else if (toolStripSplitButton.Selected)
				{
					graphics.FillRectangle(SystemBrushes.Highlight, rect);
					graphics.DrawRectangle(SystemPens.ButtonHighlight, rect.X, rect.Y, rect.Width - 1, rect.Height - 1);
					graphics.DrawRectangle(SystemPens.ButtonHighlight, dropDownButtonBounds);
				}
				Color arrowColor = (AccessibilityImprovements.Level2 && toolStripSplitButton.Selected && !toolStripSplitButton.Pressed) ? SystemColors.HighlightText : SystemColors.ControlText;
				base.DrawArrow(new ToolStripArrowRenderEventArgs(graphics, toolStripSplitButton, dropDownButtonBounds, arrowColor, ArrowDirection.Down));
			}
		}

		// Token: 0x06003E94 RID: 16020 RVA: 0x00111433 File Offset: 0x0010F633
		protected override void OnRenderStatusStripSizingGrip(ToolStripRenderEventArgs e)
		{
			base.OnRenderStatusStripSizingGrip(e);
		}

		// Token: 0x06003E95 RID: 16021 RVA: 0x0011143C File Offset: 0x0010F63C
		protected override void OnRenderLabelBackground(ToolStripItemRenderEventArgs e)
		{
			if (this.FillWhenSelected)
			{
				this.RenderItemInternalFilled(e);
				return;
			}
			base.OnRenderLabelBackground(e);
		}

		// Token: 0x06003E96 RID: 16022 RVA: 0x00111458 File Offset: 0x0010F658
		protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
		{
			base.OnRenderMenuItemBackground(e);
			if (!e.Item.IsOnDropDown && e.Item.Pressed)
			{
				e.Graphics.DrawRectangle(SystemPens.ButtonHighlight, 0, 0, e.Item.Width - 1, e.Item.Height - 1);
			}
		}

		// Token: 0x06003E97 RID: 16023 RVA: 0x001114B4 File Offset: 0x0010F6B4
		protected override void OnRenderOverflowButtonBackground(ToolStripItemRenderEventArgs e)
		{
			if (this.FillWhenSelected)
			{
				this.RenderItemInternalFilled(e, false);
				ToolStripItem item = e.Item;
				Graphics graphics = e.Graphics;
				Color arrowColor = item.Enabled ? SystemColors.ControlText : SystemColors.ControlDark;
				base.DrawArrow(new ToolStripArrowRenderEventArgs(graphics, item, new Rectangle(Point.Empty, item.Size), arrowColor, ArrowDirection.Down));
				return;
			}
			base.OnRenderOverflowButtonBackground(e);
		}

		// Token: 0x06003E98 RID: 16024 RVA: 0x0011151C File Offset: 0x0010F71C
		protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
		{
			if (AccessibilityImprovements.Level2 && e.Item.Selected && (!e.Item.Pressed || e.Item is ToolStripButton))
			{
				e.DefaultTextColor = SystemColors.HighlightText;
			}
			else if (e.TextColor != SystemColors.HighlightText && e.TextColor != SystemColors.ControlText)
			{
				if (e.Item.Selected || e.Item.Pressed)
				{
					e.DefaultTextColor = SystemColors.HighlightText;
				}
				else
				{
					e.DefaultTextColor = SystemColors.ControlText;
				}
			}
			if (AccessibilityImprovements.Level1 && typeof(ToolStripButton).IsAssignableFrom(e.Item.GetType()) && ((ToolStripButton)e.Item).DisplayStyle != ToolStripItemDisplayStyle.Image && ((ToolStripButton)e.Item).Checked)
			{
				e.TextColor = SystemColors.HighlightText;
			}
			base.OnRenderItemText(e);
		}

		// Token: 0x06003E99 RID: 16025 RVA: 0x0000704A File Offset: 0x0000524A
		protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
		{
		}

		// Token: 0x06003E9A RID: 16026 RVA: 0x00111614 File Offset: 0x0010F814
		protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
		{
			Rectangle rectangle = new Rectangle(Point.Empty, e.ToolStrip.Size);
			Graphics graphics = e.Graphics;
			if (e.ToolStrip is ToolStripDropDown)
			{
				graphics.DrawRectangle(SystemPens.ButtonHighlight, rectangle.X, rectangle.Y, rectangle.Width - 1, rectangle.Height - 1);
				if (!(e.ToolStrip is ToolStripOverflow))
				{
					graphics.FillRectangle(SystemBrushes.Control, e.ConnectedArea);
					return;
				}
			}
			else if (!(e.ToolStrip is MenuStrip))
			{
				if (e.ToolStrip is StatusStrip)
				{
					graphics.DrawRectangle(SystemPens.ButtonShadow, rectangle.X, rectangle.Y, rectangle.Width - 1, rectangle.Height - 1);
					return;
				}
				this.RenderToolStripBackgroundInternal(e);
			}
		}

		// Token: 0x06003E9B RID: 16027 RVA: 0x001116E4 File Offset: 0x0010F8E4
		private void RenderToolStripBackgroundInternal(ToolStripRenderEventArgs e)
		{
			Rectangle rect = new Rectangle(Point.Empty, e.ToolStrip.Size);
			Graphics graphics = e.Graphics;
			if (this.DottedBorder)
			{
				using (Pen pen = new Pen(SystemColors.ButtonShadow))
				{
					pen.DashStyle = DashStyle.Dot;
					bool flag = (rect.Width & 1) == 1;
					bool flag2 = (rect.Height & 1) == 1;
					int num = 2;
					graphics.DrawLine(pen, rect.X + num, rect.Y, rect.Width - 1, rect.Y);
					graphics.DrawLine(pen, rect.X + num, rect.Height - 1, rect.Width - 1, rect.Height - 1);
					graphics.DrawLine(pen, rect.X, rect.Y + num, rect.X, rect.Height - 1);
					graphics.DrawLine(pen, rect.Width - 1, rect.Y + num, rect.Width - 1, rect.Height - 1);
					graphics.FillRectangle(SystemBrushes.ButtonShadow, new Rectangle(1, 1, 1, 1));
					if (flag)
					{
						graphics.FillRectangle(SystemBrushes.ButtonShadow, new Rectangle(rect.Width - 2, 1, 1, 1));
					}
					if (flag2)
					{
						graphics.FillRectangle(SystemBrushes.ButtonShadow, new Rectangle(1, rect.Height - 2, 1, 1));
					}
					if (flag2 && flag)
					{
						graphics.FillRectangle(SystemBrushes.ButtonShadow, new Rectangle(rect.Width - 2, rect.Height - 2, 1, 1));
					}
					return;
				}
			}
			rect.Width--;
			rect.Height--;
			graphics.DrawRectangle(SystemPens.ButtonShadow, rect);
		}

		// Token: 0x06003E9C RID: 16028 RVA: 0x001118C4 File Offset: 0x0010FAC4
		protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
		{
			Pen buttonShadow = SystemPens.ButtonShadow;
			Graphics graphics = e.Graphics;
			Rectangle rectangle = new Rectangle(Point.Empty, e.Item.Size);
			if (e.Vertical)
			{
				if (rectangle.Height >= 8)
				{
					rectangle.Inflate(0, -4);
				}
				int num = rectangle.Width / 2;
				graphics.DrawLine(buttonShadow, num, rectangle.Top, num, rectangle.Bottom - 1);
				return;
			}
			if (rectangle.Width >= 4)
			{
				rectangle.Inflate(-2, 0);
			}
			int num2 = rectangle.Height / 2;
			graphics.DrawLine(buttonShadow, rectangle.Left, num2, rectangle.Right - 1, num2);
		}

		// Token: 0x06003E9D RID: 16029 RVA: 0x00111970 File Offset: 0x0010FB70
		internal static bool IsHighContrastWhiteOnBlack()
		{
			return SystemColors.Control.ToArgb() == Color.Black.ToArgb();
		}

		// Token: 0x06003E9E RID: 16030 RVA: 0x0011199C File Offset: 0x0010FB9C
		protected override void OnRenderItemImage(ToolStripItemImageRenderEventArgs e)
		{
			Image image = e.Image;
			if (image != null)
			{
				if (Image.GetPixelFormatSize(image.PixelFormat) > 16)
				{
					base.OnRenderItemImage(e);
					return;
				}
				Graphics graphics = e.Graphics;
				ToolStripItem item = e.Item;
				Rectangle imageRectangle = e.ImageRectangle;
				using (ImageAttributes imageAttributes = new ImageAttributes())
				{
					if (ToolStripHighContrastRenderer.IsHighContrastWhiteOnBlack() && (!this.FillWhenSelected || (!e.Item.Pressed && !e.Item.Selected)))
					{
						ColorMap colorMap = new ColorMap();
						ColorMap colorMap2 = new ColorMap();
						ColorMap colorMap3 = new ColorMap();
						colorMap.OldColor = Color.Black;
						colorMap.NewColor = Color.White;
						colorMap2.OldColor = Color.White;
						colorMap2.NewColor = Color.Black;
						colorMap3.OldColor = Color.FromArgb(0, 0, 128);
						colorMap3.NewColor = Color.White;
						imageAttributes.SetRemapTable(new ColorMap[]
						{
							colorMap,
							colorMap2,
							colorMap3
						}, ColorAdjustType.Bitmap);
					}
					if (item.ImageScaling == ToolStripItemImageScaling.None)
					{
						graphics.DrawImage(image, imageRectangle, 0, 0, imageRectangle.Width, imageRectangle.Height, GraphicsUnit.Pixel, imageAttributes);
					}
					else
					{
						graphics.DrawImage(image, imageRectangle, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, imageAttributes);
					}
				}
			}
		}

		// Token: 0x06003E9F RID: 16031 RVA: 0x00111AF8 File Offset: 0x0010FCF8
		protected override void OnRenderButtonBackground(ToolStripItemRenderEventArgs e)
		{
			if (!this.FillWhenSelected)
			{
				base.OnRenderButtonBackground(e);
				return;
			}
			ToolStripButton toolStripButton = e.Item as ToolStripButton;
			if (toolStripButton == null || !toolStripButton.Checked)
			{
				this.RenderItemInternalFilled(e);
				return;
			}
			Graphics graphics = e.Graphics;
			Rectangle rect = new Rectangle(Point.Empty, e.Item.Size);
			if (toolStripButton.CheckState == CheckState.Checked)
			{
				graphics.FillRectangle(SystemBrushes.Highlight, rect);
			}
			if (toolStripButton.Selected && AccessibilityImprovements.Level1)
			{
				graphics.DrawRectangle(SystemPens.Highlight, rect.X, rect.Y, rect.Width - 1, rect.Height - 1);
				return;
			}
			graphics.DrawRectangle(SystemPens.ControlLight, rect.X, rect.Y, rect.Width - 1, rect.Height - 1);
		}

		// Token: 0x06003EA0 RID: 16032 RVA: 0x00111BD6 File Offset: 0x0010FDD6
		private void RenderItemInternalFilled(ToolStripItemRenderEventArgs e)
		{
			this.RenderItemInternalFilled(e, true);
		}

		// Token: 0x06003EA1 RID: 16033 RVA: 0x00111BE0 File Offset: 0x0010FDE0
		private void RenderItemInternalFilled(ToolStripItemRenderEventArgs e, bool pressFill)
		{
			Graphics graphics = e.Graphics;
			Rectangle rect = new Rectangle(Point.Empty, e.Item.Size);
			if (!e.Item.Pressed)
			{
				if (e.Item.Selected)
				{
					graphics.FillRectangle(SystemBrushes.Highlight, rect);
					graphics.DrawRectangle(SystemPens.ControlLight, rect.X, rect.Y, rect.Width - 1, rect.Height - 1);
				}
				return;
			}
			if (pressFill)
			{
				graphics.FillRectangle(SystemBrushes.Highlight, rect);
				return;
			}
			graphics.DrawRectangle(SystemPens.ControlLight, rect.X, rect.Y, rect.Width - 1, rect.Height - 1);
		}

		// Token: 0x04002410 RID: 9232
		private const int GRIP_PADDING = 4;

		// Token: 0x04002411 RID: 9233
		private BitVector32 options;

		// Token: 0x04002412 RID: 9234
		private static readonly int optionsDottedBorder = BitVector32.CreateMask();

		// Token: 0x04002413 RID: 9235
		private static readonly int optionsDottedGrip = BitVector32.CreateMask(ToolStripHighContrastRenderer.optionsDottedBorder);

		// Token: 0x04002414 RID: 9236
		private static readonly int optionsFillWhenSelected = BitVector32.CreateMask(ToolStripHighContrastRenderer.optionsDottedGrip);
	}
}
