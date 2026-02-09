using System;
using System.Runtime.Serialization;

namespace ICSharpCode.SharpZipLib.BZip2
{
	// Token: 0x02000004 RID: 4
	[Serializable]
	public class BZip2Exception : SharpZipBaseException
	{
		// Token: 0x06000007 RID: 7 RVA: 0x00002968 File Offset: 0x00001968
		protected BZip2Exception(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002980 File Offset: 0x00001980
		public BZip2Exception()
		{
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002994 File Offset: 0x00001994
		public BZip2Exception(string message) : base(message)
		{
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000029A8 File Offset: 0x000019A8
		public BZip2Exception(string message, Exception exception) : base(message, exception)
		{
		}
	}
}
