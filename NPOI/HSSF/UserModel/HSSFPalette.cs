using System;
using System.Text;
using NPOI.HSSF.Record;
using NPOI.HSSF.Util;
using NPOI.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000373 RID: 883
	public class HSSFPalette
	{
		// Token: 0x060022BB RID: 8891 RVA: 0x000733D0 File Offset: 0x000715D0
		public HSSFPalette(PaletteRecord palette)
		{
			this.palette = palette;
		}

		// Token: 0x060022BC RID: 8892 RVA: 0x000733E0 File Offset: 0x000715E0
		public HSSFColor GetColor(short index)
		{
			if (index == 64)
			{
				return HSSFColor.Automatic.GetInstance();
			}
			byte[] color = this.palette.GetColor(index);
			if (color != null)
			{
				return new HSSFPalette.CustomColor(index, color);
			}
			return null;
		}

		// Token: 0x060022BD RID: 8893 RVA: 0x00073414 File Offset: 0x00071614
		public HSSFColor FindColor(byte red, byte green, byte blue)
		{
			byte[] color = this.palette.GetColor(8);
			short num = 8;
			while (color != null)
			{
				if (color[0] == red && color[1] == green && color[2] == blue)
				{
					return new HSSFPalette.CustomColor(num, color);
				}
				color = this.palette.GetColor(num += 1);
			}
			return null;
		}

		// Token: 0x060022BE RID: 8894 RVA: 0x00073464 File Offset: 0x00071664
		public HSSFColor FindSimilarColor(byte red, byte green, byte blue)
		{
			HSSFColor result = null;
			int num = int.MaxValue;
			byte[] color = this.palette.GetColor(8);
			short num2 = 8;
			while (color != null)
			{
				int num3 = Math.Abs((int)(red - color[0])) + Math.Abs((int)(green - color[1])) + Math.Abs((int)(blue - color[2]));
				if (num3 < num)
				{
					num = num3;
					result = this.GetColor(num2);
				}
				color = this.palette.GetColor(num2 += 1);
			}
			return result;
		}

		// Token: 0x060022BF RID: 8895 RVA: 0x000734D2 File Offset: 0x000716D2
		public void SetColorAtIndex(short index, byte red, byte green, byte blue)
		{
			this.palette.SetColor(index, red, green, blue);
		}

		// Token: 0x060022C0 RID: 8896 RVA: 0x000734E4 File Offset: 0x000716E4
		public HSSFColor AddColor(byte red, byte green, byte blue)
		{
			byte[] color = this.palette.GetColor(8);
			short num = 8;
			while (num < 64)
			{
				if (color == null)
				{
					this.SetColorAtIndex(num, red, green, blue);
					return this.GetColor(num);
				}
				color = this.palette.GetColor(num += 1);
			}
			throw new Exception("Could not Find free color index");
		}

		// Token: 0x040011BC RID: 4540
		private PaletteRecord palette;

		// Token: 0x020003A6 RID: 934
		private class CustomColor : HSSFColor
		{
			// Token: 0x060023BF RID: 9151 RVA: 0x00074464 File Offset: 0x00072664
			public CustomColor(short byteOffset, byte[] colors) : this(byteOffset, colors[0], colors[1], colors[2])
			{
			}

			// Token: 0x060023C0 RID: 9152 RVA: 0x00074476 File Offset: 0x00072676
			public CustomColor(short byteOffset, byte red, byte green, byte blue)
			{
				this.byteOffset = byteOffset;
				this.red = red;
				this.green = green;
				this.blue = blue;
			}

			// Token: 0x17000AA5 RID: 2725
			// (get) Token: 0x060023C1 RID: 9153 RVA: 0x0007449B File Offset: 0x0007269B
			public override short Indexed
			{
				get
				{
					return this.byteOffset;
				}
			}

			// Token: 0x060023C2 RID: 9154 RVA: 0x000744A4 File Offset: 0x000726A4
			public override byte[] GetTriplet()
			{
				return new byte[]
				{
					this.red & byte.MaxValue,
					this.green & byte.MaxValue,
					this.blue & byte.MaxValue
				};
			}

			// Token: 0x060023C3 RID: 9155 RVA: 0x000744EC File Offset: 0x000726EC
			public override string GetHexString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(this.GetGnumericPart(this.red));
				stringBuilder.Append(':');
				stringBuilder.Append(this.GetGnumericPart(this.green));
				stringBuilder.Append(':');
				stringBuilder.Append(this.GetGnumericPart(this.blue));
				return stringBuilder.ToString();
			}

			// Token: 0x060023C4 RID: 9156 RVA: 0x00074550 File Offset: 0x00072750
			private string GetGnumericPart(byte color)
			{
				string text;
				if (color == 0)
				{
					text = "0";
				}
				else
				{
					int num = (int)(color & byte.MaxValue);
					num = (num << 8 | num);
					text = StringUtil.ToHexString(num).ToUpper();
					while (text.Length < 4)
					{
						text = "0" + text;
					}
				}
				return text;
			}

			// Token: 0x04001259 RID: 4697
			private short byteOffset;

			// Token: 0x0400125A RID: 4698
			private byte red;

			// Token: 0x0400125B RID: 4699
			private byte green;

			// Token: 0x0400125C RID: 4700
			private byte blue;
		}
	}
}
