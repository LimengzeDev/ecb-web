using System;
using System.Runtime.Serialization;

namespace System.Data.SqlTypes
{
	// Token: 0x02000186 RID: 390
	[Serializable]
	public sealed class SqlNotFilledException : SqlTypeException
	{
		// Token: 0x0600178D RID: 6029 RVA: 0x000A9C2C File Offset: 0x000A902C
		public SqlNotFilledException() : this(SQLResource.NotFilledMessage, null)
		{
		}

		// Token: 0x0600178E RID: 6030 RVA: 0x000A9C48 File Offset: 0x000A9048
		public SqlNotFilledException(string message) : this(message, null)
		{
		}

		// Token: 0x0600178F RID: 6031 RVA: 0x000A9C60 File Offset: 0x000A9060
		public SqlNotFilledException(string message, Exception e) : base(message, e)
		{
			base.HResult = -2146232015;
		}

		// Token: 0x06001790 RID: 6032 RVA: 0x000A9C80 File Offset: 0x000A9080
		private SqlNotFilledException(SerializationInfo si, StreamingContext sc) : base(si, sc)
		{
		}
	}
}
