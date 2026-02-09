using System;
using System.Runtime.Serialization;

namespace ICSharpCode.SharpZipLib.GZip
{
	// Token: 0x02000025 RID: 37
	[Serializable]
	public class GZipException : SharpZipBaseException
	{
		// Token: 0x06000101 RID: 257 RVA: 0x00008514 File Offset: 0x00007514
		protected GZipException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000852C File Offset: 0x0000752C
		public GZipException()
		{
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00008540 File Offset: 0x00007540
		public GZipException(string message) : base(message)
		{
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00008554 File Offset: 0x00007554
		public GZipException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}
}
