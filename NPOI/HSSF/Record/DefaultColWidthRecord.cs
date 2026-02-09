using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000248 RID: 584
	public class DefaultColWidthRecord : StandardRecord
	{
		// Token: 0x060014FC RID: 5372 RVA: 0x0004CB7F File Offset: 0x0004AD7F
		public DefaultColWidthRecord()
		{
			this.field_1_col_width = 8;
		}

		// Token: 0x060014FD RID: 5373 RVA: 0x0004CB8E File Offset: 0x0004AD8E
		public DefaultColWidthRecord(RecordInputStream in1)
		{
			this.field_1_col_width = in1.ReadUShort();
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x060014FE RID: 5374 RVA: 0x0004CBA2 File Offset: 0x0004ADA2
		// (set) Token: 0x060014FF RID: 5375 RVA: 0x0004CBAA File Offset: 0x0004ADAA
		public int ColWidth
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

		// Token: 0x06001500 RID: 5376 RVA: 0x0004CBB4 File Offset: 0x0004ADB4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[DEFAULTCOLWIDTH]\n");
			stringBuilder.Append("    .colwidth      = ").Append(StringUtil.ToHexString(this.ColWidth)).Append("\n");
			stringBuilder.Append("[/DEFAULTCOLWIDTH]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001501 RID: 5377 RVA: 0x0004CC0B File Offset: 0x0004AE0B
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this.ColWidth);
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06001502 RID: 5378 RVA: 0x0004CC19 File Offset: 0x0004AE19
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06001503 RID: 5379 RVA: 0x0004CC1C File Offset: 0x0004AE1C
		public override short Sid
		{
			get
			{
				return 85;
			}
		}

		// Token: 0x06001504 RID: 5380 RVA: 0x0004CC20 File Offset: 0x0004AE20
		public override object Clone()
		{
			return new DefaultColWidthRecord
			{
				field_1_col_width = this.field_1_col_width
			};
		}

		// Token: 0x04000BB9 RID: 3001
		public const short sid = 85;

		// Token: 0x04000BBA RID: 3002
		public const int DEFAULT_COLUMN_WIDTH = 8;

		// Token: 0x04000BBB RID: 3003
		private int field_1_col_width;

		// Token: 0x04000BBC RID: 3004
		internal int offsetForFilePointer;
	}
}
