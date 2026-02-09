using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001B7 RID: 439
	public class BlankRecord : StandardRecord, CellValueRecordInterface, IComparable
	{
		// Token: 0x06000E98 RID: 3736 RVA: 0x00038F24 File Offset: 0x00037124
		public BlankRecord()
		{
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x00038F2C File Offset: 0x0003712C
		public BlankRecord(RecordInputStream in1)
		{
			this.field_1_row = in1.ReadUShort();
			this.field_2_col = (int)in1.ReadShort();
			this.field_3_xf = in1.ReadShort();
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000E9A RID: 3738 RVA: 0x00038F58 File Offset: 0x00037158
		// (set) Token: 0x06000E9B RID: 3739 RVA: 0x00038F60 File Offset: 0x00037160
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

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000E9C RID: 3740 RVA: 0x00038F69 File Offset: 0x00037169
		// (set) Token: 0x06000E9D RID: 3741 RVA: 0x00038F71 File Offset: 0x00037171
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

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000E9F RID: 3743 RVA: 0x00038F83 File Offset: 0x00037183
		// (set) Token: 0x06000E9E RID: 3742 RVA: 0x00038F7A File Offset: 0x0003717A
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

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000EA0 RID: 3744 RVA: 0x00038F8B File Offset: 0x0003718B
		public override short Sid
		{
			get
			{
				return 513;
			}
		}

		// Token: 0x06000EA1 RID: 3745 RVA: 0x00038F94 File Offset: 0x00037194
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

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000EA2 RID: 3746 RVA: 0x00039037 File Offset: 0x00037237
		protected override int DataSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x06000EA3 RID: 3747 RVA: 0x0003903A File Offset: 0x0003723A
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this.Row);
			out1.WriteShort(this.Column);
			out1.WriteShort((int)this.XFIndex);
		}

		// Token: 0x06000EA4 RID: 3748 RVA: 0x00039060 File Offset: 0x00037260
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

		// Token: 0x06000EA5 RID: 3749 RVA: 0x000390D4 File Offset: 0x000372D4
		public override object Clone()
		{
			return new BlankRecord
			{
				field_1_row = this.field_1_row,
				field_2_col = this.field_2_col,
				field_3_xf = this.field_3_xf
			};
		}

		// Token: 0x04000891 RID: 2193
		public const short sid = 513;

		// Token: 0x04000892 RID: 2194
		private int field_1_row;

		// Token: 0x04000893 RID: 2195
		private int field_2_col;

		// Token: 0x04000894 RID: 2196
		private short field_3_xf;
	}
}
