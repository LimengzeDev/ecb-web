using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001BB RID: 443
	public abstract class CellRecord : StandardRecord, CellValueRecordInterface, IComparable
	{
		// Token: 0x06000EC4 RID: 3780 RVA: 0x00039543 File Offset: 0x00037743
		protected CellRecord()
		{
		}

		// Token: 0x06000EC5 RID: 3781 RVA: 0x0003954B File Offset: 0x0003774B
		protected CellRecord(RecordInputStream in1)
		{
			this._rowIndex = in1.ReadUShort();
			this._columnIndex = in1.ReadUShort();
			this._formatIndex = in1.ReadUShort();
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000EC6 RID: 3782 RVA: 0x00039577 File Offset: 0x00037777
		// (set) Token: 0x06000EC7 RID: 3783 RVA: 0x0003957F File Offset: 0x0003777F
		public int Row
		{
			get
			{
				return this._rowIndex;
			}
			set
			{
				this._rowIndex = value;
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000EC8 RID: 3784 RVA: 0x00039588 File Offset: 0x00037788
		// (set) Token: 0x06000EC9 RID: 3785 RVA: 0x00039590 File Offset: 0x00037790
		public int Column
		{
			get
			{
				return this._columnIndex;
			}
			set
			{
				this._columnIndex = value;
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000ECA RID: 3786 RVA: 0x00039599 File Offset: 0x00037799
		// (set) Token: 0x06000ECB RID: 3787 RVA: 0x000395A2 File Offset: 0x000377A2
		public short XFIndex
		{
			get
			{
				return (short)this._formatIndex;
			}
			set
			{
				this._formatIndex = (int)value;
			}
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x000395AC File Offset: 0x000377AC
		public int CompareTo(object obj)
		{
			CellValueRecordInterface cellValueRecordInterface = (CellValueRecordInterface)obj;
			if (this.Row == cellValueRecordInterface.Row && this.Column == cellValueRecordInterface.Column)
			{
				return 0;
			}
			if (this.Row < cellValueRecordInterface.Row)
			{
				return -1;
			}
			if (this.Row > cellValueRecordInterface.Row)
			{
				return 1;
			}
			if (this.Column < cellValueRecordInterface.Column)
			{
				return -1;
			}
			if (this.Column > cellValueRecordInterface.Column)
			{
				return 1;
			}
			return -1;
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x00039620 File Offset: 0x00037820
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string recordName = this.RecordName;
			stringBuilder.Append("[").Append(recordName).Append("]\n");
			stringBuilder.Append("    .row    = ").Append(HexDump.ShortToHex(this.Row)).Append("\n");
			stringBuilder.Append("    .col    = ").Append(HexDump.ShortToHex(this.Column)).Append("\n");
			stringBuilder.Append("    .xfindex= ").Append(HexDump.ShortToHex((int)this.XFIndex)).Append("\n");
			this.AppendValueText(stringBuilder);
			stringBuilder.Append("\n");
			stringBuilder.Append("[/").Append(recordName).Append("]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000ECE RID: 3790
		protected abstract void AppendValueText(StringBuilder sb);

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000ECF RID: 3791
		protected abstract string RecordName { get; }

		// Token: 0x06000ED0 RID: 3792
		protected abstract void SerializeValue(ILittleEndianOutput out1);

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000ED1 RID: 3793
		protected abstract int ValueDataSize { get; }

		// Token: 0x06000ED2 RID: 3794 RVA: 0x000396FD File Offset: 0x000378FD
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this.Row);
			out1.WriteShort(this.Column);
			out1.WriteShort((int)this.XFIndex);
			this.SerializeValue(out1);
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000ED3 RID: 3795 RVA: 0x0003972A File Offset: 0x0003792A
		protected override int DataSize
		{
			get
			{
				return 6 + this.ValueDataSize;
			}
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x00039734 File Offset: 0x00037934
		protected void CopyBaseFields(CellRecord rec)
		{
			rec._rowIndex = this._rowIndex;
			rec._columnIndex = this._columnIndex;
			rec._formatIndex = this._formatIndex;
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x0003975C File Offset: 0x0003795C
		public override bool Equals(object obj)
		{
			if (!(obj is CellValueRecordInterface))
			{
				return false;
			}
			CellValueRecordInterface cellValueRecordInterface = (CellValueRecordInterface)obj;
			return this.Row == cellValueRecordInterface.Row && this.Column == cellValueRecordInterface.Column;
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x00039799 File Offset: 0x00037999
		public override int GetHashCode()
		{
			return this.Row ^ this.Column;
		}

		// Token: 0x040008AD RID: 2221
		private int _rowIndex;

		// Token: 0x040008AE RID: 2222
		private int _columnIndex;

		// Token: 0x040008AF RID: 2223
		private int _formatIndex;
	}
}
