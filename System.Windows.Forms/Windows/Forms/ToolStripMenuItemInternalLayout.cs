using System;
using System.Drawing;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x020003D8 RID: 984
	internal class ToolStripMenuItemInternalLayout : ToolStripItemInternalLayout
	{
		// Token: 0x0600415C RID: 16732 RVA: 0x0011A1CA File Offset: 0x001183CA
		public ToolStripMenuItemInternalLayout(ToolStripMenuItem ownerItem) : base(ownerItem)
		{
			this.ownerItem = ownerItem;
		}

		// Token: 0x1700104F RID: 4175
		// (get) Token: 0x0600415D RID: 16733 RVA: 0x0011A1DC File Offset: 0x001183DC
		public bool ShowCheckMargin
		{
			get
			{
				ToolStripDropDownMenu toolStripDropDownMenu = this.ownerItem.Owner as ToolStripDropDownMenu;
				return toolStripDropDownMenu != null && toolStripDropDownMenu.ShowCheckMargin;
			}
		}

		// Token: 0x17001050 RID: 4176
		// (get) Token: 0x0600415E RID: 16734 RVA: 0x0011A208 File Offset: 0x00118408
		public bool ShowImageMargin
		{
			get
			{
				ToolStripDropDownMenu toolStripDropDownMenu = this.ownerItem.Owner as ToolStripDropDownMenu;
				return toolStripDropDownMenu != null && toolStripDropDownMenu.ShowImageMargin;
			}
		}

		// Token: 0x17001051 RID: 4177
		// (get) Token: 0x0600415F RID: 16735 RVA: 0x0011A231 File Offset: 0x00118431
		public bool PaintCheck
		{
			get
			{
				return this.ShowCheckMargin || this.ShowImageMargin;
			}
		}

		// Token: 0x17001052 RID: 4178
		// (get) Token: 0x06004160 RID: 16736 RVA: 0x0011A243 File Offset: 0x00118443
		public bool PaintImage
		{
			get
			{
				return this.ShowImageMargin;
			}
		}

		// Token: 0x17001053 RID: 4179
		// (get) Token: 0x06004161 RID: 16737 RVA: 0x0011A24C File Offset: 0x0011844C
		public Rectangle ArrowRectangle
		{
			get
			{
				if (this.UseMenuLayout)
				{
					ToolStripDropDownMenu toolStripDropDownMenu = this.ownerItem.Owner as ToolStripDropDownMenu;
					if (toolStripDropDownMenu != null)
					{
						Rectangle arrowRectangle = toolStripDropDownMenu.ArrowRectangle;
						arrowRectangle.Y = LayoutUtils.VAlign(arrowRectangle.Size, this.ownerItem.ClientBounds, ContentAlignment.MiddleCenter).Y;
						return arrowRectangle;
					}
				}
				return Rectangle.Empty;
			}
		}

		// Token: 0x17001054 RID: 4180
		// (get) Token: 0x06004162 RID: 16738 RVA: 0x0011A2AC File Offset: 0x001184AC
		public Rectangle CheckRectangle
		{
			get
			{
				if (this.UseMenuLayout)
				{
					ToolStripDropDownMenu toolStripDropDownMenu = this.ownerItem.Owner as ToolStripDropDownMenu;
					if (toolStripDropDownMenu != null)
					{
						Rectangle checkRectangle = toolStripDropDownMenu.CheckRectangle;
						if (this.ownerItem.CheckedImage != null)
						{
							int height = this.ownerItem.CheckedImage.Height;
							checkRectangle.Y += (checkRectangle.Height - height) / 2;
							checkRectangle.Height = height;
							return checkRectangle;
						}
					}
				}
				return Rectangle.Empty;
			}
		}

		// Token: 0x17001055 RID: 4181
		// (get) Token: 0x06004163 RID: 16739 RVA: 0x0011A324 File Offset: 0x00118524
		public override Rectangle ImageRectangle
		{
			get
			{
				if (this.UseMenuLayout)
				{
					ToolStripDropDownMenu toolStripDropDownMenu = this.ownerItem.Owner as ToolStripDropDownMenu;
					if (toolStripDropDownMenu != null)
					{
						Rectangle imageRectangle = toolStripDropDownMenu.ImageRectangle;
						if (this.ownerItem.ImageScaling == ToolStripItemImageScaling.SizeToFit)
						{
							imageRectangle.Size = toolStripDropDownMenu.ImageScalingSize;
						}
						else
						{
							Image image = this.ownerItem.Image ?? this.ownerItem.CheckedImage;
							imageRectangle.Size = image.Size;
						}
						imageRectangle.Y = LayoutUtils.VAlign(imageRectangle.Size, this.ownerItem.ClientBounds, ContentAlignment.MiddleCenter).Y;
						return imageRectangle;
					}
				}
				return base.ImageRectangle;
			}
		}

		// Token: 0x17001056 RID: 4182
		// (get) Token: 0x06004164 RID: 16740 RVA: 0x0011A3CC File Offset: 0x001185CC
		public override Rectangle TextRectangle
		{
			get
			{
				if (this.UseMenuLayout)
				{
					ToolStripDropDownMenu toolStripDropDownMenu = this.ownerItem.Owner as ToolStripDropDownMenu;
					if (toolStripDropDownMenu != null)
					{
						return toolStripDropDownMenu.TextRectangle;
					}
				}
				return base.TextRectangle;
			}
		}

		// Token: 0x17001057 RID: 4183
		// (get) Token: 0x06004165 RID: 16741 RVA: 0x0011A402 File Offset: 0x00118602
		public bool UseMenuLayout
		{
			get
			{
				return this.ownerItem.Owner is ToolStripDropDownMenu;
			}
		}

		// Token: 0x06004166 RID: 16742 RVA: 0x0011A418 File Offset: 0x00118618
		public override Size GetPreferredSize(Size constrainingSize)
		{
			if (this.UseMenuLayout)
			{
				ToolStripDropDownMenu toolStripDropDownMenu = this.ownerItem.Owner as ToolStripDropDownMenu;
				if (toolStripDropDownMenu != null)
				{
					return toolStripDropDownMenu.MaxItemSize;
				}
			}
			return base.GetPreferredSize(constrainingSize);
		}

		// Token: 0x04002517 RID: 9495
		private ToolStripMenuItem ownerItem;
	}
}
