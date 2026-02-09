using System;
using System.Runtime.Serialization;

namespace System.Web.Caching
{
	// Token: 0x0200088F RID: 2191
	[Serializable]
	public sealed class TableNotEnabledForNotificationException : SystemException
	{
		// Token: 0x060066FD RID: 26365 RVA: 0x0003E3E4 File Offset: 0x0003C5E4
		public TableNotEnabledForNotificationException()
		{
		}

		// Token: 0x060066FE RID: 26366 RVA: 0x0003E3D1 File Offset: 0x0003C5D1
		public TableNotEnabledForNotificationException(string message) : base(message)
		{
		}

		// Token: 0x060066FF RID: 26367 RVA: 0x0003E3DA File Offset: 0x0003C5DA
		public TableNotEnabledForNotificationException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06006700 RID: 26368 RVA: 0x0016AC94 File Offset: 0x00168E94
		internal TableNotEnabledForNotificationException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
