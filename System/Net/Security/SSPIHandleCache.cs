using System;
using System.Threading;

namespace System.Net.Security
{
	// Token: 0x02000353 RID: 851
	internal static class SSPIHandleCache
	{
		// Token: 0x06001E81 RID: 7809 RVA: 0x0008F7EC File Offset: 0x0008D9EC
		internal static void CacheCredential(SafeFreeCredentials newHandle)
		{
			try
			{
				SafeCredentialReference safeCredentialReference = SafeCredentialReference.CreateReference(newHandle);
				if (safeCredentialReference != null)
				{
					int num = Interlocked.Increment(ref SSPIHandleCache._Current) & 31;
					safeCredentialReference = Interlocked.Exchange<SafeCredentialReference>(ref SSPIHandleCache._CacheSlots[num], safeCredentialReference);
					if (safeCredentialReference != null)
					{
						safeCredentialReference.Close();
					}
				}
			}
			catch (Exception exception)
			{
				NclUtilities.IsFatal(exception);
			}
		}

		// Token: 0x04001CCD RID: 7373
		private const int c_MaxCacheSize = 31;

		// Token: 0x04001CCE RID: 7374
		private static SafeCredentialReference[] _CacheSlots = new SafeCredentialReference[32];

		// Token: 0x04001CCF RID: 7375
		private static int _Current = -1;
	}
}
