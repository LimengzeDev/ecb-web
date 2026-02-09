using System;
using NPOI.SS.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000186 RID: 390
	public abstract class SharedValueRecordBase : StandardRecord
	{
		// Token: 0x06000E6C RID: 3692 RVA: 0x000250B0 File Offset: 0x000232B0
		protected SharedValueRecordBase(CellRangeAddress8Bit range)
		{
			this._range = range;
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x000250BF File Offset: 0x000232BF
		protected SharedValueRecordBase() : this(new CellRangeAddress8Bit(0, 0, 0, 0))
		{
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x000250D0 File Offset: 0x000232D0
		public SharedValueRecordBase(RecordInputStream in1)
		{
			this._range = new CellRangeAddress8Bit(in1);
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06000E6F RID: 3695 RVA: 0x000250E4 File Offset: 0x000232E4
		public CellRangeAddress8Bit Range
		{
			get
			{
				return this._range;
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06000E70 RID: 3696 RVA: 0x000250EC File Offset: 0x000232EC
		public virtual int FirstRow
		{
			get
			{
				return this._range.FirstRow;
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06000E71 RID: 3697 RVA: 0x000250F9 File Offset: 0x000232F9
		public virtual int LastRow
		{
			get
			{
				return this._range.LastRow;
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06000E72 RID: 3698 RVA: 0x00025106 File Offset: 0x00023306
		public virtual int FirstColumn
		{
			get
			{
				return (int)((short)this._range.FirstColumn);
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06000E73 RID: 3699 RVA: 0x00025114 File Offset: 0x00023314
		public virtual int LastColumn
		{
			get
			{
				return (int)((short)this._range.LastColumn);
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06000E74 RID: 3700 RVA: 0x00025122 File Offset: 0x00023322
		protected override int DataSize
		{
			get
			{
				return CellRangeAddress8Bit.ENCODED_SIZE + this.ExtraDataSize;
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06000E75 RID: 3701
		protected abstract int ExtraDataSize { get; }

		// Token: 0x06000E76 RID: 3702
		protected abstract void SerializeExtraData(LittleEndianOutput out1);

		// Token: 0x06000E77 RID: 3703 RVA: 0x00025130 File Offset: 0x00023330
		public override void Serialize(LittleEndianOutput out1)
		{
			this._range.Serialize(out1);
			this.SerializeExtraData(out1);
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x00025148 File Offset: 0x00023348
		public bool IsInRange(int rowIx, int colIx)
		{
			CellRangeAddress8Bit range = this._range;
			return range.FirstRow <= rowIx && range.LastRow >= rowIx && range.FirstColumn <= colIx && range.LastColumn >= colIx;
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x00025188 File Offset: 0x00023388
		public bool IsFirstCell(int rowIx, int colIx)
		{
			CellRangeAddress8Bit range = this.Range;
			return range.FirstRow == rowIx && range.FirstColumn == colIx;
		}

		// Token: 0x0400058E RID: 1422
		private CellRangeAddress8Bit _range;
	}
}
