using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Data.Common
{
	// Token: 0x020002F3 RID: 755
	[Serializable]
	public abstract class DbException : ExternalException
	{
		// Token: 0x06003033 RID: 12339 RVA: 0x0012F5B0 File Offset: 0x0012E9B0
		protected DbException()
		{
		}

		// Token: 0x06003034 RID: 12340 RVA: 0x0012F5C4 File Offset: 0x0012E9C4
		protected DbException(string message) : base(message)
		{
		}

		// Token: 0x06003035 RID: 12341 RVA: 0x0012F5D8 File Offset: 0x0012E9D8
		protected DbException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06003036 RID: 12342 RVA: 0x0012F5F0 File Offset: 0x0012E9F0
		protected DbException(string message, int errorCode) : base(message, errorCode)
		{
		}

		// Token: 0x06003037 RID: 12343 RVA: 0x0012F608 File Offset: 0x0012EA08
		protected DbException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
