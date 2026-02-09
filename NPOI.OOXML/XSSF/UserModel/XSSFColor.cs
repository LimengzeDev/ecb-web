using System;
using System.Drawing;
using System.Text;
using NPOI.HSSF.Util;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x0200004D RID: 77
	public class XSSFColor : IColor
	{
		// Token: 0x060004A0 RID: 1184 RVA: 0x00014B39 File Offset: 0x00012D39
		public XSSFColor(CT_Color color)
		{
			this.ctColor = color;
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00014B48 File Offset: 0x00012D48
		public XSSFColor()
		{
			this.ctColor = new CT_Color();
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00014B5B File Offset: 0x00012D5B
		public XSSFColor(Color clr) : this()
		{
			this.ctColor.SetRgb(clr.R, clr.G, clr.B);
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00014B83 File Offset: 0x00012D83
		public XSSFColor(byte[] rgb) : this()
		{
			this.ctColor.SetRgb(rgb);
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x00014B97 File Offset: 0x00012D97
		// (set) Token: 0x060004A5 RID: 1189 RVA: 0x00014BA4 File Offset: 0x00012DA4
		public bool IsAuto
		{
			get
			{
				return this.ctColor.auto;
			}
			set
			{
				this.ctColor.auto = value;
				this.ctColor.autoSpecified = true;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x00014BBE File Offset: 0x00012DBE
		// (set) Token: 0x060004A7 RID: 1191 RVA: 0x00014BDB File Offset: 0x00012DDB
		public short Indexed
		{
			get
			{
				if (!this.ctColor.indexedSpecified)
				{
					return 0;
				}
				return (short)this.ctColor.indexed;
			}
			set
			{
				this.ctColor.indexed = (uint)value;
				this.ctColor.indexedSpecified = true;
			}
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00014BF5 File Offset: 0x00012DF5
		public byte[] GetRgb()
		{
			return this.RGB;
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x00014C00 File Offset: 0x00012E00
		public byte[] RGB
		{
			get
			{
				byte[] rgborARGB = this.GetRGBOrARGB();
				if (rgborARGB == null)
				{
					return null;
				}
				if (rgborARGB.Length == 4)
				{
					byte[] array = new byte[3];
					Array.Copy(rgborARGB, 1, array, 0, 3);
					return array;
				}
				return rgborARGB;
			}
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00014C34 File Offset: 0x00012E34
		public byte[] GetARgb()
		{
			byte[] rgborARGB = this.GetRGBOrARGB();
			if (rgborARGB == null)
			{
				return null;
			}
			if (rgborARGB.Length == 3)
			{
				byte[] array = new byte[4];
				array[0] = byte.MaxValue;
				Array.Copy(rgborARGB, 0, array, 1, 3);
				return array;
			}
			return rgborARGB;
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00014C70 File Offset: 0x00012E70
		private byte[] GetRGBOrARGB()
		{
			if (this.ctColor.indexedSpecified && this.ctColor.indexed > 0U)
			{
				HSSFColor hssfcolor = (HSSFColor)HSSFColor.GetIndexHash()[(int)this.ctColor.indexed];
				if (hssfcolor != null)
				{
					return new byte[]
					{
						hssfcolor.GetTriplet()[0],
						hssfcolor.GetTriplet()[1],
						hssfcolor.GetTriplet()[2]
					};
				}
			}
			if (!this.ctColor.IsSetRgb())
			{
				return null;
			}
			return this.ctColor.GetRgb();
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00014D04 File Offset: 0x00012F04
		public byte[] GetRgbWithTint()
		{
			byte[] array = this.ctColor.GetRgb();
			if (array != null)
			{
				if (array.Length == 4)
				{
					byte[] array2 = new byte[3];
					Array.Copy(array, 1, array2, 0, 3);
					array = array2;
				}
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = XSSFColor.ApplyTint((int)(array[i] & byte.MaxValue), this.ctColor.tint);
				}
			}
			return array;
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00014D64 File Offset: 0x00012F64
		public string GetARGBHex()
		{
			StringBuilder stringBuilder = new StringBuilder();
			byte[] argb = this.GetARgb();
			if (argb == null)
			{
				return null;
			}
			foreach (byte b in argb)
			{
				int num = (int)b;
				if (num < 0)
				{
					num += 256;
				}
				string text = StringUtil.ToHexString(num);
				if (text.Length == 1)
				{
					stringBuilder.Append('0');
				}
				stringBuilder.Append(text);
			}
			return stringBuilder.ToString().ToUpper();
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00014DDC File Offset: 0x00012FDC
		private static byte ApplyTint(int lum, double tint)
		{
			if (tint > 0.0)
			{
				return (byte)((double)lum * (1.0 - tint) + (255.0 - 255.0 * (1.0 - tint)));
			}
			if (tint < 0.0)
			{
				return (byte)((double)lum * (1.0 + tint));
			}
			return (byte)lum;
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00014E43 File Offset: 0x00013043
		public void SetRgb(byte[] rgb)
		{
			this.ctColor.SetRgb(rgb);
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x00014E51 File Offset: 0x00013051
		// (set) Token: 0x060004B1 RID: 1201 RVA: 0x00014E6D File Offset: 0x0001306D
		public int Theme
		{
			get
			{
				if (!this.ctColor.themeSpecified)
				{
					return 0;
				}
				return (int)this.ctColor.theme;
			}
			set
			{
				this.ctColor.theme = (uint)value;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x00014E7B File Offset: 0x0001307B
		// (set) Token: 0x060004B3 RID: 1203 RVA: 0x00014E88 File Offset: 0x00013088
		public double Tint
		{
			get
			{
				return this.ctColor.tint;
			}
			set
			{
				this.ctColor.tint = value;
				this.ctColor.tintSpecified = true;
			}
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00014EA2 File Offset: 0x000130A2
		internal CT_Color GetCTColor()
		{
			return this.ctColor;
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00014EAA File Offset: 0x000130AA
		public override int GetHashCode()
		{
			return this.ctColor.ToString().GetHashCode();
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00014EBC File Offset: 0x000130BC
		public override bool Equals(object o)
		{
			if (o == null || !(o is XSSFColor))
			{
				return false;
			}
			XSSFColor xssfcolor = (XSSFColor)o;
			return this.ctColor.ToString().Equals(xssfcolor.GetCTColor().ToString());
		}

		// Token: 0x0400012B RID: 299
		private CT_Color ctColor;
	}
}
