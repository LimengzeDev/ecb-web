using System;

namespace System.Net.Mail
{
	// Token: 0x02000287 RID: 647
	internal struct LineInfo
	{
		// Token: 0x0600181A RID: 6170 RVA: 0x0007AD31 File Offset: 0x00078F31
		internal LineInfo(SmtpStatusCode statusCode, string line)
		{
			this.statusCode = statusCode;
			this.line = line;
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x0600181B RID: 6171 RVA: 0x0007AD41 File Offset: 0x00078F41
		internal string Line
		{
			get
			{
				return this.line;
			}
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x0600181C RID: 6172 RVA: 0x0007AD49 File Offset: 0x00078F49
		internal SmtpStatusCode StatusCode
		{
			get
			{
				return this.statusCode;
			}
		}

		// Token: 0x0400181B RID: 6171
		private string line;

		// Token: 0x0400181C RID: 6172
		private SmtpStatusCode statusCode;
	}
}
