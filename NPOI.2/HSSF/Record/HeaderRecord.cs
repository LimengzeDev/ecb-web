using System;
using System.Text;

namespace NPOI.HSSF.Record
{
	// Token: 0x020003C4 RID: 964
	public class HeaderRecord : HeaderFooterBase
	{
		// Token: 0x06002307 RID: 8967 RVA: 0x000679C4 File Offset: 0x00065BC4
		public HeaderRecord(string text) : base(text)
		{
		}

		// Token: 0x06002308 RID: 8968 RVA: 0x000679CD File Offset: 0x00065BCD
		public HeaderRecord(RecordInputStream in1) : base(in1)
		{
		}

		// Token: 0x06002309 RID: 8969 RVA: 0x000679D8 File Offset: 0x00065BD8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[HEADER]\n");
			stringBuilder.Append("    .header = ").Append(base.Text).Append("\n");
			stringBuilder.Append("[/HEADER]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x0600230A RID: 8970 RVA: 0x00067A2A File Offset: 0x00065C2A
		public override short Sid
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x0600230B RID: 8971 RVA: 0x00067A2E File Offset: 0x00065C2E
		public override object Clone()
		{
			return new HeaderRecord(base.Text);
		}

		// Token: 0x04001086 RID: 4230
		public const short sid = 20;
	}
}
