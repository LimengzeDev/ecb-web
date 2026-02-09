using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000117 RID: 279
	public class BlankRecord : StandardRecord, CellValueRecordInterface, IComparable
	{
		// Token: 0x060009B2 RID: 2482 RVA: 0x000169A0 File Offset: 0x00014BA0
		public BlankRecord()
		{
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x000169A8 File Offset: 0x00014BA8
		public BlankRecord(RecordInputStream in1)
		{
			this.field_1_row = in1.ReadUShort();
			this.field_2_col = (int)in1.ReadShort();
			this.field_3_xf = in1.ReadShort();
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x060009B4 RID: 2484 RVA: 0x000169D4 File Offset: 0x00014BD4
		// (set) Token: 0x060009B5 RID: 2485 RVA: 0x000169DC File Offset: 0x00014BDC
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

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x060009B6 RID: 2486 RVA: 0x000169E5 File Offset: 0x00014BE5
		// (set) Token: 0x060009B7 RID: 2487 RVA: 0x000169ED File Offset: 0x00014BED
		public int Column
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

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x060009B9 RID: 2489 RVA: 0x000169FF File Offset: 0x00014BFF
		// (set) Token: 0x060009B8 RID: 2488 RVA: 0x000169F6 File Offset: 0x00014BF6
		public short XFIndex
		{
			get
			{
				return this.field_3_xf;
			}
			set
			{
				this.field_3_xf = value;
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x060009BA RID: 2490 RVA: 0x00016A07 File Offset: 0x00014C07
		public override short Sid
		{
			get
			{
				return 513;
			}
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x00016A10 File Offset: 0x00014C10
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[BLANK]\n");
			stringBuilder.Append("row       = ").Append(HexDump.ShortToHex(this.Row)).Append("\n");
			stringBuilder.Append("col       = ").Append(HexDump.ShortToHex(this.Column)).Append("\n");
			stringBuilder.Append("xf        = ").Append(HexDump.ShortToHex((int)this.XFIndex)).Append("\n");
			stringBuilder.Append("[/BLANK]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x060009BC RID: 2492 RVA: 0x00016AB3 File Offset: 0x00014CB3
		protected override int DataSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x00016AB6 File Offset: 0x00014CB6
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort(this.Row);
			out1.WriteShort(this.Column);
			out1.WriteShort((int)this.XFIndex);
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x00016ADC File Offset: 0x00014CDC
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

		// Token: 0x060009BF RID: 2495 RVA: 0x00016B50 File Offset: 0x00014D50
		public override object Clone()
		{
			return new BlankRecord
			{
				field_1_row = this.field_1_row,
				field_2_col = this.field_2_col,
				field_3_xf = this.field_3_xf
			};
		}

		// Token: 0x040003EF RID: 1007
		public const short sid = 513;

		// Token: 0x040003F0 RID: 1008
		private int field_1_row;

		// Token: 0x040003F1 RID: 1009
		private int field_2_col;

		// Token: 0x040003F2 RID: 1010
		private short field_3_xf;
	}
}
