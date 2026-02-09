using System;
using System.Text;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200026D RID: 621
	public class HeaderRecord : HeaderFooterBase
	{
		// Token: 0x06001724 RID: 5924 RVA: 0x000525E1 File Offset: 0x000507E1
		public HeaderRecord(string text) : base(text)
		{
		}

		// Token: 0x06001725 RID: 5925 RVA: 0x000525EA File Offset: 0x000507EA
		public HeaderRecord(RecordInputStream in1) : base(in1)
		{
		}

		// Token: 0x06001726 RID: 5926 RVA: 0x000525F4 File Offset: 0x000507F4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[HEADER]\n");
			stringBuilder.Append("    .header = ").Append(base.Text).Append("\n");
			stringBuilder.Append("[/HEADER]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x06001727 RID: 5927 RVA: 0x00052646 File Offset: 0x00050846
		public override short Sid
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x06001728 RID: 5928 RVA: 0x0005264A File Offset: 0x0005084A
		public override object Clone()
		{
			return new HeaderRecord(base.Text);
		}

		// Token: 0x04000D95 RID: 3477
		public const short sid = 20;
	}
}
