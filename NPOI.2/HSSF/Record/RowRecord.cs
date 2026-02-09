using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002BE RID: 702
	public class RowRecord : Record, IComparable
	{
		// Token: 0x06001994 RID: 6548 RVA: 0x00047F24 File Offset: 0x00046124
		public RowRecord(int rowNumber)
		{
			this.field_1_row_number = rowNumber;
			this.field_2_first_col = -1;
			this.field_3_last_col = -1;
			this.field_4_height = (short)RowRecord.DEFAULT_HEIGHT_BIT;
			this.field_5_optimize = 0;
			this.field_6_reserved = 0;
			this.field_7_option_flags = RowRecord.OPTION_BITS_ALWAYS_Set;
			this.field_8_xf_index = 15;
		}

		// Token: 0x06001995 RID: 6549 RVA: 0x00047F7C File Offset: 0x0004617C
		public RowRecord(RecordInputStream in1)
		{
			this.field_1_row_number = in1.ReadUShort();
			this.field_2_first_col = (int)in1.ReadShort();
			this.field_3_last_col = (int)in1.ReadShort();
			this.field_4_height = in1.ReadShort();
			this.field_5_optimize = in1.ReadShort();
			this.field_6_reserved = in1.ReadShort();
			this.field_7_option_flags = (int)in1.ReadShort();
			this.field_8_xf_index = in1.ReadShort();
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06001996 RID: 6550 RVA: 0x00047FEF File Offset: 0x000461EF
		// (set) Token: 0x06001997 RID: 6551 RVA: 0x00047FF7 File Offset: 0x000461F7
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

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06001998 RID: 6552 RVA: 0x00048000 File Offset: 0x00046200
		// (set) Token: 0x06001999 RID: 6553 RVA: 0x00048008 File Offset: 0x00046208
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

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x0600199A RID: 6554 RVA: 0x00048011 File Offset: 0x00046211
		// (set) Token: 0x0600199B RID: 6555 RVA: 0x00048019 File Offset: 0x00046219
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

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x0600199C RID: 6556 RVA: 0x00048022 File Offset: 0x00046222
		// (set) Token: 0x0600199D RID: 6557 RVA: 0x0004802A File Offset: 0x0004622A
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

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x0600199E RID: 6558 RVA: 0x00048033 File Offset: 0x00046233
		// (set) Token: 0x0600199F RID: 6559 RVA: 0x0004803B File Offset: 0x0004623B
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

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x060019A0 RID: 6560 RVA: 0x00048044 File Offset: 0x00046244
		// (set) Token: 0x060019A1 RID: 6561 RVA: 0x0004804D File Offset: 0x0004624D
		public short OptionFlags
		{
			get
			{
				return (short)this.field_7_option_flags;
			}
			set
			{
				this.field_7_option_flags = (int)(value | (short)RowRecord.OPTION_BITS_ALWAYS_Set);
			}
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x060019A2 RID: 6562 RVA: 0x0004805D File Offset: 0x0004625D
		// (set) Token: 0x060019A3 RID: 6563 RVA: 0x00048070 File Offset: 0x00046270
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

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x060019A4 RID: 6564 RVA: 0x00048089 File Offset: 0x00046289
		// (set) Token: 0x060019A5 RID: 6565 RVA: 0x0004809B File Offset: 0x0004629B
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

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x060019A6 RID: 6566 RVA: 0x000480B4 File Offset: 0x000462B4
		// (set) Token: 0x060019A7 RID: 6567 RVA: 0x000480C6 File Offset: 0x000462C6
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

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x060019A8 RID: 6568 RVA: 0x000480DF File Offset: 0x000462DF
		// (set) Token: 0x060019A9 RID: 6569 RVA: 0x000480F1 File Offset: 0x000462F1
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

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x060019AA RID: 6570 RVA: 0x0004810A File Offset: 0x0004630A
		// (set) Token: 0x060019AB RID: 6571 RVA: 0x0004811C File Offset: 0x0004631C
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

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x060019AC RID: 6572 RVA: 0x00048135 File Offset: 0x00046335
		// (set) Token: 0x060019AD RID: 6573 RVA: 0x0004813D File Offset: 0x0004633D
		public short XFIndex
		{
			get
			{
				return this.field_8_xf_index;
			}
			set
			{
				this.field_8_xf_index = value;
			}
		}

		// Token: 0x060019AE RID: 6574 RVA: 0x00048148 File Offset: 0x00046348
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
			stringBuilder.Append("    .xFindex        = ").Append(StringUtil.ToHexString(this.XFIndex)).Append("\n");
			stringBuilder.Append("[/ROW]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060019AF RID: 6575 RVA: 0x00048354 File Offset: 0x00046554
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 520);
			LittleEndian.PutShort(data, 2 + offset, 16);
			LittleEndian.PutShort(data, 4 + offset, (short)this.RowNumber);
			LittleEndian.PutUShort(data, 6 + offset, (this.FirstCol == -1) ? 0 : this.FirstCol);
			LittleEndian.PutUShort(data, 8 + offset, (this.LastCol == -1) ? 0 : this.LastCol);
			LittleEndian.PutShort(data, 10 + offset, this.Height);
			LittleEndian.PutShort(data, 12 + offset, this.Optimize);
			LittleEndian.PutShort(data, 14 + offset, this.field_6_reserved);
			LittleEndian.PutShort(data, 16 + offset, this.OptionFlags);
			LittleEndian.PutShort(data, 18 + offset, this.XFIndex);
			return this.RecordSize;
		}

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x060019B0 RID: 6576 RVA: 0x00048414 File Offset: 0x00046614
		public override int RecordSize
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x060019B1 RID: 6577 RVA: 0x00048418 File Offset: 0x00046618
		public override short Sid
		{
			get
			{
				return 520;
			}
		}

		// Token: 0x060019B2 RID: 6578 RVA: 0x00048420 File Offset: 0x00046620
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

		// Token: 0x060019B3 RID: 6579 RVA: 0x00048468 File Offset: 0x00046668
		public override bool Equals(object obj)
		{
			if (!(obj is RowRecord))
			{
				return false;
			}
			RowRecord rowRecord = (RowRecord)obj;
			return this.RowNumber == rowRecord.RowNumber;
		}

		// Token: 0x060019B4 RID: 6580 RVA: 0x00048498 File Offset: 0x00046698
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
				field_8_xf_index = this.field_8_xf_index
			};
		}

		// Token: 0x04000C18 RID: 3096
		public const short sid = 520;

		// Token: 0x04000C19 RID: 3097
		public static int ENCODED_SIZE = 20;

		// Token: 0x04000C1A RID: 3098
		private static int OPTION_BITS_ALWAYS_Set = 256;

		// Token: 0x04000C1B RID: 3099
		private static int DEFAULT_HEIGHT_BIT = 255;

		// Token: 0x04000C1C RID: 3100
		public static int MAX_ROW_NUMBER = 65535;

		// Token: 0x04000C1D RID: 3101
		private int field_1_row_number;

		// Token: 0x04000C1E RID: 3102
		private int field_2_first_col;

		// Token: 0x04000C1F RID: 3103
		private int field_3_last_col;

		// Token: 0x04000C20 RID: 3104
		private short field_4_height;

		// Token: 0x04000C21 RID: 3105
		private short field_5_optimize;

		// Token: 0x04000C22 RID: 3106
		private short field_6_reserved;

		// Token: 0x04000C23 RID: 3107
		private int field_7_option_flags;

		// Token: 0x04000C24 RID: 3108
		private static BitField outlineLevel = BitFieldFactory.GetInstance(7);

		// Token: 0x04000C25 RID: 3109
		private static BitField colapsed = BitFieldFactory.GetInstance(16);

		// Token: 0x04000C26 RID: 3110
		private static BitField zeroHeight = BitFieldFactory.GetInstance(32);

		// Token: 0x04000C27 RID: 3111
		private static BitField badFontHeight = BitFieldFactory.GetInstance(64);

		// Token: 0x04000C28 RID: 3112
		private static BitField formatted = BitFieldFactory.GetInstance(128);

		// Token: 0x04000C29 RID: 3113
		private short field_8_xf_index;
	}
}
