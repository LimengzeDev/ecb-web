using System;
using System.Text;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002CF RID: 719
	public class FooterRecord : HeaderFooterBase
	{
		// Token: 0x06001A2E RID: 6702 RVA: 0x0004965D File Offset: 0x0004785D
		public FooterRecord(string text) : base(text)
		{
		}

		// Token: 0x06001A2F RID: 6703 RVA: 0x00049666 File Offset: 0x00047866
		public FooterRecord(RecordInputStream in1) : base(in1)
		{
		}

		// Token: 0x06001A30 RID: 6704 RVA: 0x00049670 File Offset: 0x00047870
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[FOOTER]\n");
			stringBuilder.Append("    .footer         = ").Append(base.Text).Append("\n");
			stringBuilder.Append("[/FOOTER]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06001A31 RID: 6705 RVA: 0x000496C2 File Offset: 0x000478C2
		public override short Sid
		{
			get
			{
				return 21;
			}
		}

		// Token: 0x06001A32 RID: 6706 RVA: 0x000496C6 File Offset: 0x000478C6
		public override object Clone()
		{
			return new FooterRecord(base.Text);
		}

		// Token: 0x04000C5B RID: 3163
		public const short sid = 21;
	}
}
