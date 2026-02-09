using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000076 RID: 118
	public abstract class CellRecord : StandardRecord, CellValueRecordInterface, IComparable
	{
		// Token: 0x060003AC RID: 940 RVA: 0x00009375 File Offset: 0x00007575
		protected CellRecord()
		{
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0000937D File Offset: 0x0000757D
		protected CellRecord(RecordInputStream in1)
		{
			this._rowIndex = in1.ReadUShort();
			this._columnIndex = in1.ReadUShort();
			this._formatIndex = in1.ReadUShort();
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060003AE RID: 942 RVA: 0x000093A9 File Offset: 0x000075A9
		// (set) Token: 0x060003AF RID: 943 RVA: 0x000093B1 File Offset: 0x000075B1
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

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060003B0 RID: 944 RVA: 0x000093BA File Offset: 0x000075BA
		// (set) Token: 0x060003B1 RID: 945 RVA: 0x000093C2 File Offset: 0x000075C2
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

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x000093CB File Offset: 0x000075CB
		// (set) Token: 0x060003B3 RID: 947 RVA: 0x000093D4 File Offset: 0x000075D4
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

		// Token: 0x060003B4 RID: 948 RVA: 0x000093E0 File Offset: 0x000075E0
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

		// Token: 0x060003B5 RID: 949 RVA: 0x00009454 File Offset: 0x00007654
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

		// Token: 0x060003B6 RID: 950
		protected abstract void AppendValueText(StringBuilder sb);

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060003B7 RID: 951
		protected abstract string RecordName { get; }

		// Token: 0x060003B8 RID: 952
		protected abstract void SerializeValue(LittleEndianOutput out1);

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060003B9 RID: 953
		protected abstract int ValueDataSize { get; }

		// Token: 0x060003BA RID: 954 RVA: 0x00009531 File Offset: 0x00007731
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort(this.Row);
			out1.WriteShort(this.Column);
			out1.WriteShort((int)this.XFIndex);
			this.SerializeValue(out1);
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060003BB RID: 955 RVA: 0x0000955E File Offset: 0x0000775E
		protected override int DataSize
		{
			get
			{
				return 6 + this.ValueDataSize;
			}
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00009568 File Offset: 0x00007768
		protected void CopyBaseFields(CellRecord rec)
		{
			rec._rowIndex = this._rowIndex;
			rec._columnIndex = this._columnIndex;
			rec._formatIndex = this._formatIndex;
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00009590 File Offset: 0x00007790
		public override bool Equals(object obj)
		{
			if (!(obj is CellValueRecordInterface))
			{
				return false;
			}
			CellValueRecordInterface cellValueRecordInterface = (CellValueRecordInterface)obj;
			return this.Row == cellValueRecordInterface.Row && this.Column == cellValueRecordInterface.Column;
		}

		// Token: 0x040001B2 RID: 434
		private int _rowIndex;

		// Token: 0x040001B3 RID: 435
		private int _columnIndex;

		// Token: 0x040001B4 RID: 436
		private int _formatIndex;
	}
}
