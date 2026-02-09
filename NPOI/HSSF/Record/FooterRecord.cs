using System;
using System.Text;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000265 RID: 613
	public class FooterRecord : HeaderFooterBase
	{
		// Token: 0x060016BA RID: 5818 RVA: 0x000517C7 File Offset: 0x0004F9C7
		public FooterRecord(string text) : base(text)
		{
		}

		// Token: 0x060016BB RID: 5819 RVA: 0x000517D0 File Offset: 0x0004F9D0
		public FooterRecord(RecordInputStream in1) : base(in1)
		{
		}

		// Token: 0x060016BC RID: 5820 RVA: 0x000517DC File Offset: 0x0004F9DC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[FOOTER]\n");
			stringBuilder.Append("    .footer         = ").Append(base.Text).Append("\n");
			stringBuilder.Append("[/FOOTER]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x060016BD RID: 5821 RVA: 0x0005182E File Offset: 0x0004FA2E
		public override short Sid
		{
			get
			{
				return 21;
			}
		}

		// Token: 0x060016BE RID: 5822 RVA: 0x00051832 File Offset: 0x0004FA32
		public override object Clone()
		{
			return new FooterRecord(base.Text);
		}

		// Token: 0x04000D72 RID: 3442
		public const short sid = 21;
	}
}
