using System;
using System.Text;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020003BF RID: 959
	public class SelectionRecord : Record
	{
		// Token: 0x060022D8 RID: 8920 RVA: 0x00066570 File Offset: 0x00064770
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

		// Token: 0x060022D9 RID: 8921 RVA: 0x000665BC File Offset: 0x000647BC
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

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x060022DA RID: 8922 RVA: 0x0006662D File Offset: 0x0006482D
		// (set) Token: 0x060022DB RID: 8923 RVA: 0x00066635 File Offset: 0x00064835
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

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x060022DC RID: 8924 RVA: 0x0006663E File Offset: 0x0006483E
		// (set) Token: 0x060022DD RID: 8925 RVA: 0x00066646 File Offset: 0x00064846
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

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x060022DE RID: 8926 RVA: 0x0006664F File Offset: 0x0006484F
		// (set) Token: 0x060022DF RID: 8927 RVA: 0x00066657 File Offset: 0x00064857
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

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x060022E0 RID: 8928 RVA: 0x00066660 File Offset: 0x00064860
		// (set) Token: 0x060022E1 RID: 8929 RVA: 0x00066668 File Offset: 0x00064868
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

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x060022E2 RID: 8930 RVA: 0x00066671 File Offset: 0x00064871
		// (set) Token: 0x060022E3 RID: 8931 RVA: 0x00066679 File Offset: 0x00064879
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

		// Token: 0x060022E4 RID: 8932 RVA: 0x00066684 File Offset: 0x00064884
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

		// Token: 0x060022E5 RID: 8933 RVA: 0x00066778 File Offset: 0x00064978
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutUShort(data, offset, 29);
			LittleEndian.PutUShort(data, 2 + offset, this.DataSize);
			LittleEndian.PutByte(data, 4 + offset, (int)this.Pane);
			LittleEndian.PutUShort(data, 5 + offset, this.ActiveCellRow);
			LittleEndian.PutUShort(data, 7 + offset, this.ActiveCellCol);
			LittleEndian.PutUShort(data, 9 + offset, this.ActiveCellRef);
			LittleEndian.PutUShort(data, 11 + offset, this.field_6_refs.Length);
			for (int i = 0; i < this.field_6_refs.Length; i++)
			{
				CellRangeAddress8Bit cellRangeAddress8Bit = this.field_6_refs[i];
				cellRangeAddress8Bit.Serialize(offset + 13 + i * CellRangeAddress8Bit.ENCODED_SIZE, data);
			}
			return 4 + this.DataSize;
		}

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x060022E6 RID: 8934 RVA: 0x00066824 File Offset: 0x00064A24
		private int DataSize
		{
			get
			{
				return 9 + CellRangeAddress8Bit.GetEncodedSize(this.field_6_refs.Length);
			}
		}

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x060022E7 RID: 8935 RVA: 0x00066836 File Offset: 0x00064A36
		public override int RecordSize
		{
			get
			{
				return 4 + this.DataSize;
			}
		}

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x060022E8 RID: 8936 RVA: 0x00066840 File Offset: 0x00064A40
		public override short Sid
		{
			get
			{
				return 29;
			}
		}

		// Token: 0x060022E9 RID: 8937 RVA: 0x00066844 File Offset: 0x00064A44
		public override object Clone()
		{
			return new SelectionRecord(this.field_2_row_active_cell, this.field_3_col_active_cell)
			{
				field_1_pane = this.field_1_pane,
				field_4_ref_active_cell = this.field_4_ref_active_cell,
				field_6_refs = this.field_6_refs
			};
		}

		// Token: 0x04001070 RID: 4208
		public const short sid = 29;

		// Token: 0x04001071 RID: 4209
		private byte field_1_pane;

		// Token: 0x04001072 RID: 4210
		private int field_2_row_active_cell;

		// Token: 0x04001073 RID: 4211
		private int field_3_col_active_cell;

		// Token: 0x04001074 RID: 4212
		private int field_4_ref_active_cell;

		// Token: 0x04001075 RID: 4213
		private CellRangeAddress8Bit[] field_6_refs;
	}
}
