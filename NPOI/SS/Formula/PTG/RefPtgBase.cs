using System;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020000D3 RID: 211
	[Serializable]
	public abstract class RefPtgBase : OperandPtg
	{
		// Token: 0x060004C0 RID: 1216 RVA: 0x00012337 File Offset: 0x00010537
		protected RefPtgBase()
		{
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00012340 File Offset: 0x00010540
		protected RefPtgBase(string cellref)
		{
			CellReference cellReference = new CellReference(cellref);
			this.Row = cellReference.Row;
			this.Column = (int)cellReference.Col;
			this.IsColRelative = !cellReference.IsColAbsolute;
			this.IsRowRelative = !cellReference.IsRowAbsolute;
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00012390 File Offset: 0x00010590
		protected RefPtgBase(CellReference c)
		{
			this.Row = c.Row;
			this.Column = (int)c.Col;
			this.IsColRelative = !c.IsColAbsolute;
			this.IsRowRelative = !c.IsRowAbsolute;
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x000123CE File Offset: 0x000105CE
		protected RefPtgBase(int row, int column, bool isRowRelative, bool isColumnRelative)
		{
			this.Row = row;
			this.Column = column;
			this.IsRowRelative = isRowRelative;
			this.IsColRelative = isColumnRelative;
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x000123F3 File Offset: 0x000105F3
		protected RefPtgBase(ILittleEndianInput in1)
		{
			this.field_1_row = in1.ReadUShort();
			this.field_2_col = in1.ReadUShort();
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00012413 File Offset: 0x00010613
		protected void ReadCoordinates(ILittleEndianInput in1)
		{
			this.field_1_row = in1.ReadUShort();
			this.field_2_col = in1.ReadUShort();
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0001242D File Offset: 0x0001062D
		protected void WriteCoordinates(ILittleEndianOutput out1)
		{
			out1.WriteShort(this.field_1_row);
			out1.WriteShort(this.field_2_col);
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00012447 File Offset: 0x00010647
		protected void WriteCoordinates(byte[] array, int offset)
		{
			LittleEndian.PutUShort(array, offset, this.field_1_row);
			LittleEndian.PutUShort(array, offset + 2, this.field_2_col);
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x00012465 File Offset: 0x00010665
		// (set) Token: 0x060004C9 RID: 1225 RVA: 0x0001246D File Offset: 0x0001066D
		public int Row
		{
			get
			{
				return this.field_1_row;
			}
			set
			{
				this.field_1_row = value;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060004CA RID: 1226 RVA: 0x00012476 File Offset: 0x00010676
		public int RowAsInt
		{
			get
			{
				return this.field_1_row;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060004CB RID: 1227 RVA: 0x0001247E File Offset: 0x0001067E
		// (set) Token: 0x060004CC RID: 1228 RVA: 0x00012490 File Offset: 0x00010690
		public bool IsRowRelative
		{
			get
			{
				return RefPtgBase.rowRelative.IsSet(this.field_2_col);
			}
			set
			{
				this.field_2_col = RefPtgBase.rowRelative.SetBoolean(this.field_2_col, value);
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x000124A9 File Offset: 0x000106A9
		// (set) Token: 0x060004CE RID: 1230 RVA: 0x000124BB File Offset: 0x000106BB
		public bool IsColRelative
		{
			get
			{
				return RefPtgBase.colRelative.IsSet(this.field_2_col);
			}
			set
			{
				this.field_2_col = RefPtgBase.colRelative.SetBoolean(this.field_2_col, value);
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x000124D4 File Offset: 0x000106D4
		// (set) Token: 0x060004D0 RID: 1232 RVA: 0x000124DC File Offset: 0x000106DC
		public int ColumnRawX
		{
			get
			{
				return this.field_2_col;
			}
			set
			{
				this.field_2_col = value;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x000124E5 File Offset: 0x000106E5
		// (set) Token: 0x060004D2 RID: 1234 RVA: 0x000124F7 File Offset: 0x000106F7
		public int Column
		{
			get
			{
				return RefPtgBase.column.GetValue(this.field_2_col);
			}
			set
			{
				this.field_2_col = RefPtgBase.column.SetValue(this.field_2_col, value);
			}
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00012510 File Offset: 0x00010710
		public string FormatReferenceAsString()
		{
			CellReference cellReference = new CellReference(this.Row, this.Column, !this.IsRowRelative, !this.IsColRelative);
			return cellReference.FormatAsString();
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x00012547 File Offset: 0x00010747
		public override byte DefaultOperandClass
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x04000394 RID: 916
		private int field_1_row;

		// Token: 0x04000395 RID: 917
		private int field_2_col;

		// Token: 0x04000396 RID: 918
		private static BitField rowRelative = BitFieldFactory.GetInstance(32768);

		// Token: 0x04000397 RID: 919
		private static BitField colRelative = BitFieldFactory.GetInstance(16384);

		// Token: 0x04000398 RID: 920
		private static BitField column = BitFieldFactory.GetInstance(16383);
	}
}
