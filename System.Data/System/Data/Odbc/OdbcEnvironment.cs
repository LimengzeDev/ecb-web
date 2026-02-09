using System;
using System.Data.Common;
using System.Threading;

namespace System.Data.Odbc
{
	// Token: 0x02000299 RID: 665
	internal sealed class OdbcEnvironment
	{
		// Token: 0x060028D1 RID: 10449 RVA: 0x00111BAC File Offset: 0x00110FAC
		private OdbcEnvironment()
		{
		}

		// Token: 0x060028D2 RID: 10450 RVA: 0x00111BC0 File Offset: 0x00110FC0
		internal static OdbcEnvironmentHandle GetGlobalEnvironmentHandle()
		{
			OdbcEnvironmentHandle odbcEnvironmentHandle = OdbcEnvironment._globalEnvironmentHandle as OdbcEnvironmentHandle;
			if (odbcEnvironmentHandle == null)
			{
				ADP.CheckVersionMDAC(true);
				object globalEnvironmentHandleLock = OdbcEnvironment._globalEnvironmentHandleLock;
				lock (globalEnvironmentHandleLock)
				{
					odbcEnvironmentHandle = (OdbcEnvironment._globalEnvironmentHandle as OdbcEnvironmentHandle);
					if (odbcEnvironmentHandle == null)
					{
						odbcEnvironmentHandle = new OdbcEnvironmentHandle();
						OdbcEnvironment._globalEnvironmentHandle = odbcEnvironmentHandle;
					}
				}
			}
			return odbcEnvironmentHandle;
		}

		// Token: 0x060028D3 RID: 10451 RVA: 0x00111C34 File Offset: 0x00111034
		internal static void ReleaseObjectPool()
		{
			object obj = Interlocked.Exchange(ref OdbcEnvironment._globalEnvironmentHandle, null);
			if (obj != null)
			{
				(obj as OdbcEnvironmentHandle).Dispose();
			}
		}

		// Token: 0x04001A98 RID: 6808
		private static object _globalEnvironmentHandle;

		// Token: 0x04001A99 RID: 6809
		private static object _globalEnvironmentHandleLock = new object();
	}
}
