using System;

namespace ThoughtWorks.QRCode.ExceptionHandler
{
	// Token: 0x02000014 RID: 20
	[Serializable]
	public class InvalidDataBlockException : ArgumentException
	{
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00007C74 File Offset: 0x00006C74
		public override string Message
		{
			get
			{
				return this.message;
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00007C8C File Offset: 0x00006C8C
		public InvalidDataBlockException(string message)
		{
			this.message = message;
		}

		// Token: 0x0400003D RID: 61
		internal string message = null;
	}
}
