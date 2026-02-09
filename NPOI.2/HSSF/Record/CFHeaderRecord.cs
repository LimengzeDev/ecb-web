using System;
using System.Text;
using NPOI.HSSF.Record.CF;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002A9 RID: 681
	public class CFHeaderRecord : Record
	{
		// Token: 0x06001885 RID: 6277 RVA: 0x00044C04 File Offset: 0x00042E04
		public CFHeaderRecord()
		{
			this.field_4_cell_ranges = new CellRangeAddressList();
		}

		// Token: 0x06001886 RID: 6278 RVA: 0x00044C18 File Offset: 0x00042E18
		public CFHeaderRecord(CellRangeAddress[] regions, int nRules)
		{
			CellRangeAddress[] cellRanges = CellRangeUtil.MergeCellRanges(regions);
			this.CellRanges = cellRanges;
			this.field_1_numcf = nRules;
		}

		// Token: 0x06001887 RID: 6279 RVA: 0x00044C42 File Offset: 0x00042E42
		public CFHeaderRecord(RecordInputStream in1)
		{
			this.field_1_numcf = (int)in1.ReadShort();
			this.field_2_need_recalculation = (int)in1.ReadShort();
			this.field_3_enclosing_cell_range = new CellRangeAddress(in1);
			this.field_4_cell_ranges = new CellRangeAddressList(in1);
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06001888 RID: 6280 RVA: 0x00044C7A File Offset: 0x00042E7A
		// (set) Token: 0x06001889 RID: 6281 RVA: 0x00044C82 File Offset: 0x00042E82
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

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x0600188A RID: 6282 RVA: 0x00044C8B File Offset: 0x00042E8B
		// (set) Token: 0x0600188B RID: 6283 RVA: 0x00044C99 File Offset: 0x00042E99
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

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x0600188C RID: 6284 RVA: 0x00044CA8 File Offset: 0x00042EA8
		// (set) Token: 0x0600188D RID: 6285 RVA: 0x00044CB0 File Offset: 0x00042EB0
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

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x0600188E RID: 6286 RVA: 0x00044CB9 File Offset: 0x00042EB9
		// (set) Token: 0x0600188F RID: 6287 RVA: 0x00044CC8 File Offset: 0x00042EC8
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

		// Token: 0x06001890 RID: 6288 RVA: 0x00044D1C File Offset: 0x00042F1C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[CFHEADER]\n");
			stringBuilder.Append("\t.id\t\t= ").Append(StringUtil.ToHexString(432)).Append("\n");
			stringBuilder.Append("\t.numCF\t\t\t= ").Append(this.NumberOfConditionalFormats).Append("\n");
			stringBuilder.Append("\t.needRecalc\t   = ").Append(this.NeedRecalculation).Append("\n");
			stringBuilder.Append("\t.enclosingCellRange= ").Append(this.EnclosingCellRange).Append("\n");
			if (this.field_4_cell_ranges.CountRanges() > 0)
			{
				stringBuilder.Append("\t.cfranges=[");
				for (int i = 0; i < this.field_4_cell_ranges.CountRanges(); i++)
				{
					stringBuilder.Append((i == 0) ? "" : ",").Append(this.field_4_cell_ranges.GetCellRangeAddress(i).ToString());
				}
				stringBuilder.Append("]\n");
			}
			stringBuilder.Append("[/CFHEADER]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06001891 RID: 6289 RVA: 0x00044E3D File Offset: 0x0004303D
		private int DataSize
		{
			get
			{
				return 4 + CellRangeAddress.ENCODED_SIZE + this.field_4_cell_ranges.Size;
			}
		}

		// Token: 0x06001892 RID: 6290 RVA: 0x00044E54 File Offset: 0x00043054
		public override int Serialize(int offset, byte[] data)
		{
			int dataSize = this.DataSize;
			LittleEndian.PutUShort(data, offset, 432);
			LittleEndian.PutUShort(data, 2 + offset, dataSize);
			LittleEndian.PutUShort(data, 4 + offset, this.field_1_numcf);
			LittleEndian.PutUShort(data, 6 + offset, this.field_2_need_recalculation);
			this.field_3_enclosing_cell_range.Serialize(8 + offset, data);
			this.field_4_cell_ranges.Serialize(16 + offset, data);
			return 4 + dataSize;
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06001893 RID: 6291 RVA: 0x00044EC0 File Offset: 0x000430C0
		public override int RecordSize
		{
			get
			{
				return 4 + this.DataSize;
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06001894 RID: 6292 RVA: 0x00044ECA File Offset: 0x000430CA
		public override short Sid
		{
			get
			{
				return 432;
			}
		}

		// Token: 0x06001895 RID: 6293 RVA: 0x00044ED4 File Offset: 0x000430D4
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

		// Token: 0x04000BC0 RID: 3008
		public const short sid = 432;

		// Token: 0x04000BC1 RID: 3009
		private int field_1_numcf;

		// Token: 0x04000BC2 RID: 3010
		private int field_2_need_recalculation;

		// Token: 0x04000BC3 RID: 3011
		private CellRangeAddress field_3_enclosing_cell_range;

		// Token: 0x04000BC4 RID: 3012
		private CellRangeAddressList field_4_cell_ranges;
	}
}
