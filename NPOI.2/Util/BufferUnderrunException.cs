using System;
using System.IO;

namespace NPOI.Util
{
	// Token: 0x0200011F RID: 287
	[Serializable]
	public class BufferUnderrunException : IOException
	{
		// Token: 0x06000A20 RID: 2592 RVA: 0x00017AE5 File Offset: 0x00015CE5
		internal BufferUnderrunException() : base("buffer underrun")
		{
		}
	}
}
