using System;
using System.Drawing;
using System.IO;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.SS.Util
{
	// Token: 0x02000304 RID: 772
	public class ImageUtils
	{
		// Token: 0x06001D03 RID: 7427 RVA: 0x00065FCC File Offset: 0x000641CC
		public static Size GetImageDimension(Stream is1)
		{
			Size result;
			using (Image image = Image.FromStream(is1))
			{
				int[] resolution = ImageUtils.GetResolution(image);
				if (resolution[0] == 0)
				{
					resolution[0] = ImageUtils.PIXEL_DPI;
				}
				if (resolution[1] == 0)
				{
					resolution[1] = ImageUtils.PIXEL_DPI;
				}
				result = new Size
				{
					Width = image.Width * ImageUtils.PIXEL_DPI / resolution[0],
					Height = image.Height * ImageUtils.PIXEL_DPI / resolution[1]
				};
			}
			return result;
		}

		// Token: 0x06001D04 RID: 7428 RVA: 0x00066058 File Offset: 0x00064258
		public static Size GetImageDimension(Stream is1, PictureType type)
		{
			Size result = default(Size);
			switch (type)
			{
			case PictureType.JPEG:
			case PictureType.PNG:
			case PictureType.DIB:
				using (Image image = Image.FromStream(is1))
				{
					int[] resolution = ImageUtils.GetResolution(image);
					if (resolution[0] == 0)
					{
						resolution[0] = ImageUtils.PIXEL_DPI;
					}
					if (resolution[1] == 0)
					{
						resolution[1] = ImageUtils.PIXEL_DPI;
					}
					result.Width = image.Width * ImageUtils.PIXEL_DPI / resolution[0];
					result.Height = image.Height * ImageUtils.PIXEL_DPI / resolution[1];
					return result;
				}
				break;
			}
			ImageUtils.logger.Log(5, "Only JPEG, PNG and DIB pictures can be automatically sized");
			return result;
		}

		// Token: 0x06001D05 RID: 7429 RVA: 0x00066110 File Offset: 0x00064310
		public static int[] GetResolution(Image r)
		{
			return new int[]
			{
				(int)r.HorizontalResolution,
				(int)r.VerticalResolution
			};
		}

		// Token: 0x06001D06 RID: 7430 RVA: 0x0006613C File Offset: 0x0006433C
		public static Size SetPreferredSize(IPicture picture, double scaleX, double scaleY)
		{
			IClientAnchor clientAnchor = picture.ClientAnchor;
			bool flag = clientAnchor is HSSFClientAnchor;
			IPictureData pictureData = picture.PictureData;
			ISheet sheet = picture.Sheet;
			Size imageDimension = ImageUtils.GetImageDimension(new MemoryStream(pictureData.Data), pictureData.PictureType);
			Size dimensionFromAnchor = ImageUtils.GetDimensionFromAnchor(picture);
			double num = (scaleX == double.MaxValue) ? ((double)imageDimension.Width) : ((double)(dimensionFromAnchor.Width / Units.EMU_PER_PIXEL) * scaleX);
			double num2 = (scaleY == double.MaxValue) ? ((double)imageDimension.Height) : ((double)(dimensionFromAnchor.Height / Units.EMU_PER_PIXEL) * scaleY);
			int num3 = clientAnchor.Col1;
			int num4 = 0;
			double num5 = (double)sheet.GetColumnWidthInPixels(num3++);
			if (flag)
			{
				num5 *= 1.0 - (double)clientAnchor.Dx1 / 1024.0;
			}
			else
			{
				num5 -= (double)(clientAnchor.Dx1 / Units.EMU_PER_PIXEL);
			}
			while (num5 < num)
			{
				num5 += (double)sheet.GetColumnWidthInPixels(num3++);
			}
			if (num5 > num)
			{
				double num6 = (double)sheet.GetColumnWidthInPixels(--num3);
				double num7 = num5 - num;
				if (flag)
				{
					num4 = (int)((num6 - num7) / num6 * 1024.0);
				}
				else
				{
					num4 = (int)((num6 - num7) * (double)Units.EMU_PER_PIXEL);
				}
				if (num4 < 0)
				{
					num4 = 0;
				}
			}
			clientAnchor.Col2 = num3;
			clientAnchor.Dx2 = num4;
			int num8 = clientAnchor.Row1;
			int num9 = 0;
			double num10 = ImageUtils.GetRowHeightInPixels(sheet, num8++);
			if (flag)
			{
				num10 *= 1.0 - (double)clientAnchor.Dy1 / 256.0;
			}
			else
			{
				num10 -= (double)(clientAnchor.Dy1 / Units.EMU_PER_PIXEL);
			}
			while (num10 < num2)
			{
				num10 += ImageUtils.GetRowHeightInPixels(sheet, num8++);
			}
			if (num10 > num2)
			{
				double rowHeightInPixels = ImageUtils.GetRowHeightInPixels(sheet, --num8);
				double num11 = num10 - num2;
				if (flag)
				{
					num9 = (int)((rowHeightInPixels - num11) / rowHeightInPixels * 256.0);
				}
				else
				{
					num9 = (int)((rowHeightInPixels - num11) * (double)Units.EMU_PER_PIXEL);
				}
				if (num9 < 0)
				{
					num9 = 0;
				}
			}
			clientAnchor.Row2 = num8;
			clientAnchor.Dy2 = num9;
			Size result = new Size((int)Math.Round(num * (double)Units.EMU_PER_PIXEL), (int)Math.Round(num2 * (double)Units.EMU_PER_PIXEL));
			return result;
		}

		// Token: 0x06001D07 RID: 7431 RVA: 0x000663A8 File Offset: 0x000645A8
		public static Size GetDimensionFromAnchor(IPicture picture)
		{
			IClientAnchor clientAnchor = picture.ClientAnchor;
			bool flag = clientAnchor is HSSFClientAnchor;
			ISheet sheet = picture.Sheet;
			int i = clientAnchor.Col1;
			double num = (double)sheet.GetColumnWidthInPixels(i++);
			if (flag)
			{
				num *= 1.0 - (double)clientAnchor.Dx1 / 1024.0;
			}
			else
			{
				num -= (double)(clientAnchor.Dx1 / Units.EMU_PER_PIXEL);
			}
			while (i < clientAnchor.Col2)
			{
				num += (double)sheet.GetColumnWidthInPixels(i++);
			}
			if (flag)
			{
				num += (double)(sheet.GetColumnWidthInPixels(i) * (float)clientAnchor.Dx2) / 1024.0;
			}
			else
			{
				num += (double)(clientAnchor.Dx2 / Units.EMU_PER_PIXEL);
			}
			int j = clientAnchor.Row1;
			double num2 = ImageUtils.GetRowHeightInPixels(sheet, j++);
			if (flag)
			{
				num2 *= 1.0 - (double)clientAnchor.Dy1 / 256.0;
			}
			else
			{
				num2 -= (double)(clientAnchor.Dy1 / Units.EMU_PER_PIXEL);
			}
			while (j < clientAnchor.Row2)
			{
				num2 += ImageUtils.GetRowHeightInPixels(sheet, j++);
			}
			if (flag)
			{
				num2 += ImageUtils.GetRowHeightInPixels(sheet, j) * (double)clientAnchor.Dy2 / 256.0;
			}
			else
			{
				num2 += (double)(clientAnchor.Dy2 / Units.EMU_PER_PIXEL);
			}
			return new Size((int)num * Units.EMU_PER_PIXEL, (int)num2 * Units.EMU_PER_PIXEL);
		}

		// Token: 0x06001D08 RID: 7432 RVA: 0x00066534 File Offset: 0x00064734
		private static double GetRowHeightInPixels(ISheet sheet, int rowNum)
		{
			IRow row = sheet.GetRow(rowNum);
			double value = (double)((row == null) ? sheet.DefaultRowHeightInPoints : row.HeightInPoints);
			return (double)(Units.ToEMU(value) / Units.EMU_PER_PIXEL);
		}

		// Token: 0x04001088 RID: 4232
		private static POILogger logger = POILogFactory.GetLogger(typeof(ImageUtils));

		// Token: 0x04001089 RID: 4233
		public static int PIXEL_DPI = 96;
	}
}
