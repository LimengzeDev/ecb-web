using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000183 RID: 387
	public class DefaultColWidthRecord : Record
	{
		// Token: 0x06000E4B RID: 3659 RVA: 0x00024C86 File Offset: 0x00022E86
		public DefaultColWidthRecord()
		{
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x00024C8E File Offset: 0x00022E8E
		public DefaultColWidthRecord(RecordInputStream in1)
		{
			this.field_1_col_width = in1.ReadShort();
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06000E4D RID: 3661 RVA: 0x00024CA2 File Offset: 0x00022EA2
		// (set) Token: 0x06000E4E RID: 3662 RVA: 0x00024CAA File Offset: 0x00022EAA
		public short ColWidth
		{
			get
			{
				return this.field_1_col_width;
			}
			set
			{
				this.field_1_col_width = value;
			}
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x00024CB4 File Offset: 0x00022EB4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[DEFAULTCOLWIDTH]\n");
			stringBuilder.Append("    .colwidth      = ").Append(StringUtil.ToHexString(this.ColWidth)).Append("\n");
			stringBuilder.Append("[/DEFAULTCOLWIDTH]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x00024D0B File Offset: 0x00022F0B
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 85);
			LittleEndian.PutShort(data, 2 + offset, 2);
			LittleEndian.PutShort(data, 4 + offset, this.ColWidth);
			return this.RecordSize;
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06000E51 RID: 3665 RVA: 0x00024D35 File Offset: 0x00022F35
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06000E52 RID: 3666 RVA: 0x00024D38 File Offset: 0x00022F38
		public override short Sid
		{
			get
			{
				return 85;
			}
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x00024D3C File Offset: 0x00022F3C
		public override object Clone()
		{
			return new DefaultColWidthRecord
			{
				field_1_col_width = this.field_1_col_width
			};
		}

		// Token: 0x04000581 RID: 1409
		public const short sid = 85;

		// Token: 0x04000582 RID: 1410
		private short field_1_col_width;

		// Token: 0x04000583 RID: 1411
		internal int offsetForFilePointer;
	}
}
