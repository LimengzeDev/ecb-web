using System;

namespace ThoughtWorks.QRCode.ExceptionHandler
{
	// Token: 0x02000008 RID: 8
	[Serializable]
	public class FinderPatternNotFoundException : Exception
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000033 RID: 51 RVA: 0x000048F8 File Offset: 0x000038F8
		public override string Message
		{
			get
			{
				return this.message;
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00004910 File Offset: 0x00003910
		public FinderPatternNotFoundException(string message)
		{
			this.message = message;
		}

		// Token: 0x04000019 RID: 25
		internal string message = null;
	}
}
