using System;
using System.Runtime.Serialization;

namespace ICSharpCode.SharpZipLib.LZW
{
	// Token: 0x0200002C RID: 44
	[Serializable]
	public class LzwException : SharpZipBaseException
	{
		// Token: 0x06000147 RID: 327 RVA: 0x000094F8 File Offset: 0x000084F8
		protected LzwException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00009510 File Offset: 0x00008510
		public LzwException()
		{
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00009524 File Offset: 0x00008524
		public LzwException(string message) : base(message)
		{
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00009538 File Offset: 0x00008538
		public LzwException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}
}
