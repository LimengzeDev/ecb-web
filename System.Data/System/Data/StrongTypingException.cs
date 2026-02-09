using System;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x02000092 RID: 146
	[Serializable]
	public class StrongTypingException : DataException
	{
		// Token: 0x060007C4 RID: 1988 RVA: 0x000575B0 File Offset: 0x000569B0
		protected StrongTypingException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x000575C8 File Offset: 0x000569C8
		public StrongTypingException()
		{
			base.HResult = -2146232021;
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x000575E8 File Offset: 0x000569E8
		public StrongTypingException(string message) : base(message)
		{
			base.HResult = -2146232021;
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x00057608 File Offset: 0x00056A08
		public StrongTypingException(string s, Exception innerException) : base(s, innerException)
		{
			base.HResult = -2146232021;
		}
	}
}
