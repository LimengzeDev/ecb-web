using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000297 RID: 663
	public class PrintHeadersRecord : StandardRecord
	{
		// Token: 0x060018C3 RID: 6339 RVA: 0x00057B58 File Offset: 0x00055D58
		public PrintHeadersRecord()
		{
		}

		// Token: 0x060018C4 RID: 6340 RVA: 0x00057B60 File Offset: 0x00055D60
		public PrintHeadersRecord(RecordInputStream in1)
		{
			this.field_1_print_headers = in1.ReadShort();
		}

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x060018C5 RID: 6341 RVA: 0x00057B74 File Offset: 0x00055D74
		// (set) Token: 0x060018C6 RID: 6342 RVA: 0x00057B7F File Offset: 0x00055D7F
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

		// Token: 0x060018C7 RID: 6343 RVA: 0x00057B90 File Offset: 0x00055D90
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[PRINTHEADERS]\n");
			stringBuilder.Append("    .printheaders   = ").Append(this.PrintHeaders).Append("\n");
			stringBuilder.Append("[/PRINTHEADERS]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060018C8 RID: 6344 RVA: 0x00057BE2 File Offset: 0x00055DE2
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_print_headers);
		}

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x060018C9 RID: 6345 RVA: 0x00057BF0 File Offset: 0x00055DF0
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x060018CA RID: 6346 RVA: 0x00057BF3 File Offset: 0x00055DF3
		public override short Sid
		{
			get
			{
				return 42;
			}
		}

		// Token: 0x060018CB RID: 6347 RVA: 0x00057BF8 File Offset: 0x00055DF8
		public override object Clone()
		{
			return new PrintHeadersRecord
			{
				field_1_print_headers = this.field_1_print_headers
			};
		}

		// Token: 0x04000E87 RID: 3719
		public const short sid = 42;

		// Token: 0x04000E88 RID: 3720
		private short field_1_print_headers;
	}
}
