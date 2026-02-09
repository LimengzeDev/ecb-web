using System;
using System.Runtime.Serialization;

namespace ICSharpCode.SharpZipLib.Tar
{
	// Token: 0x0200002E RID: 46
	[Serializable]
	public class TarException : SharpZipBaseException
	{
		// Token: 0x06000160 RID: 352 RVA: 0x00009DC8 File Offset: 0x00008DC8
		protected TarException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00009DE0 File Offset: 0x00008DE0
		public TarException()
		{
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00009DF4 File Offset: 0x00008DF4
		public TarException(string message) : base(message)
		{
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00009E08 File Offset: 0x00008E08
		public TarException(string message, Exception exception) : base(message, exception)
		{
		}
	}
}
