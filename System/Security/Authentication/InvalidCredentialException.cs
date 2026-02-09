using System;
using System.Runtime.Serialization;

namespace System.Security.Authentication
{
	// Token: 0x0200043A RID: 1082
	[Serializable]
	public class InvalidCredentialException : AuthenticationException
	{
		// Token: 0x06002872 RID: 10354 RVA: 0x000B9A9F File Offset: 0x000B7C9F
		public InvalidCredentialException()
		{
		}

		// Token: 0x06002873 RID: 10355 RVA: 0x000B9AA7 File Offset: 0x000B7CA7
		protected InvalidCredentialException(SerializationInfo serializationInfo, StreamingContext streamingContext) : base(serializationInfo, streamingContext)
		{
		}

		// Token: 0x06002874 RID: 10356 RVA: 0x000B9AB1 File Offset: 0x000B7CB1
		public InvalidCredentialException(string message) : base(message)
		{
		}

		// Token: 0x06002875 RID: 10357 RVA: 0x000B9ABA File Offset: 0x000B7CBA
		public InvalidCredentialException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}
}
