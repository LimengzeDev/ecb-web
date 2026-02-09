using System;
using System.Text;
using NPOI.HSSF.Record.CF;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001C3 RID: 451
	public class CFHeaderRecord : StandardRecord
	{
		// Token: 0x06000F15 RID: 3861 RVA: 0x00039EA4 File Offset: 0x000380A4
		public CFHeaderRecord()
		{
			this.field_4_cell_ranges = new CellRangeAddressList();
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x00039EB8 File Offset: 0x000380B8
		public CFHeaderRecord(CellRangeAddress[] regions, int nRules)
		{
			CellRangeAddress[] cellRanges = CellRangeUtil.MergeCellRanges(regions);
			this.CellRanges = cellRanges;
			this.field_1_numcf = nRules;
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x00039EE2 File Offset: 0x000380E2
		public CFHeaderRecord(RecordInputStream in1)
		{
			this.field_1_numcf = (int)in1.ReadShort();
			this.field_2_need_recalculation = (int)in1.ReadShort();
			this.field_3_enclosing_cell_range = new CellRangeAddress(in1);
			this.field_4_cell_ranges = new CellRangeAddressList(in1);
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06000F18 RID: 3864 RVA: 0x00039F1A File Offset: 0x0003811A
		// (set) Token: 0x06000F19 RID: 3865 RVA: 0x00039F22 File Offset: 0x00038122
		public int NumberOfConditionalFormats
		{
			get
			{
				return this.field_1_numcf;
			}
			set
			{
				this.field_1_numcf = value;
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06000F1A RID: 3866 RVA: 0x00039F2B File Offset: 0x0003812B
		// (set) Token: 0x06000F1B RID: 3867 RVA: 0x00039F39 File Offset: 0x00038139
		public bool NeedRecalculation
		{
			get
			{
				return this.field_2_need_recalculation == 1;
			}
			set
			{
				this.field_2_need_recalculation = (value ? 1 : 0);
			}
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06000F1C RID: 3868 RVA: 0x00039F48 File Offset: 0x00038148
		// (set) Token: 0x06000F1D RID: 3869 RVA: 0x00039F50 File Offset: 0x00038150
		public CellRangeAddress EnclosingCellRange
		{
			get
			{
				return this.field_3_enclosing_cell_range;
			}
			set
			{
				this.field_3_enclosing_cell_range = value;
			}
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000F1E RID: 3870 RVA: 0x00039F59 File Offset: 0x00038159
		// (set) Token: 0x06000F1F RID: 3871 RVA: 0x00039F68 File Offset: 0x00038168
		public CellRangeAddress[] CellRanges
		{
			get
			{
				return this.field_4_cell_ranges.CellRangeAddresses;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentException("cellRanges must not be null");
				}
				CellRangeAddressList cellRangeAddressList = new CellRangeAddressList();
				CellRangeAddress crB = null;
				for (int i = 0; i < value.Length; i++)
				{
					CellRangeAddress cellRangeAddress = value[i];
					crB = CellRangeUtil.CreateEnclosingCellRange(cellRangeAddress, crB);
					cellRangeAddressList.AddCellRangeAddress(cellRangeAddress);
				}
				this.field_3_enclosing_cell_range = crB;
				this.field_4_cell_ranges = cellRangeAddressList;
			}
		}

		// Token: 0x06000F20 RID: 3872 RVA: 0x00039FBC File Offset: 0x000381BC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[CFHEADER]\n");
			stringBuilder.Append("\t.id\t\t= ").Append(StringUtil.ToHexString(432)).Append("\n");
			stringBuilder.Append("\t.numCF\t\t\t= ").Append(this.NumberOfConditionalFormats).Append("\n");
			stringBuilder.Append("\t.needRecalc\t   = ").Append(this.NeedRecalculation).Append("\n");
			stringBuilder.Append("\t.enclosingCellRange= ").Append(this.EnclosingCellRange).Append("\n");
			stringBuilder.Append("\t.cfranges=[");
			for (int i = 0; i < this.field_4_cell_ranges.CountRanges(); i++)
			{
				stringBuilder.Append((i == 0) ? "" : ",").Append(this.field_4_cell_ranges.GetCellRangeAddress(i).ToString());
			}
			stringBuilder.Append("]\n");
			stringBuilder.Append("[/CFHEADER]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06000F21 RID: 3873 RVA: 0x0003A0CF File Offset: 0x000382CF
		protected override int DataSize
		{
			get
			{
				return 12 + this.field_4_cell_ranges.Size;
			}
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x0003A0DF File Offset: 0x000382DF
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this.field_1_numcf);
			out1.WriteShort(this.field_2_need_recalculation);
			this.field_3_enclosing_cell_range.Serialize(out1);
			this.field_4_cell_ranges.Serialize(out1);
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06000F23 RID: 3875 RVA: 0x0003A111 File Offset: 0x00038311
		public override short Sid
		{
			get
			{
				return 432;
			}
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x0003A118 File Offset: 0x00038318
		public override object Clone()
		{
			return new CFHeaderRecord
			{
				field_1_numcf = this.field_1_numcf,
				field_2_need_recalculation = this.field_2_need_recalculation,
				field_3_enclosing_cell_range = this.field_3_enclosing_cell_range,
				field_4_cell_ranges = this.field_4_cell_ranges.Copy()
			};
		}

		// Token: 0x040008C3 RID: 2243
		public const short sid = 432;

		// Token: 0x040008C4 RID: 2244
		private int field_1_numcf;

		// Token: 0x040008C5 RID: 2245
		private int field_2_need_recalculation;

		// Token: 0x040008C6 RID: 2246
		private CellRangeAddress field_3_enclosing_cell_range;

		// Token: 0x040008C7 RID: 2247
		private CellRangeAddressList field_4_cell_ranges;
	}
}
