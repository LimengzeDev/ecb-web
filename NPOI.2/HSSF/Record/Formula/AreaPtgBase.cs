using System;
using NPOI.SS.Util;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x0200003A RID: 58
	[Serializable]
	public abstract class AreaPtgBase : OperandPtg, AreaI
	{
		// Token: 0x0600019C RID: 412 RVA: 0x00004DC4 File Offset: 0x00002FC4
		protected Exception NotImplemented()
		{
			return new NotImplementedException("Coding Error: This method should never be called. This ptg should be Converted");
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00004DD0 File Offset: 0x00002FD0
		protected AreaPtgBase()
		{
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00004DD8 File Offset: 0x00002FD8
		protected AreaPtgBase(string arearef)
		{
			AreaReference areaReference = new AreaReference(arearef);
			CellReference firstCell = areaReference.FirstCell;
			CellReference lastCell = areaReference.LastCell;
			this.FirstRow = firstCell.Row;
			this.FirstColumn = (int)firstCell.Col;
			this.LastRow = lastCell.Row;
			this.LastColumn = (int)lastCell.Col;
			this.IsFirstColRelative = !firstCell.IsColAbsolute;
			this.IsLastColRelative = !lastCell.IsColAbsolute;
			this.IsFirstRowRelative = !firstCell.IsRowAbsolute;
			this.IsLastRowRelative = !lastCell.IsRowAbsolute;
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00004E6C File Offset: 0x0000306C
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

		// Token: 0x060001A0 RID: 416 RVA: 0x00004F18 File Offset: 0x00003118
		protected AreaPtgBase(int firstRow, int lastRow, int firstColumn, int lastColumn, bool firstRowRelative, bool lastRowRelative, bool firstColRelative, bool lastColRelative)
		{
			AreaPtgBase.CheckColumnBounds(firstColumn);
			AreaPtgBase.CheckColumnBounds(lastColumn);
			AreaPtgBase.CheckRowBounds(firstRow);
			AreaPtgBase.CheckRowBounds(lastRow);
			this.FirstRow = firstRow;
			this.LastRow = lastRow;
			this.FirstColumn = firstColumn;
			this.LastColumn = lastColumn;
			this.IsFirstRowRelative = firstRowRelative;
			this.IsLastRowRelative = lastRowRelative;
			this.IsFirstColRelative = firstColRelative;
			this.IsLastColRelative = lastColRelative;
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00004F81 File Offset: 0x00003181
		protected void ReadCoordinates(LittleEndianInput in1)
		{
			this.field_1_first_row = in1.ReadUShort();
			this.field_2_last_row = in1.ReadUShort();
			this.field_3_first_column = in1.ReadUShort();
			this.field_4_last_column = in1.ReadUShort();
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00004FB3 File Offset: 0x000031B3
		protected void WriteCoordinates(LittleEndianOutput out1)
		{
			out1.WriteShort(this.field_1_first_row);
			out1.WriteShort(this.field_2_last_row);
			out1.WriteShort(this.field_3_first_column);
			out1.WriteShort(this.field_4_last_column);
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00004FE5 File Offset: 0x000031E5
		protected void WriteCoordinates(byte[] array, int offset)
		{
			LittleEndian.PutUShort(array, offset, this.field_1_first_row);
			LittleEndian.PutUShort(array, offset + 2, this.field_2_last_row);
			LittleEndian.PutUShort(array, offset + 4, this.field_3_first_column);
			LittleEndian.PutUShort(array, offset + 6, this.field_4_last_column);
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00005021 File Offset: 0x00003221
		private static void CheckColumnBounds(int colIx)
		{
			if ((colIx & 255) != colIx)
			{
				throw new ArgumentException("colIx (" + colIx + ") Is out of range");
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00005048 File Offset: 0x00003248
		private static void CheckRowBounds(int rowIx)
		{
			if ((rowIx & 65535) != rowIx)
			{
				throw new ArgumentException("rowIx (" + rowIx + ") Is out of range");
			}
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000506F File Offset: 0x0000326F
		protected AreaPtgBase(RecordInputStream in1)
		{
			this.field_1_first_row = in1.ReadUShort();
			this.field_2_last_row = in1.ReadUShort();
			this.field_3_first_column = in1.ReadUShort();
			this.field_4_last_column = in1.ReadUShort();
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x000050A7 File Offset: 0x000032A7
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x000050AF File Offset: 0x000032AF
		public virtual int FirstRow
		{
			get
			{
				return this.field_1_first_row;
			}
			set
			{
				AreaPtgBase.CheckRowBounds(value);
				this.field_1_first_row = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x000050BE File Offset: 0x000032BE
		// (set) Token: 0x060001AA RID: 426 RVA: 0x000050C6 File Offset: 0x000032C6
		public virtual int LastRow
		{
			get
			{
				return this.field_2_last_row;
			}
			set
			{
				AreaPtgBase.CheckRowBounds(value);
				this.field_2_last_row = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001AB RID: 427 RVA: 0x000050D5 File Offset: 0x000032D5
		// (set) Token: 0x060001AC RID: 428 RVA: 0x000050E7 File Offset: 0x000032E7
		public virtual int FirstColumn
		{
			get
			{
				return AreaPtgBase.columnMask.GetValue(this.field_3_first_column);
			}
			set
			{
				AreaPtgBase.CheckColumnBounds(value);
				this.field_3_first_column = AreaPtgBase.columnMask.SetValue(this.field_3_first_column, value);
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001AD RID: 429 RVA: 0x00005106 File Offset: 0x00003306
		// (set) Token: 0x060001AE RID: 430 RVA: 0x00005118 File Offset: 0x00003318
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

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060001AF RID: 431 RVA: 0x00005131 File Offset: 0x00003331
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x00005143 File Offset: 0x00003343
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

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x0000515C File Offset: 0x0000335C
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x0000516E File Offset: 0x0000336E
		public virtual int LastColumn
		{
			get
			{
				return AreaPtgBase.columnMask.GetValue(this.field_4_last_column);
			}
			set
			{
				AreaPtgBase.CheckColumnBounds(value);
				this.field_4_last_column = AreaPtgBase.columnMask.SetValue(this.field_4_last_column, value);
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x0000518D File Offset: 0x0000338D
		public virtual short LastColumnRaw
		{
			get
			{
				return (short)this.field_4_last_column;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x00005196 File Offset: 0x00003396
		// (set) Token: 0x060001B5 RID: 437 RVA: 0x000051A8 File Offset: 0x000033A8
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

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x000051C1 File Offset: 0x000033C1
		// (set) Token: 0x060001B7 RID: 439 RVA: 0x000051D3 File Offset: 0x000033D3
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

		// Token: 0x060001B8 RID: 440 RVA: 0x000051EC File Offset: 0x000033EC
		public void SetLastColumnRaw(short column)
		{
			this.field_4_last_column = (int)column;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x000051F5 File Offset: 0x000033F5
		public override string ToFormulaString()
		{
			return this.FormatReferenceAsString();
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060001BA RID: 442 RVA: 0x000051FD File Offset: 0x000033FD
		public override byte DefaultOperandClass
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00005200 File Offset: 0x00003400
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

		// Token: 0x040000D2 RID: 210
		private int field_1_first_row;

		// Token: 0x040000D3 RID: 211
		private int field_2_last_row;

		// Token: 0x040000D4 RID: 212
		private int field_3_first_column;

		// Token: 0x040000D5 RID: 213
		private int field_4_last_column;

		// Token: 0x040000D6 RID: 214
		private static BitField rowRelative = BitFieldFactory.GetInstance(32768);

		// Token: 0x040000D7 RID: 215
		private static BitField colRelative = BitFieldFactory.GetInstance(16384);

		// Token: 0x040000D8 RID: 216
		private static BitField columnMask = BitFieldFactory.GetInstance(16383);
	}
}
