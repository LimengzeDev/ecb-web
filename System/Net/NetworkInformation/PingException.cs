using System;
using System.Runtime.Serialization;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002EB RID: 747
	[Serializable]
	public class PingException : InvalidOperationException
	{
		// Token: 0x06001A3F RID: 6719 RVA: 0x0007F7D1 File Offset: 0x0007D9D1
		internal PingException()
		{
		}

		// Token: 0x06001A40 RID: 6720 RVA: 0x0007F7D9 File Offset: 0x0007D9D9
		protected PingException(SerializationInfo serializationInfo, StreamingContext streamingContext) : base(serializationInfo, streamingContext)
		{
		}

		// Token: 0x06001A41 RID: 6721 RVA: 0x0007F7E3 File Offset: 0x0007D9E3
		public PingException(string message) : base(message)
		{
		}

		// Token: 0x06001A42 RID: 6722 RVA: 0x0007F7EC File Offset: 0x0007D9EC
		public PingException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}
}
