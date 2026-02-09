using System;

namespace ThoughtWorks.QRCode.ExceptionHandler
{
	// Token: 0x02000017 RID: 23
	[Serializable]
	public class InvalidVersionInfoException : VersionInformationException
	{
		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x0000B2B4 File Offset: 0x0000A2B4
		public override string Message
		{
			get
			{
				return this.message;
			}
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000B2CC File Offset: 0x0000A2CC
		public InvalidVersionInfoException(string message)
		{
			this.message = message;
		}

		// Token: 0x0400004D RID: 77
		internal string message = null;
	}
}
