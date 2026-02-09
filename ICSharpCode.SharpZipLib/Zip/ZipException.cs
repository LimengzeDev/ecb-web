using System;
using System.Runtime.Serialization;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x02000057 RID: 87
	[Serializable]
	public class ZipException : SharpZipBaseException
	{
		// Token: 0x0600036C RID: 876 RVA: 0x000138CC File Offset: 0x000128CC
		protected ZipException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x0600036D RID: 877 RVA: 0x000138E4 File Offset: 0x000128E4
		public ZipException()
		{
		}

		// Token: 0x0600036E RID: 878 RVA: 0x000138F8 File Offset: 0x000128F8
		public ZipException(string message) : base(message)
		{
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0001390C File Offset: 0x0001290C
		public ZipException(string message, Exception exception) : base(message, exception)
		{
		}
	}
}
