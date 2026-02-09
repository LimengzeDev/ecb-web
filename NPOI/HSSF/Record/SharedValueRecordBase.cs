using System;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001AE RID: 430
	public abstract class SharedValueRecordBase : StandardRecord
	{
		// Token: 0x06000E56 RID: 3670 RVA: 0x0003873B File Offset: 0x0003693B
		protected SharedValueRecordBase(CellRangeAddress8Bit range)
		{
			this._range = range;
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x0003874A File Offset: 0x0003694A
		protected SharedValueRecordBase() : this(new CellRangeAddress8Bit(0, 0, 0, 0))
		{
		}

		// Token: 0x06000E58 RID: 3672 RVA: 0x0003875B File Offset: 0x0003695B
		public SharedValueRecordBase(RecordInputStream in1)
		{
			this._range = new CellRangeAddress8Bit(in1);
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000E59 RID: 3673 RVA: 0x0003876F File Offset: 0x0003696F
		public CellRangeAddress8Bit Range
		{
			get
			{
				return this._range;
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000E5A RID: 3674 RVA: 0x00038777 File Offset: 0x00036977
		public virtual int FirstRow
		{
			get
			{
				return this._range.FirstRow;
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000E5B RID: 3675 RVA: 0x00038784 File Offset: 0x00036984
		public virtual int LastRow
		{
			get
			{
				return this._range.LastRow;
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000E5C RID: 3676 RVA: 0x00038791 File Offset: 0x00036991
		public virtual int FirstColumn
		{
			get
			{
				return (int)((short)this._range.FirstColumn);
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000E5D RID: 3677 RVA: 0x0003879F File Offset: 0x0003699F
		public virtual int LastColumn
		{
			get
			{
				return (int)((short)this._range.LastColumn);
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000E5E RID: 3678 RVA: 0x000387AD File Offset: 0x000369AD
		protected override int DataSize
		{
			get
			{
				return 6 + this.ExtraDataSize;
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000E5F RID: 3679
		protected abstract int ExtraDataSize { get; }

		// Token: 0x06000E60 RID: 3680
		protected abstract void SerializeExtraData(ILittleEndianOutput out1);

		// Token: 0x06000E61 RID: 3681 RVA: 0x000387B7 File Offset: 0x000369B7
		public override void Serialize(ILittleEndianOutput out1)
		{
			this._range.Serialize(out1);
			this.SerializeExtraData(out1);
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x000387CC File Offset: 0x000369CC
		public bool IsInRange(int rowIx, int colIx)
		{
			CellRangeAddress8Bit range = this._range;
			return range.FirstRow <= rowIx && range.LastRow >= rowIx && range.FirstColumn <= colIx && range.LastColumn >= colIx;
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x0003880C File Offset: 0x00036A0C
		public bool IsFirstCell(int rowIx, int colIx)
		{
			CellRangeAddress8Bit range = this.Range;
			return range.FirstRow == rowIx && range.FirstColumn == colIx;
		}

		// Token: 0x04000867 RID: 2151
		private CellRangeAddress8Bit _range;
	}
}
