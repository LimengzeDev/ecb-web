using System;
using System.Text;
using NPOI.SS.Util;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000246 RID: 582
	public class TableRecord : SharedValueRecordBase
	{
		// Token: 0x06001554 RID: 5460 RVA: 0x00039888 File Offset: 0x00037A88
		public TableRecord(RecordInputStream in1) : base(in1)
		{
			this.field_5_flags = in1.ReadByte();
			this.field_6_res = in1.ReadByte();
			this.field_7_rowInputRow = (int)in1.ReadShort();
			this.field_8_colInputRow = (int)in1.ReadShort();
			this.field_9_rowInputCol = (int)in1.ReadShort();
			this.field_10_colInputCol = (int)in1.ReadShort();
		}

		// Token: 0x06001555 RID: 5461 RVA: 0x000398E4 File Offset: 0x00037AE4
		public TableRecord(CellRangeAddress8Bit range) : base(range)
		{
			this.field_6_res = 0;
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06001556 RID: 5462 RVA: 0x000398F4 File Offset: 0x00037AF4
		// (set) Token: 0x06001557 RID: 5463 RVA: 0x000398FC File Offset: 0x00037AFC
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

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06001558 RID: 5464 RVA: 0x00039905 File Offset: 0x00037B05
		// (set) Token: 0x06001559 RID: 5465 RVA: 0x0003990D File Offset: 0x00037B0D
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

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x0600155A RID: 5466 RVA: 0x00039916 File Offset: 0x00037B16
		// (set) Token: 0x0600155B RID: 5467 RVA: 0x0003991E File Offset: 0x00037B1E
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

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x0600155C RID: 5468 RVA: 0x00039927 File Offset: 0x00037B27
		// (set) Token: 0x0600155D RID: 5469 RVA: 0x0003992F File Offset: 0x00037B2F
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

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x0600155E RID: 5470 RVA: 0x00039938 File Offset: 0x00037B38
		// (set) Token: 0x0600155F RID: 5471 RVA: 0x00039940 File Offset: 0x00037B40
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

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06001560 RID: 5472 RVA: 0x00039949 File Offset: 0x00037B49
		// (set) Token: 0x06001561 RID: 5473 RVA: 0x0003995B File Offset: 0x00037B5B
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

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06001562 RID: 5474 RVA: 0x00039974 File Offset: 0x00037B74
		// (set) Token: 0x06001563 RID: 5475 RVA: 0x00039986 File Offset: 0x00037B86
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

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06001564 RID: 5476 RVA: 0x0003999F File Offset: 0x00037B9F
		// (set) Token: 0x06001565 RID: 5477 RVA: 0x000399B1 File Offset: 0x00037BB1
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

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06001566 RID: 5478 RVA: 0x000399CA File Offset: 0x00037BCA
		// (set) Token: 0x06001567 RID: 5479 RVA: 0x000399DC File Offset: 0x00037BDC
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

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06001568 RID: 5480 RVA: 0x000399F5 File Offset: 0x00037BF5
		// (set) Token: 0x06001569 RID: 5481 RVA: 0x00039A07 File Offset: 0x00037C07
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

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x0600156A RID: 5482 RVA: 0x00039A20 File Offset: 0x00037C20
		public override short Sid
		{
			get
			{
				return 566;
			}
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x0600156B RID: 5483 RVA: 0x00039A27 File Offset: 0x00037C27
		protected override int ExtraDataSize
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x0600156C RID: 5484 RVA: 0x00039A2C File Offset: 0x00037C2C
		protected override void SerializeExtraData(LittleEndianOutput out1)
		{
			out1.WriteByte(this.field_5_flags);
			out1.WriteByte(this.field_6_res);
			out1.WriteShort(this.field_7_rowInputRow);
			out1.WriteShort(this.field_8_colInputRow);
			out1.WriteShort(this.field_9_rowInputCol);
			out1.WriteShort(this.field_10_colInputCol);
		}

		// Token: 0x0600156D RID: 5485 RVA: 0x00039A84 File Offset: 0x00037C84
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

		// Token: 0x0600156E RID: 5486 RVA: 0x00039BB0 File Offset: 0x00037DB0
		private static CellReference cr(int rowIx, int colIxAndFlags)
		{
			int pCol = colIxAndFlags & 255;
			bool pAbsRow = (colIxAndFlags & 32768) == 0;
			bool pAbsCol = (colIxAndFlags & 16384) == 0;
			return new CellReference(rowIx, pCol, pAbsRow, pAbsCol);
		}

		// Token: 0x0400096E RID: 2414
		public const short sid = 566;

		// Token: 0x0400096F RID: 2415
		private static BitField alwaysCalc = BitFieldFactory.GetInstance(1);

		// Token: 0x04000970 RID: 2416
		private static BitField calcOnOpen = BitFieldFactory.GetInstance(2);

		// Token: 0x04000971 RID: 2417
		private static BitField rowOrColInpCell = BitFieldFactory.GetInstance(4);

		// Token: 0x04000972 RID: 2418
		private static BitField oneOrTwoVar = BitFieldFactory.GetInstance(8);

		// Token: 0x04000973 RID: 2419
		private static BitField rowDeleted = BitFieldFactory.GetInstance(16);

		// Token: 0x04000974 RID: 2420
		private static BitField colDeleted = BitFieldFactory.GetInstance(32);

		// Token: 0x04000975 RID: 2421
		private int field_5_flags;

		// Token: 0x04000976 RID: 2422
		private int field_6_res;

		// Token: 0x04000977 RID: 2423
		private int field_7_rowInputRow;

		// Token: 0x04000978 RID: 2424
		private int field_8_colInputRow;

		// Token: 0x04000979 RID: 2425
		private int field_9_rowInputCol;

		// Token: 0x0400097A RID: 2426
		private int field_10_colInputCol;
	}
}
