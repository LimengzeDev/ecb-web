using System;

namespace ThoughtWorks.QRCode.ExceptionHandler
{
	// Token: 0x02000027 RID: 39
	[Serializable]
	public class DecodingFailedException : ArgumentException
	{
		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600021D RID: 541 RVA: 0x0000F788 File Offset: 0x0000E788
		public override string Message
		{
			get
			{
				return this.message;
			}
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0000F7A0 File Offset: 0x0000E7A0
		public DecodingFailedException(string message)
		{
			this.message = message;
		}

		// Token: 0x0400008C RID: 140
		internal string message = null;
	}
}
