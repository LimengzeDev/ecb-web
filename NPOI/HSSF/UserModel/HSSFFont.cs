using System;
using NPOI.HSSF.Record;
using NPOI.HSSF.Util;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000362 RID: 866
	public class HSSFFont : IFont
	{
		// Token: 0x060021D4 RID: 8660 RVA: 0x000716F0 File Offset: 0x0006F8F0
		public HSSFFont(short index, FontRecord rec)
		{
			this.font = rec;
			this.index = index;
		}

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x060021D5 RID: 8661 RVA: 0x00071706 File Offset: 0x0006F906
		// (set) Token: 0x060021D6 RID: 8662 RVA: 0x00071713 File Offset: 0x0006F913
		public string FontName
		{
			get
			{
				return this.font.FontName;
			}
			set
			{
				this.font.FontName = value;
			}
		}

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x060021D7 RID: 8663 RVA: 0x00071721 File Offset: 0x0006F921
		public short Index
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x060021D8 RID: 8664 RVA: 0x00071729 File Offset: 0x0006F929
		// (set) Token: 0x060021D9 RID: 8665 RVA: 0x00071737 File Offset: 0x0006F937
		public double FontHeight
		{
			get
			{
				return (double)this.font.FontHeight;
			}
			set
			{
				this.font.FontHeight = (short)value;
			}
		}

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x060021DA RID: 8666 RVA: 0x00071746 File Offset: 0x0006F946
		// (set) Token: 0x060021DB RID: 8667 RVA: 0x00071757 File Offset: 0x0006F957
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

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x060021DC RID: 8668 RVA: 0x00071769 File Offset: 0x0006F969
		// (set) Token: 0x060021DD RID: 8669 RVA: 0x00071776 File Offset: 0x0006F976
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

		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x060021DE RID: 8670 RVA: 0x00071784 File Offset: 0x0006F984
		// (set) Token: 0x060021DF RID: 8671 RVA: 0x00071791 File Offset: 0x0006F991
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

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x060021E0 RID: 8672 RVA: 0x0007179F File Offset: 0x0006F99F
		// (set) Token: 0x060021E1 RID: 8673 RVA: 0x000717AC File Offset: 0x0006F9AC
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

		// Token: 0x060021E2 RID: 8674 RVA: 0x000717BC File Offset: 0x0006F9BC
		public HSSFColor GetHSSFColor(HSSFWorkbook wb)
		{
			HSSFPalette customPalette = wb.GetCustomPalette();
			return customPalette.GetColor(this.Color);
		}

		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x060021E3 RID: 8675 RVA: 0x000717DC File Offset: 0x0006F9DC
		// (set) Token: 0x060021E4 RID: 8676 RVA: 0x000717E9 File Offset: 0x0006F9E9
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

		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x060021E5 RID: 8677 RVA: 0x000717F7 File Offset: 0x0006F9F7
		// (set) Token: 0x060021E6 RID: 8678 RVA: 0x0007180B File Offset: 0x0006FA0B
		public bool IsBold
		{
			get
			{
				return this.font.BoldWeight == 700;
			}
			set
			{
				if (value)
				{
					this.font.BoldWeight = 700;
					return;
				}
				this.font.BoldWeight = 400;
			}
		}

		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x060021E7 RID: 8679 RVA: 0x00071831 File Offset: 0x0006FA31
		// (set) Token: 0x060021E8 RID: 8680 RVA: 0x0007183E File Offset: 0x0006FA3E
		public FontSuperScript TypeOffset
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

		// Token: 0x17000A2A RID: 2602
		// (get) Token: 0x060021E9 RID: 8681 RVA: 0x0007184C File Offset: 0x0006FA4C
		// (set) Token: 0x060021EA RID: 8682 RVA: 0x00071859 File Offset: 0x0006FA59
		public FontUnderlineType Underline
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

		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x060021EB RID: 8683 RVA: 0x00071867 File Offset: 0x0006FA67
		// (set) Token: 0x060021EC RID: 8684 RVA: 0x00071874 File Offset: 0x0006FA74
		public short Charset
		{
			get
			{
				return (short)this.font.Charset;
			}
			set
			{
				this.font.Charset = (byte)value;
			}
		}

		// Token: 0x060021ED RID: 8685 RVA: 0x00071883 File Offset: 0x0006FA83
		public override string ToString()
		{
			return "NPOI.HSSF.UserModel.HSSFFont{" + this.font + "}";
		}

		// Token: 0x060021EE RID: 8686 RVA: 0x0007189C File Offset: 0x0006FA9C
		public override int GetHashCode()
		{
			int num = 31;
			int num2 = 1;
			num2 = num * num2 + ((this.font == null) ? 0 : this.font.GetHashCode());
			return num * num2 + (int)this.index;
		}

		// Token: 0x060021EF RID: 8687 RVA: 0x000718D8 File Offset: 0x0006FAD8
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

		// Token: 0x040011A6 RID: 4518
		public const string FONT_ARIAL = "Arial";

		// Token: 0x040011A7 RID: 4519
		private FontRecord font;

		// Token: 0x040011A8 RID: 4520
		private short index;
	}
}
