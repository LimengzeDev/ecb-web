using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002AA RID: 682
	public class RowRecord : StandardRecord, IComparable
	{
		// Token: 0x06001999 RID: 6553 RVA: 0x0005A93C File Offset: 0x00058B3C
		public RowRecord(int rowNumber)
		{
			this.field_1_row_number = rowNumber;
			this.field_4_height = 255;
			this.field_5_optimize = 0;
			this.field_6_reserved = 0;
			this.field_7_option_flags = 256;
			this.field_8_option_flags = 15;
			this.SetEmpty();
		}

		// Token: 0x0600199A RID: 6554 RVA: 0x0005A988 File Offset: 0x00058B88
		public RowRecord(RecordInputStream in1)
		{
			this.field_1_row_number = in1.ReadUShort();
			this.field_2_first_col = (int)in1.ReadShort();
			this.field_3_last_col = (int)in1.ReadShort();
			this.field_4_height = in1.ReadShort();
			this.field_5_optimize = in1.ReadShort();
			this.field_6_reserved = in1.ReadShort();
			this.field_7_option_flags = (int)in1.ReadShort();
			this.field_8_option_flags = (int)in1.ReadShort();
		}

		// Token: 0x0600199B RID: 6555 RVA: 0x0005A9FB File Offset: 0x00058BFB
		public void SetEmpty()
		{
			this.field_2_first_col = 0;
			this.field_3_last_col = 0;
		}

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x0600199C RID: 6556 RVA: 0x0005AA0B File Offset: 0x00058C0B
		public bool IsEmpty
		{
			get
			{
				return (this.field_2_first_col | this.field_3_last_col) == 0;
			}
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x0600199D RID: 6557 RVA: 0x0005AA1D File Offset: 0x00058C1D
		// (set) Token: 0x0600199E RID: 6558 RVA: 0x0005AA25 File Offset: 0x00058C25
		public int RowNumber
		{
			get
			{
				return this.field_1_row_number;
			}
			set
			{
				this.field_1_row_number = value;
			}
		}

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x0600199F RID: 6559 RVA: 0x0005AA2E File Offset: 0x00058C2E
		// (set) Token: 0x060019A0 RID: 6560 RVA: 0x0005AA36 File Offset: 0x00058C36
		public int FirstCol
		{
			get
			{
				return this.field_2_first_col;
			}
			set
			{
				this.field_2_first_col = value;
			}
		}

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x060019A1 RID: 6561 RVA: 0x0005AA3F File Offset: 0x00058C3F
		// (set) Token: 0x060019A2 RID: 6562 RVA: 0x0005AA47 File Offset: 0x00058C47
		public int LastCol
		{
			get
			{
				return this.field_3_last_col;
			}
			set
			{
				this.field_3_last_col = value;
			}
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x060019A3 RID: 6563 RVA: 0x0005AA50 File Offset: 0x00058C50
		// (set) Token: 0x060019A4 RID: 6564 RVA: 0x0005AA58 File Offset: 0x00058C58
		public short Height
		{
			get
			{
				return this.field_4_height;
			}
			set
			{
				this.field_4_height = value;
			}
		}

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x060019A5 RID: 6565 RVA: 0x0005AA61 File Offset: 0x00058C61
		// (set) Token: 0x060019A6 RID: 6566 RVA: 0x0005AA69 File Offset: 0x00058C69
		public short Optimize
		{
			get
			{
				return this.field_5_optimize;
			}
			set
			{
				this.field_5_optimize = value;
			}
		}

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x060019A7 RID: 6567 RVA: 0x0005AA72 File Offset: 0x00058C72
		// (set) Token: 0x060019A8 RID: 6568 RVA: 0x0005AA7B File Offset: 0x00058C7B
		public short OptionFlags
		{
			get
			{
				return (short)this.field_7_option_flags;
			}
			set
			{
				this.field_7_option_flags = (int)(value | 256);
			}
		}

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x060019A9 RID: 6569 RVA: 0x0005AA8A File Offset: 0x00058C8A
		// (set) Token: 0x060019AA RID: 6570 RVA: 0x0005AA9D File Offset: 0x00058C9D
		public short OutlineLevel
		{
			get
			{
				return (short)RowRecord.outlineLevel.GetValue(this.field_7_option_flags);
			}
			set
			{
				this.field_7_option_flags = RowRecord.outlineLevel.SetValue(this.field_7_option_flags, (int)value);
			}
		}

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x060019AB RID: 6571 RVA: 0x0005AAB6 File Offset: 0x00058CB6
		// (set) Token: 0x060019AC RID: 6572 RVA: 0x0005AAC8 File Offset: 0x00058CC8
		public bool Colapsed
		{
			get
			{
				return RowRecord.colapsed.IsSet(this.field_7_option_flags);
			}
			set
			{
				this.field_7_option_flags = RowRecord.colapsed.SetBoolean(this.field_7_option_flags, value);
			}
		}

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x060019AD RID: 6573 RVA: 0x0005AAE1 File Offset: 0x00058CE1
		// (set) Token: 0x060019AE RID: 6574 RVA: 0x0005AAF3 File Offset: 0x00058CF3
		public bool ZeroHeight
		{
			get
			{
				return RowRecord.zeroHeight.IsSet(this.field_7_option_flags);
			}
			set
			{
				this.field_7_option_flags = RowRecord.zeroHeight.SetBoolean(this.field_7_option_flags, value);
			}
		}

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x060019AF RID: 6575 RVA: 0x0005AB0C File Offset: 0x00058D0C
		// (set) Token: 0x060019B0 RID: 6576 RVA: 0x0005AB1E File Offset: 0x00058D1E
		public bool BadFontHeight
		{
			get
			{
				return RowRecord.badFontHeight.IsSet(this.field_7_option_flags);
			}
			set
			{
				this.field_7_option_flags = RowRecord.badFontHeight.SetBoolean(this.field_7_option_flags, value);
			}
		}

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x060019B1 RID: 6577 RVA: 0x0005AB37 File Offset: 0x00058D37
		// (set) Token: 0x060019B2 RID: 6578 RVA: 0x0005AB49 File Offset: 0x00058D49
		public bool Formatted
		{
			get
			{
				return RowRecord.formatted.IsSet(this.field_7_option_flags);
			}
			set
			{
				this.field_7_option_flags = RowRecord.formatted.SetBoolean(this.field_7_option_flags, value);
			}
		}

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x060019B3 RID: 6579 RVA: 0x0005AB62 File Offset: 0x00058D62
		public short OptionFlags2
		{
			get
			{
				return (short)this.field_8_option_flags;
			}
		}

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x060019B4 RID: 6580 RVA: 0x0005AB6B File Offset: 0x00058D6B
		// (set) Token: 0x060019B5 RID: 6581 RVA: 0x0005AB7E File Offset: 0x00058D7E
		public short XFIndex
		{
			get
			{
				return RowRecord.xfIndex.GetShortValue((short)this.field_8_option_flags);
			}
			set
			{
				this.field_8_option_flags = RowRecord.xfIndex.SetValue(this.field_8_option_flags, (int)value);
			}
		}

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x060019B6 RID: 6582 RVA: 0x0005AB97 File Offset: 0x00058D97
		// (set) Token: 0x060019B7 RID: 6583 RVA: 0x0005ABA9 File Offset: 0x00058DA9
		public bool TopBorder
		{
			get
			{
				return RowRecord.topBorder.IsSet(this.field_8_option_flags);
			}
			set
			{
				this.field_8_option_flags = RowRecord.topBorder.SetBoolean(this.field_8_option_flags, value);
			}
		}

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x060019B8 RID: 6584 RVA: 0x0005ABC2 File Offset: 0x00058DC2
		// (set) Token: 0x060019B9 RID: 6585 RVA: 0x0005ABD4 File Offset: 0x00058DD4
		public bool BottomBorder
		{
			get
			{
				return RowRecord.bottomBorder.IsSet(this.field_8_option_flags);
			}
			set
			{
				this.field_8_option_flags = RowRecord.bottomBorder.SetBoolean(this.field_8_option_flags, value);
			}
		}

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x060019BA RID: 6586 RVA: 0x0005ABED File Offset: 0x00058DED
		// (set) Token: 0x060019BB RID: 6587 RVA: 0x0005ABFF File Offset: 0x00058DFF
		public bool PhoeneticGuide
		{
			get
			{
				return RowRecord.phoeneticGuide.IsSet(this.field_8_option_flags);
			}
			set
			{
				this.field_8_option_flags = RowRecord.phoeneticGuide.SetBoolean(this.field_8_option_flags, value);
			}
		}

		// Token: 0x060019BC RID: 6588 RVA: 0x0005AC18 File Offset: 0x00058E18
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[ROW]\n");
			stringBuilder.Append("    .rownumber      = ").Append(StringUtil.ToHexString(this.RowNumber)).Append("\n");
			stringBuilder.Append("    .firstcol       = ").Append(StringUtil.ToHexString(this.FirstCol)).Append("\n");
			stringBuilder.Append("    .lastcol        = ").Append(StringUtil.ToHexString(this.LastCol)).Append("\n");
			stringBuilder.Append("    .height         = ").Append(StringUtil.ToHexString(this.Height)).Append("\n");
			stringBuilder.Append("    .optimize       = ").Append(StringUtil.ToHexString(this.Optimize)).Append("\n");
			stringBuilder.Append("    .reserved       = ").Append(StringUtil.ToHexString(this.field_6_reserved)).Append("\n");
			stringBuilder.Append("    .optionflags    = ").Append(StringUtil.ToHexString(this.OptionFlags)).Append("\n");
			stringBuilder.Append("        .outlinelvl = ").Append(StringUtil.ToHexString(this.OutlineLevel)).Append("\n");
			stringBuilder.Append("        .colapsed   = ").Append(this.Colapsed).Append("\n");
			stringBuilder.Append("        .zeroheight = ").Append(this.ZeroHeight).Append("\n");
			stringBuilder.Append("        .badfontheig= ").Append(this.BadFontHeight).Append("\n");
			stringBuilder.Append("        .formatted  = ").Append(this.Formatted).Append("\n");
			stringBuilder.Append("    .optionsflags2  = ").Append(StringUtil.ToHexString(this.OptionFlags2)).Append("\n");
			stringBuilder.Append("        .xFindex       = ").Append(StringUtil.ToHexString(this.XFIndex)).Append("\n");
			stringBuilder.Append("        .topBorder     = ").Append(this.TopBorder).Append("\n");
			stringBuilder.Append("        .bottomBorder  = ").Append(this.BottomBorder).Append("\n");
			stringBuilder.Append("        .phoeneticGuide= ").Append(this.PhoeneticGuide).Append("\n");
			stringBuilder.Append("[/ROW]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060019BD RID: 6589 RVA: 0x0005AEAC File Offset: 0x000590AC
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this.RowNumber);
			out1.WriteShort((this.FirstCol == -1) ? 0 : this.FirstCol);
			out1.WriteShort((this.LastCol == -1) ? 0 : this.LastCol);
			out1.WriteShort((int)this.Height);
			out1.WriteShort((int)this.Optimize);
			out1.WriteShort((int)this.field_6_reserved);
			out1.WriteShort((int)this.OptionFlags);
			out1.WriteShort((int)this.OptionFlags2);
		}

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x060019BE RID: 6590 RVA: 0x0005AF31 File Offset: 0x00059131
		protected override int DataSize
		{
			get
			{
				return 16;
			}
		}

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x060019BF RID: 6591 RVA: 0x0005AF35 File Offset: 0x00059135
		public override int RecordSize
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x060019C0 RID: 6592 RVA: 0x0005AF39 File Offset: 0x00059139
		public override short Sid
		{
			get
			{
				return 520;
			}
		}

		// Token: 0x060019C1 RID: 6593 RVA: 0x0005AF40 File Offset: 0x00059140
		public int CompareTo(object obj)
		{
			RowRecord rowRecord = (RowRecord)obj;
			if (this.RowNumber == rowRecord.RowNumber)
			{
				return 0;
			}
			if (this.RowNumber < rowRecord.RowNumber)
			{
				return -1;
			}
			if (this.RowNumber > rowRecord.RowNumber)
			{
				return 1;
			}
			return -1;
		}

		// Token: 0x060019C2 RID: 6594 RVA: 0x0005AF88 File Offset: 0x00059188
		public override bool Equals(object obj)
		{
			if (!(obj is RowRecord))
			{
				return false;
			}
			RowRecord rowRecord = (RowRecord)obj;
			return this.RowNumber == rowRecord.RowNumber;
		}

		// Token: 0x060019C3 RID: 6595 RVA: 0x0005AFB7 File Offset: 0x000591B7
		public override int GetHashCode()
		{
			return this.RowNumber;
		}

		// Token: 0x060019C4 RID: 6596 RVA: 0x0005AFC0 File Offset: 0x000591C0
		public override object Clone()
		{
			return new RowRecord(this.field_1_row_number)
			{
				field_2_first_col = this.field_2_first_col,
				field_3_last_col = this.field_3_last_col,
				field_4_height = this.field_4_height,
				field_5_optimize = this.field_5_optimize,
				field_6_reserved = this.field_6_reserved,
				field_7_option_flags = this.field_7_option_flags,
				field_8_option_flags = this.field_8_option_flags
			};
		}

		// Token: 0x04000ED7 RID: 3799
		public const short sid = 520;

		// Token: 0x04000ED8 RID: 3800
		public const int ENCODED_SIZE = 20;

		// Token: 0x04000ED9 RID: 3801
		private const int OPTION_BITS_ALWAYS_SET = 256;

		// Token: 0x04000EDA RID: 3802
		[Obsolete]
		public const int MAX_ROW_NUMBER = 65535;

		// Token: 0x04000EDB RID: 3803
		private int field_1_row_number;

		// Token: 0x04000EDC RID: 3804
		private int field_2_first_col;

		// Token: 0x04000EDD RID: 3805
		private int field_3_last_col;

		// Token: 0x04000EDE RID: 3806
		private short field_4_height;

		// Token: 0x04000EDF RID: 3807
		private short field_5_optimize;

		// Token: 0x04000EE0 RID: 3808
		private short field_6_reserved;

		// Token: 0x04000EE1 RID: 3809
		private int field_7_option_flags;

		// Token: 0x04000EE2 RID: 3810
		private static BitField outlineLevel = BitFieldFactory.GetInstance(7);

		// Token: 0x04000EE3 RID: 3811
		private static BitField colapsed = BitFieldFactory.GetInstance(16);

		// Token: 0x04000EE4 RID: 3812
		private static BitField zeroHeight = BitFieldFactory.GetInstance(32);

		// Token: 0x04000EE5 RID: 3813
		private static BitField badFontHeight = BitFieldFactory.GetInstance(64);

		// Token: 0x04000EE6 RID: 3814
		private static BitField formatted = BitFieldFactory.GetInstance(128);

		// Token: 0x04000EE7 RID: 3815
		private int field_8_option_flags;

		// Token: 0x04000EE8 RID: 3816
		private static BitField xfIndex = BitFieldFactory.GetInstance(4095);

		// Token: 0x04000EE9 RID: 3817
		private static BitField topBorder = BitFieldFactory.GetInstance(4096);

		// Token: 0x04000EEA RID: 3818
		private static BitField bottomBorder = BitFieldFactory.GetInstance(8192);

		// Token: 0x04000EEB RID: 3819
		private static BitField phoeneticGuide = BitFieldFactory.GetInstance(16384);
	}
}
