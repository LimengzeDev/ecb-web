using System;
using System.Runtime.Serialization;

namespace System.Security.Authentication
{
	// Token: 0x02000439 RID: 1081
	[Serializable]
	public class AuthenticationException : SystemException
	{
		// Token: 0x0600286E RID: 10350 RVA: 0x000B9A7A File Offset: 0x000B7C7A
		public AuthenticationException()
		{
		}

		// Token: 0x0600286F RID: 10351 RVA: 0x000B9A82 File Offset: 0x000B7C82
		protected AuthenticationException(SerializationInfo serializationInfo, StreamingContext streamingContext) : base(serializationInfo, streamingContext)
		{
		}

		// Token: 0x06002870 RID: 10352 RVA: 0x000B9A8C File Offset: 0x000B7C8C
		public AuthenticationException(string message) : base(message)
		{
		}

		// Token: 0x06002871 RID: 10353 RVA: 0x000B9A95 File Offset: 0x000B7C95
		public AuthenticationException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}
}
