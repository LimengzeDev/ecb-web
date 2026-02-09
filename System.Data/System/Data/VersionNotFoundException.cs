using System;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x020000B7 RID: 183
	[Serializable]
	public class VersionNotFoundException : DataException
	{
		// Token: 0x06000958 RID: 2392 RVA: 0x0005DC2C File Offset: 0x0005D02C
		protected VersionNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x0005DC44 File Offset: 0x0005D044
		public VersionNotFoundException() : base(Res.GetString("DataSet_DefaultVersionNotFoundException"))
		{
			base.HResult = -2146232023;
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x0005DC6C File Offset: 0x0005D06C
		public VersionNotFoundException(string s) : base(s)
		{
			base.HResult = -2146232023;
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x0005DC8C File Offset: 0x0005D08C
		public VersionNotFoundException(string message, Exception innerException) : base(message, innerException)
		{
			base.HResult = -2146232023;
		}
	}
}
