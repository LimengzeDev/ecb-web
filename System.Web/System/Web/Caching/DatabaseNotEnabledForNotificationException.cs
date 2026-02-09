using System;
using System.Runtime.Serialization;

namespace System.Web.Caching
{
	// Token: 0x0200088E RID: 2190
	[Serializable]
	public sealed class DatabaseNotEnabledForNotificationException : SystemException
	{
		// Token: 0x060066F9 RID: 26361 RVA: 0x0003E3E4 File Offset: 0x0003C5E4
		public DatabaseNotEnabledForNotificationException()
		{
		}

		// Token: 0x060066FA RID: 26362 RVA: 0x0003E3D1 File Offset: 0x0003C5D1
		public DatabaseNotEnabledForNotificationException(string message) : base(message)
		{
		}

		// Token: 0x060066FB RID: 26363 RVA: 0x0003E3DA File Offset: 0x0003C5DA
		public DatabaseNotEnabledForNotificationException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x060066FC RID: 26364 RVA: 0x0016AC94 File Offset: 0x00168E94
		internal DatabaseNotEnabledForNotificationException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
