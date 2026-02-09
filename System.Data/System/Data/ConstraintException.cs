using System;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x020000AE RID: 174
	[Serializable]
	public class ConstraintException : DataException
	{
		// Token: 0x06000934 RID: 2356 RVA: 0x0005D7AC File Offset: 0x0005CBAC
		protected ConstraintException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x0005D7C4 File Offset: 0x0005CBC4
		public ConstraintException() : base(Res.GetString("DataSet_DefaultConstraintException"))
		{
			base.HResult = -2146232022;
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x0005D7EC File Offset: 0x0005CBEC
		public ConstraintException(string s) : base(s)
		{
			base.HResult = -2146232022;
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0005D80C File Offset: 0x0005CC0C
		public ConstraintException(string message, Exception innerException) : base(message, innerException)
		{
			base.HResult = -2146232022;
		}
	}
}
