using System;
using NPOI.HSSF.Record;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020000CD RID: 205
	[Serializable]
	public abstract class AreaPtgBase : OperandPtg, AreaI
	{
		// Token: 0x06000478 RID: 1144 RVA: 0x000119E4 File Offset: 0x0000FBE4
		protected Exception NotImplemented()
		{
			return new NotImplementedException("Coding Error: This method should never be called. This ptg should be Converted");
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x000119F0 File Offset: 0x0000FBF0
		protected AreaPtgBase()
		{
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x000119F8 File Offset: 0x0000FBF8
		protected AreaPtgBase(string arearef) : this(new AreaReference(arearef))
		{
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00011A08 File Offset: 0x0000FC08
		protected AreaPtgBase(AreaReference ar)
		{
			CellReference firstCell = ar.FirstCell;
			CellReference lastCell = ar.LastCell;
			this.FirstRow = firstCell.Row;
			this.FirstColumn = (int)((firstCell.Col == -1) ? 0 : firstCell.Col);
			this.LastRow = lastCell.Row;
			this.LastColumn = (int)((lastCell.Col == -1) ? 255 : lastCell.Col);
			this.IsFirstColRelative = !firstCell.IsColAbsolute;
			this.IsLastColRelative = !lastCell.IsColAbsolute;
			this.IsFirstRowRelative = !firstCell.IsRowAbsolute;
			this.IsLastRowRelative = !lastCell.IsRowAbsolute;
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00011AB4 File Offset: 0x0000FCB4
		protected AreaPtgBase(int firstRow, int lastRow, int firstColumn, int lastColumn, bool firstRowRelative, bool lastRowRelative, bool firstColRelative, bool lastColRelative)
		{
			if (lastRow >= firstRow)
			{
				this.FirstRow = firstRow;
				this.LastRow = lastRow;
				this.IsFirstRowRelative = firstRowRelative;
				this.IsLastRowRelative = lastRowRelative;
			}
			else
			{
				this.FirstRow = lastRow;
				this.LastRow = firstRow;
				this.IsFirstRowRelative = lastRowRelative;
				this.IsLastRowRelative = firstRowRelative;
			}
			if (lastColumn >= firstColumn)
			{
				this.FirstColumn = firstColumn;
				this.LastColumn = lastColumn;
				this.IsFirstColRelative = firstColRelative;
				this.IsLastColRelative = lastColRelative;
				return;
			}
			this.FirstColumn = lastColumn;
			this.LastColumn = firstColumn;
			this.IsFirstColRelative = lastColRelative;
			this.IsLastColRelative = firstColRelative;
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00011B4D File Offset: 0x0000FD4D
		protected void ReadCoordinates(ILittleEndianInput in1)
		{
			this.field_1_first_row = in1.ReadUShort();
			this.field_2_last_row = in1.ReadUShort();
			this.field_3_first_column = in1.ReadUShort();
			this.field_4_last_column = in1.ReadUShort();
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00011B7F File Offset: 0x0000FD7F
		protected void WriteCoordinates(ILittleEndianOutput out1)
		{
			out1.WriteShort(this.field_1_first_row);
			out1.WriteShort(this.field_2_last_row);
			out1.WriteShort(this.field_3_first_column);
			out1.WriteShort(this.field_4_last_column);
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00011BB1 File Offset: 0x0000FDB1
		protected void WriteCoordinates(byte[] array, int offset)
		{
			LittleEndian.PutUShort(array, offset, this.field_1_first_row);
			LittleEndian.PutUShort(array, offset + 2, this.field_2_last_row);
			LittleEndian.PutUShort(array, offset + 4, this.field_3_first_column);
			LittleEndian.PutUShort(array, offset + 6, this.field_4_last_column);
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00011BED File Offset: 0x0000FDED
		protected AreaPtgBase(RecordInputStream in1)
		{
			this.field_1_first_row = in1.ReadUShort();
			this.field_2_last_row = in1.ReadUShort();
			this.field_3_first_column = in1.ReadUShort();
			this.field_4_last_column = in1.ReadUShort();
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x00011C25 File Offset: 0x0000FE25
		// (set) Token: 0x06000482 RID: 1154 RVA: 0x00011C2D File Offset: 0x0000FE2D
		public virtual int FirstRow
		{
			get
			{
				return this.field_1_first_row;
			}
			set
			{
				this.field_1_first_row = value;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x00011C36 File Offset: 0x0000FE36
		// (set) Token: 0x06000484 RID: 1156 RVA: 0x00011C3E File Offset: 0x0000FE3E
		public virtual int LastRow
		{
			get
			{
				return this.field_2_last_row;
			}
			set
			{
				this.field_2_last_row = value;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x00011C47 File Offset: 0x0000FE47
		// (set) Token: 0x06000486 RID: 1158 RVA: 0x00011C59 File Offset: 0x0000FE59
		public virtual int FirstColumn
		{
			get
			{
				return AreaPtgBase.columnMask.GetValue(this.field_3_first_column);
			}
			set
			{
				this.field_3_first_column = AreaPtgBase.columnMask.SetValue(this.field_3_first_column, value);
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x00011C72 File Offset: 0x0000FE72
		// (set) Token: 0x06000488 RID: 1160 RVA: 0x00011C84 File Offset: 0x0000FE84
		public virtual bool IsFirstRowRelative
		{
			get
			{
				return AreaPtgBase.rowRelative.IsSet(this.field_3_first_column);
			}
			set
			{
				this.field_3_first_column = AreaPtgBase.rowRelative.SetBoolean(this.field_3_first_column, value);
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x00011C9D File Offset: 0x0000FE9D
		// (set) Token: 0x0600048A RID: 1162 RVA: 0x00011CAF File Offset: 0x0000FEAF
		public virtual bool IsFirstColRelative
		{
			get
			{
				return AreaPtgBase.colRelative.IsSet(this.field_3_first_column);
			}
			set
			{
				this.field_3_first_column = AreaPtgBase.colRelative.SetBoolean(this.field_3_first_column, value);
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x00011CC8 File Offset: 0x0000FEC8
		// (set) Token: 0x0600048C RID: 1164 RVA: 0x00011CDA File Offset: 0x0000FEDA
		public virtual int LastColumn
		{
			get
			{
				return AreaPtgBase.columnMask.GetValue(this.field_4_last_column);
			}
			set
			{
				this.field_4_last_column = AreaPtgBase.columnMask.SetValue(this.field_4_last_column, value);
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x00011CF3 File Offset: 0x0000FEF3
		public virtual short LastColumnRaw
		{
			get
			{
				return (short)this.field_4_last_column;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x00011CFC File Offset: 0x0000FEFC
		// (set) Token: 0x0600048F RID: 1167 RVA: 0x00011D0E File Offset: 0x0000FF0E
		public virtual bool IsLastRowRelative
		{
			get
			{
				return AreaPtgBase.rowRelative.IsSet(this.field_4_last_column);
			}
			set
			{
				this.field_4_last_column = AreaPtgBase.rowRelative.SetBoolean(this.field_4_last_column, value);
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x00011D27 File Offset: 0x0000FF27
		// (set) Token: 0x06000491 RID: 1169 RVA: 0x00011D39 File Offset: 0x0000FF39
		public virtual bool IsLastColRelative
		{
			get
			{
				return AreaPtgBase.colRelative.IsSet(this.field_4_last_column);
			}
			set
			{
				this.field_4_last_column = AreaPtgBase.colRelative.SetBoolean(this.field_4_last_column, value);
			}
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00011D52 File Offset: 0x0000FF52
		public void SetLastColumnRaw(short column)
		{
			this.field_4_last_column = (int)column;
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00011D5B File Offset: 0x0000FF5B
		public override string ToFormulaString()
		{
			return this.FormatReferenceAsString();
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x00011D63 File Offset: 0x0000FF63
		public override byte DefaultOperandClass
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00011D68 File Offset: 0x0000FF68
		protected string FormatReferenceAsString()
		{
			CellReference cellReference = new CellReference(this.FirstRow, this.FirstColumn, !this.IsFirstRowRelative, !this.IsFirstColRelative);
			CellReference cellReference2 = new CellReference(this.LastRow, this.LastColumn, !this.IsLastRowRelative, !this.IsLastColRelative);
			if (AreaReference.IsWholeColumnReference(cellReference, cellReference2))
			{
				return new AreaReference(cellReference, cellReference2).FormatAsString();
			}
			return cellReference.FormatAsString() + ":" + cellReference2.FormatAsString();
		}

		// Token: 0x04000385 RID: 901
		private int field_1_first_row;

		// Token: 0x04000386 RID: 902
		private int field_2_last_row;

		// Token: 0x04000387 RID: 903
		private int field_3_first_column;

		// Token: 0x04000388 RID: 904
		private int field_4_last_column;

		// Token: 0x04000389 RID: 905
		private static BitField rowRelative = BitFieldFactory.GetInstance(32768);

		// Token: 0x0400038A RID: 906
		private static BitField colRelative = BitFieldFactory.GetInstance(16384);

		// Token: 0x0400038B RID: 907
		private static BitField columnMask = BitFieldFactory.GetInstance(16383);
	}
}
