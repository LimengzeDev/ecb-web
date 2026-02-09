using System;
using System.Runtime.Serialization;

namespace ICSharpCode.SharpZipLib.Tar
{
	// Token: 0x0200002F RID: 47
	[Serializable]
	public class InvalidHeaderException : TarException
	{
		// Token: 0x06000164 RID: 356 RVA: 0x00009E20 File Offset: 0x00008E20
		protected InvalidHeaderException(SerializationInfo information, StreamingContext context) : base(information, context)
		{
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00009E38 File Offset: 0x00008E38
		public InvalidHeaderException()
		{
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00009E4C File Offset: 0x00008E4C
		public InvalidHeaderException(string message) : base(message)
		{
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00009E60 File Offset: 0x00008E60
		public InvalidHeaderException(string message, Exception exception) : base(message, exception)
		{
		}
	}
}
