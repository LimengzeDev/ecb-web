using System;
using System.Runtime.Serialization;

namespace System.Data.SqlTypes
{
	// Token: 0x02000184 RID: 388
	[Serializable]
	public sealed class SqlNullValueException : SqlTypeException
	{
		// Token: 0x06001783 RID: 6019 RVA: 0x000A9ADC File Offset: 0x000A8EDC
		public SqlNullValueException() : this(SQLResource.NullValueMessage, null)
		{
		}

		// Token: 0x06001784 RID: 6020 RVA: 0x000A9AF8 File Offset: 0x000A8EF8
		public SqlNullValueException(string message) : this(message, null)
		{
		}

		// Token: 0x06001785 RID: 6021 RVA: 0x000A9B10 File Offset: 0x000A8F10
		public SqlNullValueException(string message, Exception e) : base(message, e)
		{
			base.HResult = -2146232015;
		}

		// Token: 0x06001786 RID: 6022 RVA: 0x000A9B30 File Offset: 0x000A8F30
		private SqlNullValueException(SerializationInfo si, StreamingContext sc) : base(SqlNullValueException.SqlNullValueExceptionSerialization(si, sc), sc)
		{
		}

		// Token: 0x06001787 RID: 6023 RVA: 0x000A9B4C File Offset: 0x000A8F4C
		private static SerializationInfo SqlNullValueExceptionSerialization(SerializationInfo si, StreamingContext sc)
		{
			if (si != null && 1 == si.MemberCount)
			{
				string @string = si.GetString("SqlNullValueExceptionMessage");
				SqlNullValueException ex = new SqlNullValueException(@string);
				ex.GetObjectData(si, sc);
			}
			return si;
		}
	}
}
