using System;
using System.Text;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000298 RID: 664
	public class PrintHeadersRecord : StandardRecord
	{
		// Token: 0x060017E4 RID: 6116 RVA: 0x00043206 File Offset: 0x00041406
		public PrintHeadersRecord()
		{
		}

		// Token: 0x060017E5 RID: 6117 RVA: 0x0004320E File Offset: 0x0004140E
		public PrintHeadersRecord(RecordInputStream in1)
		{
			this.field_1_print_headers = in1.ReadShort();
		}

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x060017E6 RID: 6118 RVA: 0x00043222 File Offset: 0x00041422
		// (set) Token: 0x060017E7 RID: 6119 RVA: 0x0004322D File Offset: 0x0004142D
		public bool PrintHeaders
		{
			get
			{
				return this.field_1_print_headers == 1;
			}
			set
			{
				this.field_1_print_headers = (value ? 1 : 0);
			}
		}

		// Token: 0x060017E8 RID: 6120 RVA: 0x00043240 File Offset: 0x00041440
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[PRINTHEADERS]\n");
			stringBuilder.Append("    .printheaders   = ").Append(this.PrintHeaders).Append("\n");
			stringBuilder.Append("[/PRINTHEADERS]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060017E9 RID: 6121 RVA: 0x00043292 File Offset: 0x00041492
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_print_headers);
		}

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x060017EA RID: 6122 RVA: 0x000432A0 File Offset: 0x000414A0
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x060017EB RID: 6123 RVA: 0x000432A3 File Offset: 0x000414A3
		public override short Sid
		{
			get
			{
				return 42;
			}
		}

		// Token: 0x060017EC RID: 6124 RVA: 0x000432A8 File Offset: 0x000414A8
		public override object Clone()
		{
			return new PrintHeadersRecord
			{
				field_1_print_headers = this.field_1_print_headers
			};
		}

		// Token: 0x04000B68 RID: 2920
		public const short sid = 42;

		// Token: 0x04000B69 RID: 2921
		private short field_1_print_headers;
	}
}
