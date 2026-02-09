using System;

namespace ThoughtWorks.QRCode.ExceptionHandler
{
	// Token: 0x02000026 RID: 38
	[Serializable]
	public class InvalidVersionException : VersionInformationException
	{
		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600021B RID: 539 RVA: 0x0000F75C File Offset: 0x0000E75C
		public override string Message
		{
			get
			{
				return this.message;
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000F774 File Offset: 0x0000E774
		public InvalidVersionException(string message)
		{
			this.message = message;
		}

		// Token: 0x0400008B RID: 139
		internal string message;
	}
}
