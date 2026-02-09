using System;
using System.Runtime.Serialization;

namespace System.Data.SqlTypes
{
	// Token: 0x02000187 RID: 391
	[Serializable]
	public sealed class SqlAlreadyFilledException : SqlTypeException
	{
		// Token: 0x06001791 RID: 6033 RVA: 0x000A9C98 File Offset: 0x000A9098
		public SqlAlreadyFilledException() : this(SQLResource.AlreadyFilledMessage, null)
		{
		}

		// Token: 0x06001792 RID: 6034 RVA: 0x000A9CB4 File Offset: 0x000A90B4
		public SqlAlreadyFilledException(string message) : this(message, null)
		{
		}

		// Token: 0x06001793 RID: 6035 RVA: 0x000A9CCC File Offset: 0x000A90CC
		public SqlAlreadyFilledException(string message, Exception e) : base(message, e)
		{
			base.HResult = -2146232015;
		}

		// Token: 0x06001794 RID: 6036 RVA: 0x000A9CEC File Offset: 0x000A90EC
		private SqlAlreadyFilledException(SerializationInfo si, StreamingContext sc) : base(si, sc)
		{
		}
	}
}
