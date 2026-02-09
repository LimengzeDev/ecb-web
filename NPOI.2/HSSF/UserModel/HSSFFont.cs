using System;
using NPOI.HSSF.Record;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000199 RID: 409
	public class HSSFFont : Font
	{
		// Token: 0x06000FB1 RID: 4017 RVA: 0x00029F81 File Offset: 0x00028181
		public HSSFFont(short index, FontRecord rec)
		{
			this.font = rec;
			this.index = index;
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06000FB2 RID: 4018 RVA: 0x00029F97 File Offset: 0x00028197
		// (set) Token: 0x06000FB3 RID: 4019 RVA: 0x00029FA4 File Offset: 0x000281A4
		public string FontName
		{
			get
			{
				return this.font.FontName;
			}
			set
			{
				this.font.FontName = value;
				this.font.FontNameLength = (byte)value.Length;
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06000FB4 RID: 4020 RVA: 0x00029FC4 File Offset: 0x000281C4
		public short Index
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06000FB5 RID: 4021 RVA: 0x00029FCC File Offset: 0x000281CC
		// (set) Token: 0x06000FB6 RID: 4022 RVA: 0x00029FD9 File Offset: 0x000281D9
		public short FontHeight
		{
			get
			{
				return this.font.FontHeight;
			}
			set
			{
				this.font.FontHeight = value;
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06000FB7 RID: 4023 RVA: 0x00029FE7 File Offset: 0x000281E7
		// (set) Token: 0x06000FB8 RID: 4024 RVA: 0x00029FF8 File Offset: 0x000281F8
		public short FontHeightInPoints
		{
			get
			{
				return this.font.FontHeight / 20;
			}
			set
			{
				this.font.FontHeight = value * 20;
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06000FB9 RID: 4025 RVA: 0x0002A00A File Offset: 0x0002820A
		// (set) Token: 0x06000FBA RID: 4026 RVA: 0x0002A017 File Offset: 0x00028217
		public bool IsItalic
		{
			get
			{
				return this.font.IsItalic;
			}
			set
			{
				this.font.IsItalic = value;
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06000FBB RID: 4027 RVA: 0x0002A025 File Offset: 0x00028225
		// (set) Token: 0x06000FBC RID: 4028 RVA: 0x0002A032 File Offset: 0x00028232
		public bool IsStrikeout
		{
			get
			{
				return this.font.IsStrikeout;
			}
			set
			{
				this.font.IsStrikeout = value;
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06000FBD RID: 4029 RVA: 0x0002A040 File Offset: 0x00028240
		// (set) Token: 0x06000FBE RID: 4030 RVA: 0x0002A04D File Offset: 0x0002824D
		public short Color
		{
			get
			{
				return this.font.ColorPaletteIndex;
			}
			set
			{
				this.font.ColorPaletteIndex = value;
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06000FBF RID: 4031 RVA: 0x0002A05B File Offset: 0x0002825B
		// (set) Token: 0x06000FC0 RID: 4032 RVA: 0x0002A068 File Offset: 0x00028268
		public short Boldweight
		{
			get
			{
				return this.font.BoldWeight;
			}
			set
			{
				this.font.BoldWeight = value;
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06000FC1 RID: 4033 RVA: 0x0002A076 File Offset: 0x00028276
		// (set) Token: 0x06000FC2 RID: 4034 RVA: 0x0002A083 File Offset: 0x00028283
		public short TypeOffset
		{
			get
			{
				return this.font.SuperSubScript;
			}
			set
			{
				this.font.SuperSubScript = value;
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06000FC3 RID: 4035 RVA: 0x0002A091 File Offset: 0x00028291
		// (set) Token: 0x06000FC4 RID: 4036 RVA: 0x0002A09E File Offset: 0x0002829E
		public byte Underline
		{
			get
			{
				return this.font.Underline;
			}
			set
			{
				this.font.Underline = value;
			}
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06000FC5 RID: 4037 RVA: 0x0002A0AC File Offset: 0x000282AC
		// (set) Token: 0x06000FC6 RID: 4038 RVA: 0x0002A0B9 File Offset: 0x000282B9
		public short Charset
		{
			get
			{
				return (short)this.font.CharSet;
			}
			set
			{
				this.font.CharSet = (byte)value;
			}
		}

		// Token: 0x06000FC7 RID: 4039 RVA: 0x0002A0C8 File Offset: 0x000282C8
		public override string ToString()
		{
			return "NPOI.HSSF.UserModel.HSSFFont{" + this.font + "}";
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x0002A0E0 File Offset: 0x000282E0
		public override int GetHashCode()
		{
			int num = 31;
			int num2 = 1;
			num2 = num * num2 + ((this.font == null) ? 0 : this.font.GetHashCode());
			return num * num2 + (int)this.index;
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x0002A11C File Offset: 0x0002831C
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			if (obj == null)
			{
				return false;
			}
			if (obj is HSSFFont)
			{
				HSSFFont hssffont = (HSSFFont)obj;
				if (this.font == null)
				{
					if (hssffont.font != null)
					{
						return false;
					}
				}
				else if (!this.font.Equals(hssffont.font))
				{
					return false;
				}
				return this.index == hssffont.index;
			}
			return false;
		}

		// Token: 0x040006C7 RID: 1735
		private FontRecord font;

		// Token: 0x040006C8 RID: 1736
		private short index;
	}
}
