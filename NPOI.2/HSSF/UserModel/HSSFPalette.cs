using System;
using System.Text;
using NPOI.HSSF.Record;
using NPOI.HSSF.Util;
using NPOI.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000236 RID: 566
	public class HSSFPalette
	{
		// Token: 0x060014A9 RID: 5289 RVA: 0x00037AE2 File Offset: 0x00035CE2
		public HSSFPalette(PaletteRecord palette)
		{
			this.palette = palette;
		}

		// Token: 0x060014AA RID: 5290 RVA: 0x00037AF4 File Offset: 0x00035CF4
		public HSSFColor GetColor(short index)
		{
			if (index == HSSFColor.AUTOMATIC.index)
			{
				return HSSFColor.AUTOMATIC.GetInstance();
			}
			byte[] color = this.palette.GetColor(index);
			if (color != null)
			{
				return new HSSFPalette.CustomColor(index, color);
			}
			return null;
		}

		// Token: 0x060014AB RID: 5291 RVA: 0x00037B28 File Offset: 0x00035D28
		public HSSFColor FindColor(byte red, byte green, byte blue)
		{
			byte[] color = this.palette.GetColor(PaletteRecord.FIRST_COLOR_INDEX);
			short num = PaletteRecord.FIRST_COLOR_INDEX;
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

		// Token: 0x060014AC RID: 5292 RVA: 0x00037B80 File Offset: 0x00035D80
		public HSSFColor FindSimilarColor(byte red, byte green, byte blue)
		{
			HSSFColor result = null;
			int num = int.MaxValue;
			byte[] color = this.palette.GetColor(PaletteRecord.FIRST_COLOR_INDEX);
			short num2 = PaletteRecord.FIRST_COLOR_INDEX;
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

		// Token: 0x060014AD RID: 5293 RVA: 0x00037BF6 File Offset: 0x00035DF6
		public void SetColorAtIndex(short index, byte red, byte green, byte blue)
		{
			this.palette.SetColor(index, red, green, blue);
		}

		// Token: 0x060014AE RID: 5294 RVA: 0x00037C08 File Offset: 0x00035E08
		public HSSFColor AddColor(byte red, byte green, byte blue)
		{
			byte[] color = this.palette.GetColor(PaletteRecord.FIRST_COLOR_INDEX);
			short num = PaletteRecord.FIRST_COLOR_INDEX;
			while (num < (short)PaletteRecord.STANDARD_PALETTE_SIZE + PaletteRecord.FIRST_COLOR_INDEX)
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

		// Token: 0x0400092D RID: 2349
		private PaletteRecord palette;

		// Token: 0x02000237 RID: 567
		private class CustomColor : HSSFColor
		{
			// Token: 0x060014AF RID: 5295 RVA: 0x00037C6D File Offset: 0x00035E6D
			public CustomColor(short byteOffset, byte[] colors) : this(byteOffset, colors[0], colors[1], colors[2])
			{
			}

			// Token: 0x060014B0 RID: 5296 RVA: 0x00037C7F File Offset: 0x00035E7F
			public CustomColor(short byteOffset, byte red, byte green, byte blue)
			{
				this.byteOffset = byteOffset;
				this.red = red;
				this.green = green;
				this.blue = blue;
			}

			// Token: 0x060014B1 RID: 5297 RVA: 0x00037CA4 File Offset: 0x00035EA4
			public override short GetIndex()
			{
				return this.byteOffset;
			}

			// Token: 0x060014B2 RID: 5298 RVA: 0x00037CAC File Offset: 0x00035EAC
			public override short[] GetTriplet()
			{
				return new short[]
				{
					(short)(this.red & byte.MaxValue),
					(short)(this.green & byte.MaxValue),
					(short)(this.blue & byte.MaxValue)
				};
			}

			// Token: 0x060014B3 RID: 5299 RVA: 0x00037CF4 File Offset: 0x00035EF4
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

			// Token: 0x060014B4 RID: 5300 RVA: 0x00037D58 File Offset: 0x00035F58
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

			// Token: 0x0400092E RID: 2350
			private short byteOffset;

			// Token: 0x0400092F RID: 2351
			private byte red;

			// Token: 0x04000930 RID: 2352
			private byte green;

			// Token: 0x04000931 RID: 2353
			private byte blue;
		}
	}
}
