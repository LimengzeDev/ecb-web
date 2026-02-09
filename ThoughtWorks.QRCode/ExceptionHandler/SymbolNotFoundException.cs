using System;

namespace ThoughtWorks.QRCode.ExceptionHandler
{
	// Token: 0x02000002 RID: 2
	[Serializable]
	public class SymbolNotFoundException : ArgumentException
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00001050
		public override string Message
		{
			get
			{
				return this.message;
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002068 File Offset: 0x00001068
		public SymbolNotFoundException(string message)
		{
			this.message = message;
		}

		// Token: 0x04000001 RID: 1
		internal string message = null;
	}
}
