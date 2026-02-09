using System;
using System.Threading;

namespace System.Net
{
	// Token: 0x0200004E RID: 78
	internal static class NclUtilities
	{
		// Token: 0x0600042D RID: 1069 RVA: 0x00010A03 File Offset: 0x0000EC03
		internal static bool IsFatal(Exception exception)
		{
			return exception != null && (exception is OutOfMemoryException || exception is StackOverflowException || exception is ThreadAbortException);
		}
	}
}
