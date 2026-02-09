using System;

namespace Newtonsoft.Json
{
	// Token: 0x02000035 RID: 53
	public class JsonSerializationException : Exception
	{
		// Token: 0x0600029A RID: 666 RVA: 0x0000C1C8 File Offset: 0x0000A3C8
		public JsonSerializationException()
		{
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000C1D0 File Offset: 0x0000A3D0
		public JsonSerializationException(string message) : base(message)
		{
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000C1DC File Offset: 0x0000A3DC
		public JsonSerializationException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}
}
