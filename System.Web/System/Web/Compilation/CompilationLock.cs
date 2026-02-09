using System;
using System.Globalization;
using System.Threading;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x02000832 RID: 2098
	internal static class CompilationLock
	{
		// Token: 0x06006417 RID: 25623 RVA: 0x0015EEB4 File Offset: 0x0015D0B4
		internal static void GetLock(ref bool gotLock)
		{
			try
			{
			}
			finally
			{
				Monitor.Enter(BuildManager.TheBuildManager);
				CompilationLock._mutex.WaitOne();
				gotLock = true;
			}
		}

		// Token: 0x06006418 RID: 25624 RVA: 0x0015EEEC File Offset: 0x0015D0EC
		internal static void ReleaseLock()
		{
			CompilationLock._mutex.ReleaseMutex();
			Monitor.Exit(BuildManager.TheBuildManager);
		}

		// Token: 0x040033D2 RID: 13266
		private static CompilationMutex _mutex = new CompilationMutex("CL" + StringUtil.GetNonRandomizedHashCode("CompilationLock" + HttpRuntime.AppDomainAppId.ToLower(CultureInfo.InvariantCulture), false).ToString("x", CultureInfo.InvariantCulture), "CompilationLock for " + HttpRuntime.AppDomainAppVirtualPath);
	}
}
