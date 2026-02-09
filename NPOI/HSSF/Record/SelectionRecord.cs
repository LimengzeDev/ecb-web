using System;
using System.Text;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002AE RID: 686
	public class SelectionRecord : StandardRecord
	{
		// Token: 0x060019E3 RID: 6627 RVA: 0x0005B3B0 File Offset: 0x000595B0
		public SelectionRecord(int activeCellRow, int activeCellCol)
		{
			this.field_1_pane = 3;
			this.field_2_row_active_cell = activeCellRow;
			this.field_3_col_active_cell = activeCellCol;
			this.field_4_ref_active_cell = 0;
			this.field_6_refs = new CellRangeAddress8Bit[]
			{
				new CellRangeAddress8Bit(activeCellRow, activeCellRow, activeCellCol, activeCellCol)
			};
		}

		// Token: 0x060019E4 RID: 6628 RVA: 0x0005B3FC File Offset: 0x000595FC
		public SelectionRecord(RecordInputStream in1)
		{
			this.field_1_pane = (byte)in1.ReadByte();
			this.field_2_row_active_cell = in1.ReadUShort();
			this.field_3_col_active_cell = (int)in1.ReadShort();
			this.field_4_ref_active_cell = (int)in1.ReadShort();
			int num = in1.ReadUShort();
			this.field_6_refs = new CellRangeAddress8Bit[num];
			for (int i = 0; i < num; i++)
			{
				this.field_6_refs[i] = new CellRangeAddress8Bit(in1);
			}
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x060019E5 RID: 6629 RVA: 0x0005B46D File Offset: 0x0005966D
		// (set) Token: 0x060019E6 RID: 6630 RVA: 0x0005B475 File Offset: 0x00059675
		public byte Pane
		{
			get
			{
				return this.field_1_pane;
			}
			set
			{
				this.field_1_pane = value;
			}
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x060019E7 RID: 6631 RVA: 0x0005B47E File Offset: 0x0005967E
		// (set) Token: 0x060019E8 RID: 6632 RVA: 0x0005B486 File Offset: 0x00059686
		public int ActiveCellRow
		{
			get
			{
				return this.field_2_row_active_cell;
			}
			set
			{
				this.field_2_row_active_cell = value;
			}
		}

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x060019E9 RID: 6633 RVA: 0x0005B48F File Offset: 0x0005968F
		// (set) Token: 0x060019EA RID: 6634 RVA: 0x0005B497 File Offset: 0x00059697
		public int ActiveCellCol
		{
			get
			{
				return this.field_3_col_active_cell;
			}
			set
			{
				this.field_3_col_active_cell = value;
			}
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x060019EB RID: 6635 RVA: 0x0005B4A0 File Offset: 0x000596A0
		// (set) Token: 0x060019EC RID: 6636 RVA: 0x0005B4A8 File Offset: 0x000596A8
		public int ActiveCellRef
		{
			get
			{
				return this.field_4_ref_active_cell;
			}
			set
			{
				this.field_4_ref_active_cell = value;
			}
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x060019ED RID: 6637 RVA: 0x0005B4B1 File Offset: 0x000596B1
		// (set) Token: 0x060019EE RID: 6638 RVA: 0x0005B4B9 File Offset: 0x000596B9
		public CellRangeAddress8Bit[] CellReferences
		{
			get
			{
				return this.field_6_refs;
			}
			set
			{
				this.field_6_refs = value;
			}
		}

		// Token: 0x060019EF RID: 6639 RVA: 0x0005B4C4 File Offset: 0x000596C4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SELECTION]\n");
			stringBuilder.Append("    .pane            = ").Append(StringUtil.ToHexString((short)this.Pane)).Append("\n");
			stringBuilder.Append("    .activecellrow   = ").Append(StringUtil.ToHexString(this.ActiveCellRow)).Append("\n");
			stringBuilder.Append("    .activecellcol   = ").Append(StringUtil.ToHexString(this.ActiveCellCol)).Append("\n");
			stringBuilder.Append("    .activecellref   = ").Append(StringUtil.ToHexString(this.ActiveCellRef)).Append("\n");
			stringBuilder.Append("    .numrefs         = ").Append(StringUtil.ToHexString(this.field_6_refs.Length)).Append("\n");
			stringBuilder.Append("[/SELECTION]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060019F0 RID: 6640 RVA: 0x0005B5B8 File Offset: 0x000597B8
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)this.Pane);
			out1.WriteShort(this.ActiveCellRow);
			out1.WriteShort(this.ActiveCellCol);
			out1.WriteShort(this.ActiveCellRef);
			int v = this.field_6_refs.Length;
			out1.WriteShort(v);
			for (int i = 0; i < this.field_6_refs.Length; i++)
			{
				this.field_6_refs[i].Serialize(out1);
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x060019F1 RID: 6641 RVA: 0x0005B626 File Offset: 0x00059826
		protected override int DataSize
		{
			get
			{
				return 9 + CellRangeAddress8Bit.GetEncodedSize(this.field_6_refs.Length);
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x060019F2 RID: 6642 RVA: 0x0005B638 File Offset: 0x00059838
		public override short Sid
		{
			get
			{
				return 29;
			}
		}

		// Token: 0x060019F3 RID: 6643 RVA: 0x0005B63C File Offset: 0x0005983C
		public override object Clone()
		{
			return new SelectionRecord(this.field_2_row_active_cell, this.field_3_col_active_cell)
			{
				field_1_pane = this.field_1_pane,
				field_4_ref_active_cell = this.field_4_ref_active_cell,
				field_6_refs = this.field_6_refs
			};
		}

		// Token: 0x04000EF3 RID: 3827
		public const short sid = 29;

		// Token: 0x04000EF4 RID: 3828
		private byte field_1_pane;

		// Token: 0x04000EF5 RID: 3829
		private int field_2_row_active_cell;

		// Token: 0x04000EF6 RID: 3830
		private int field_3_col_active_cell;

		// Token: 0x04000EF7 RID: 3831
		private int field_4_ref_active_cell;

		// Token: 0x04000EF8 RID: 3832
		private CellRangeAddress8Bit[] field_6_refs;
	}
}
