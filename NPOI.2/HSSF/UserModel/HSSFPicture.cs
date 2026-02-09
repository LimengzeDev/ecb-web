using System;
using System.Drawing;
using System.IO;
using NPOI.DDF;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000061 RID: 97
	public class HSSFPicture : HSSFSimpleShape, Picture, Shape
	{
		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060002FA RID: 762 RVA: 0x00007B55 File Offset: 0x00005D55
		// (set) Token: 0x060002FB RID: 763 RVA: 0x00007B5D File Offset: 0x00005D5D
		public HSSFPatriarch Patriarch
		{
			get
			{
				return this.patriarch;
			}
			set
			{
				this.patriarch = value;
			}
		}

		// Token: 0x060002FC RID: 764 RVA: 0x00007B66 File Offset: 0x00005D66
		public HSSFPicture(HSSFShape parent, HSSFAnchor anchor) : base(parent, anchor)
		{
			base.ShapeType = 8;
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060002FD RID: 765 RVA: 0x00007B77 File Offset: 0x00005D77
		// (set) Token: 0x060002FE RID: 766 RVA: 0x00007B7F File Offset: 0x00005D7F
		public int PictureIndex
		{
			get
			{
				return this.pictureIndex;
			}
			set
			{
				this.pictureIndex = value;
			}
		}

		// Token: 0x060002FF RID: 767 RVA: 0x00007B88 File Offset: 0x00005D88
		public void Resize(double scale)
		{
			HSSFClientAnchor hssfclientAnchor = (HSSFClientAnchor)base.Anchor;
			hssfclientAnchor.AnchorType = 2;
			ClientAnchor preferredSize = this.GetPreferredSize(scale);
			int row = hssfclientAnchor.Row1 + (preferredSize.Row2 - preferredSize.Row1);
			int col = hssfclientAnchor.Col1 + (preferredSize.Col2 - preferredSize.Col1);
			hssfclientAnchor.Col2 = col;
			hssfclientAnchor.Dx1 = 0;
			hssfclientAnchor.Dx2 = preferredSize.Dx2;
			hssfclientAnchor.Row2 = row;
			hssfclientAnchor.Dy1 = 0;
			hssfclientAnchor.Dy2 = preferredSize.Dy2;
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00007C0E File Offset: 0x00005E0E
		public void Resize()
		{
			this.Resize(1.0);
		}

		// Token: 0x06000301 RID: 769 RVA: 0x00007C20 File Offset: 0x00005E20
		public HSSFClientAnchor GetPreferredSize(double scale)
		{
			HSSFClientAnchor hssfclientAnchor = (HSSFClientAnchor)base.Anchor;
			Size imageDimension = this.GetImageDimension();
			double num = (double)imageDimension.Width * scale;
			double num2 = (double)imageDimension.Height * scale;
			float num3 = 0f;
			num3 += this.GetColumnWidthInPixels(hssfclientAnchor.Col1) * (1f - (float)hssfclientAnchor.Dx1 / 1024f);
			short num4 = (short)(hssfclientAnchor.Col1 + 1);
			int dx = 0;
			while ((double)num3 < num)
			{
				float num5 = num3;
				short num6 = num4;
				num4 = num6 + 1;
				num3 = num5 + this.GetColumnWidthInPixels((int)num6);
			}
			if ((double)num3 > num)
			{
				num4 -= 1;
				double num7 = (double)this.GetColumnWidthInPixels((int)num4);
				double num8 = (double)num3 - num;
				dx = (int)((num7 - num8) / num7 * 1024.0);
			}
			hssfclientAnchor.Col2 = (int)num4;
			hssfclientAnchor.Dx2 = dx;
			float num9 = 0f;
			num9 += (1f - (float)hssfclientAnchor.Dy1 / 256f) * this.GetRowHeightInPixels(hssfclientAnchor.Row1);
			int num10 = hssfclientAnchor.Row1 + 1;
			int dy = 0;
			while ((double)num9 < num2)
			{
				num9 += this.GetRowHeightInPixels(num10++);
			}
			if ((double)num9 > num2)
			{
				num10--;
				double num11 = (double)this.GetRowHeightInPixels(num10);
				double num12 = (double)num9 - num2;
				dy = (int)((num11 - num12) / num11 * 256.0);
			}
			hssfclientAnchor.Row2 = num10;
			hssfclientAnchor.Dy2 = dy;
			return hssfclientAnchor;
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00007D86 File Offset: 0x00005F86
		public ClientAnchor GetPreferredSize()
		{
			return this.GetPreferredSize(1.0);
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00007D98 File Offset: 0x00005F98
		private float GetColumnWidthInPixels(int column)
		{
			int columnWidth = this.patriarch.sheet.GetColumnWidth(column);
			float pixelWidth = this.GetPixelWidth(column);
			return (float)columnWidth / pixelWidth;
		}

		// Token: 0x06000304 RID: 772 RVA: 0x00007DC4 File Offset: 0x00005FC4
		private float GetRowHeightInPixels(int i)
		{
			Row row = this.patriarch.sheet.GetRow(i);
			float num;
			if (row != null)
			{
				num = (float)row.Height;
			}
			else
			{
				num = (float)this.patriarch.sheet.DefaultRowHeight;
			}
			return num / (float)HSSFPicture.PX_ROW;
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00007E0C File Offset: 0x0000600C
		private float GetPixelWidth(int column)
		{
			int num = this.patriarch.sheet.DefaultColumnWidth * 256;
			int columnWidth = this.patriarch.sheet.GetColumnWidth(column);
			if (columnWidth != num)
			{
				return HSSFPicture.PX_MODIFIED;
			}
			return HSSFPicture.PX_DEFAULT;
		}

		// Token: 0x06000306 RID: 774 RVA: 0x00007E51 File Offset: 0x00006051
		protected Size GetResolution(Image r)
		{
			return new Size((int)r.HorizontalResolution, (int)r.VerticalResolution);
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00007E68 File Offset: 0x00006068
		public Size GetImageDimension()
		{
			EscherBSERecord bserecord = this.patriarch.sheet.book.GetBSERecord(this.pictureIndex);
			byte[] pictureData = bserecord.BlipRecord.PictureData;
			Image image = Image.FromStream(new MemoryStream(pictureData));
			return image.Size;
		}

		// Token: 0x04000179 RID: 377
		private static float PX_DEFAULT = 32f;

		// Token: 0x0400017A RID: 378
		private static float PX_MODIFIED = 36.56f;

		// Token: 0x0400017B RID: 379
		private static int PX_ROW = 15;

		// Token: 0x0400017C RID: 380
		private int pictureIndex;

		// Token: 0x0400017D RID: 381
		private HSSFPatriarch patriarch;

		// Token: 0x0400017E RID: 382
		private static POILogger log = POILogFactory.GetLogger(typeof(HSSFPicture));
	}
}
