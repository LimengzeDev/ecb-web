using System;
using System.Runtime.Serialization;

namespace log4net.Core
{
	// Token: 0x02000023 RID: 35
	[Serializable]
	public class LogException : ApplicationException
	{
		// Token: 0x06000165 RID: 357 RVA: 0x00006984 File Offset: 0x00005984
		public LogException()
		{
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000698F File Offset: 0x0000598F
		public LogException(string message) : base(message)
		{
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0000699B File Offset: 0x0000599B
		public LogException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000168 RID: 360 RVA: 0x000069A8 File Offset: 0x000059A8
		protected LogException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
