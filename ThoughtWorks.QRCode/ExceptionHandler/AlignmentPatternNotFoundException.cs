using System;

namespace ThoughtWorks.QRCode.ExceptionHandler
{
	// Token: 0x0200001F RID: 31
	[Serializable]
	public class AlignmentPatternNotFoundException : ArgumentException
	{
		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x0000EED8 File Offset: 0x0000DED8
		public override string Message
		{
			get
			{
				return this.message;
			}
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000EEF0 File Offset: 0x0000DEF0
		public AlignmentPatternNotFoundException(string message)
		{
			this.message = message;
		}

		// Token: 0x04000074 RID: 116
		internal string message = null;
	}
}
