using System;
using System.IO;

namespace NPOI.Util
{
	// Token: 0x0200058C RID: 1420
	[Serializable]
	public class BufferUnderrunException : IOException
	{
		// Token: 0x06003066 RID: 12390 RVA: 0x0009D729 File Offset: 0x0009B929
		internal BufferUnderrunException() : base("buffer underrun")
		{
		}
	}
}
