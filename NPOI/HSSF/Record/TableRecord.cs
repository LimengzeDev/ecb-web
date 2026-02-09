using System;
using System.Text;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002C1 RID: 705
	public class TableRecord : SharedValueRecordBase
	{
		// Token: 0x06001AC7 RID: 6855 RVA: 0x0005E4DC File Offset: 0x0005C6DC
		public TableRecord(RecordInputStream in1) : base(in1)
		{
			this.field_5_flags = in1.ReadByte();
			this.field_6_res = in1.ReadByte();
			this.field_7_rowInputRow = (int)in1.ReadShort();
			this.field_8_colInputRow = (int)in1.ReadShort();
			this.field_9_rowInputCol = (int)in1.ReadShort();
			this.field_10_colInputCol = (int)in1.ReadShort();
		}

		// Token: 0x06001AC8 RID: 6856 RVA: 0x0005E538 File Offset: 0x0005C738
		public TableRecord(CellRangeAddress8Bit range) : base(range)
		{
			this.field_6_res = 0;
		}

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x06001AC9 RID: 6857 RVA: 0x0005E548 File Offset: 0x0005C748
		// (set) Token: 0x06001ACA RID: 6858 RVA: 0x0005E550 File Offset: 0x0005C750
		public int Flags
		{
			get
			{
				return this.field_5_flags;
			}
			set
			{
				this.field_5_flags = value;
			}
		}

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x06001ACB RID: 6859 RVA: 0x0005E559 File Offset: 0x0005C759
		// (set) Token: 0x06001ACC RID: 6860 RVA: 0x0005E561 File Offset: 0x0005C761
		public int RowInputRow
		{
			get
			{
				return this.field_7_rowInputRow;
			}
			set
			{
				this.field_7_rowInputRow = value;
			}
		}

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x06001ACD RID: 6861 RVA: 0x0005E56A File Offset: 0x0005C76A
		// (set) Token: 0x06001ACE RID: 6862 RVA: 0x0005E572 File Offset: 0x0005C772
		public int ColInputRow
		{
			get
			{
				return this.field_8_colInputRow;
			}
			set
			{
				this.field_8_colInputRow = value;
			}
		}

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x06001ACF RID: 6863 RVA: 0x0005E57B File Offset: 0x0005C77B
		// (set) Token: 0x06001AD0 RID: 6864 RVA: 0x0005E583 File Offset: 0x0005C783
		public int RowInputCol
		{
			get
			{
				return this.field_9_rowInputCol;
			}
			set
			{
				this.field_9_rowInputCol = value;
			}
		}

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06001AD1 RID: 6865 RVA: 0x0005E58C File Offset: 0x0005C78C
		// (set) Token: 0x06001AD2 RID: 6866 RVA: 0x0005E594 File Offset: 0x0005C794
		public int ColInputCol
		{
			get
			{
				return this.field_10_colInputCol;
			}
			set
			{
				this.field_10_colInputCol = value;
			}
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06001AD3 RID: 6867 RVA: 0x0005E59D File Offset: 0x0005C79D
		// (set) Token: 0x06001AD4 RID: 6868 RVA: 0x0005E5AF File Offset: 0x0005C7AF
		public bool IsAlwaysCalc
		{
			get
			{
				return TableRecord.alwaysCalc.IsSet(this.field_5_flags);
			}
			set
			{
				this.field_5_flags = TableRecord.alwaysCalc.SetBoolean(this.field_5_flags, value);
			}
		}

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06001AD5 RID: 6869 RVA: 0x0005E5C8 File Offset: 0x0005C7C8
		// (set) Token: 0x06001AD6 RID: 6870 RVA: 0x0005E5DA File Offset: 0x0005C7DA
		public bool IsRowOrColInpCell
		{
			get
			{
				return TableRecord.rowOrColInpCell.IsSet(this.field_5_flags);
			}
			set
			{
				this.field_5_flags = TableRecord.rowOrColInpCell.SetBoolean(this.field_5_flags, value);
			}
		}

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x06001AD7 RID: 6871 RVA: 0x0005E5F3 File Offset: 0x0005C7F3
		// (set) Token: 0x06001AD8 RID: 6872 RVA: 0x0005E605 File Offset: 0x0005C805
		public bool IsOneNotTwoVar
		{
			get
			{
				return TableRecord.oneOrTwoVar.IsSet(this.field_5_flags);
			}
			set
			{
				this.field_5_flags = TableRecord.oneOrTwoVar.SetBoolean(this.field_5_flags, value);
			}
		}

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x06001AD9 RID: 6873 RVA: 0x0005E61E File Offset: 0x0005C81E
		// (set) Token: 0x06001ADA RID: 6874 RVA: 0x0005E630 File Offset: 0x0005C830
		public bool IsColDeleted
		{
			get
			{
				return TableRecord.colDeleted.IsSet(this.field_5_flags);
			}
			set
			{
				this.field_5_flags = TableRecord.colDeleted.SetBoolean(this.field_5_flags, value);
			}
		}

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06001ADB RID: 6875 RVA: 0x0005E649 File Offset: 0x0005C849
		// (set) Token: 0x06001ADC RID: 6876 RVA: 0x0005E65B File Offset: 0x0005C85B
		public bool IsRowDeleted
		{
			get
			{
				return TableRecord.rowDeleted.IsSet(this.field_5_flags);
			}
			set
			{
				this.field_5_flags = TableRecord.rowDeleted.SetBoolean(this.field_5_flags, value);
			}
		}

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x06001ADD RID: 6877 RVA: 0x0005E674 File Offset: 0x0005C874
		public override short Sid
		{
			get
			{
				return 566;
			}
		}

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x06001ADE RID: 6878 RVA: 0x0005E67B File Offset: 0x0005C87B
		protected override int ExtraDataSize
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x06001ADF RID: 6879 RVA: 0x0005E680 File Offset: 0x0005C880
		protected override void SerializeExtraData(ILittleEndianOutput out1)
		{
			out1.WriteByte(this.field_5_flags);
			out1.WriteByte(this.field_6_res);
			out1.WriteShort(this.field_7_rowInputRow);
			out1.WriteShort(this.field_8_colInputRow);
			out1.WriteShort(this.field_9_rowInputCol);
			out1.WriteShort(this.field_10_colInputCol);
		}

		// Token: 0x06001AE0 RID: 6880 RVA: 0x0005E6D8 File Offset: 0x0005C8D8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[TABLE]\n");
			stringBuilder.Append("    .range    = ").Append(base.Range.ToString()).Append("\n");
			stringBuilder.Append("    .flags    = ").Append(HexDump.ByteToHex(this.field_5_flags)).Append("\n");
			stringBuilder.Append("    .alwaysClc= ").Append(this.IsAlwaysCalc).Append("\n");
			stringBuilder.Append("    .reserved = ").Append(HexDump.IntToHex(this.field_6_res)).Append("\n");
			CellReference cellReference = TableRecord.cr(this.field_7_rowInputRow, this.field_8_colInputRow);
			CellReference cellReference2 = TableRecord.cr(this.field_9_rowInputCol, this.field_10_colInputCol);
			stringBuilder.Append("    .rowInput = ").Append(cellReference.FormatAsString()).Append("\n");
			stringBuilder.Append("    .colInput = ").Append(cellReference2.FormatAsString()).Append("\n");
			stringBuilder.Append("[/TABLE]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001AE1 RID: 6881 RVA: 0x0005E804 File Offset: 0x0005CA04
		private static CellReference cr(int rowIx, int colIxAndFlags)
		{
			int pCol = colIxAndFlags & 255;
			bool pAbsRow = (colIxAndFlags & 32768) == 0;
			bool pAbsCol = (colIxAndFlags & 16384) == 0;
			return new CellReference(rowIx, pCol, pAbsRow, pAbsCol);
		}

		// Token: 0x04000F8F RID: 3983
		public const short sid = 566;

		// Token: 0x04000F90 RID: 3984
		private static BitField alwaysCalc = BitFieldFactory.GetInstance(1);

		// Token: 0x04000F91 RID: 3985
		private static BitField calcOnOpen = BitFieldFactory.GetInstance(2);

		// Token: 0x04000F92 RID: 3986
		private static BitField rowOrColInpCell = BitFieldFactory.GetInstance(4);

		// Token: 0x04000F93 RID: 3987
		private static BitField oneOrTwoVar = BitFieldFactory.GetInstance(8);

		// Token: 0x04000F94 RID: 3988
		private static BitField rowDeleted = BitFieldFactory.GetInstance(16);

		// Token: 0x04000F95 RID: 3989
		private static BitField colDeleted = BitFieldFactory.GetInstance(32);

		// Token: 0x04000F96 RID: 3990
		private int field_5_flags;

		// Token: 0x04000F97 RID: 3991
		private int field_6_res;

		// Token: 0x04000F98 RID: 3992
		private int field_7_rowInputRow;

		// Token: 0x04000F99 RID: 3993
		private int field_8_colInputRow;

		// Token: 0x04000F9A RID: 3994
		private int field_9_rowInputCol;

		// Token: 0x04000F9B RID: 3995
		private int field_10_colInputCol;
	}
}
