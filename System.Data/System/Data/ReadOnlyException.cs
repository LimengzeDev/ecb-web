using System;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x020000B5 RID: 181
	[Serializable]
	public class ReadOnlyException : DataException
	{
		// Token: 0x06000950 RID: 2384 RVA: 0x0005DB2C File Offset: 0x0005CF2C
		protected ReadOnlyException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x0005DB44 File Offset: 0x0005CF44
		public ReadOnlyException() : base(Res.GetString("DataSet_DefaultReadOnlyException"))
		{
			base.HResult = -2146232025;
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x0005DB6C File Offset: 0x0005CF6C
		public ReadOnlyException(string s) : base(s)
		{
			base.HResult = -2146232025;
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x0005DB8C File Offset: 0x0005CF8C
		public ReadOnlyException(string message, Exception innerException) : base(message, innerException)
		{
			base.HResult = -2146232025;
		}
	}
}
