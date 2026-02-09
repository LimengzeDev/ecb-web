using System;
using System.Runtime.Serialization;

namespace ICSharpCode.SharpZipLib
{
	// Token: 0x02000003 RID: 3
	[Serializable]
	public class SharpZipBaseException : ApplicationException
	{
		// Token: 0x06000003 RID: 3 RVA: 0x00002910 File Offset: 0x00001910
		protected SharpZipBaseException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002928 File Offset: 0x00001928
		public SharpZipBaseException()
		{
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000293C File Offset: 0x0000193C
		public SharpZipBaseException(string message) : base(message)
		{
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002950 File Offset: 0x00001950
		public SharpZipBaseException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}
}
