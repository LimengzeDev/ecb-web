using System;
using System.Runtime.CompilerServices;

namespace System.Data.SqlClient
{
	// Token: 0x02000230 RID: 560
	internal static class LocalAppContextSwitches
	{
		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x060022E4 RID: 8932 RVA: 0x000F2D38 File Offset: 0x000F2138
		public static bool MakeReadAsyncBlocking
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.Data.SqlClient.MakeReadAsyncBlocking", ref LocalAppContextSwitches._makeReadAsyncBlocking);
			}
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x060022E5 RID: 8933 RVA: 0x000F2D54 File Offset: 0x000F2154
		public static bool UseMinimumLoginTimeout
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.Data.SqlClient.UseOneSecFloorInTimeoutCalculationDuringLogin", ref LocalAppContextSwitches._useMinimumLoginTimeout);
			}
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x060022E6 RID: 8934 RVA: 0x000F2D70 File Offset: 0x000F2170
		public static bool DisableTNIRByDefault
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.Data.SqlClient.DisableTNIRByDefaultInConnectionString", ref LocalAppContextSwitches._disableTNIRByDefault);
			}
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x060022E7 RID: 8935 RVA: 0x000F2D8C File Offset: 0x000F218C
		public static bool SendCancellationAfterBulkCopySuccess
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.Data.SqlClient.SendCancellationAfterBulkCopySuccess", ref LocalAppContextSwitches._sendCancellationAfterBulkCopySuccess);
			}
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x060022E8 RID: 8936 RVA: 0x000F2DA8 File Offset: 0x000F21A8
		public static bool UseCultureInfoKazakhCodePage
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.Data.SqlClient.UseCultureInfoKazakhCodePage", ref LocalAppContextSwitches._useCultureInfoKazakhCodePage);
			}
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x060022E9 RID: 8937 RVA: 0x000F2DC4 File Offset: 0x000F21C4
		public static bool CleanupParserOnAllFailures
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.Data.SqlClient.CleanupParserOnAllFailures", ref LocalAppContextSwitches._cleanupParserOnAllFailures);
			}
		}

		// Token: 0x04001518 RID: 5400
		internal const string MakeReadAsyncBlockingString = "Switch.System.Data.SqlClient.MakeReadAsyncBlocking";

		// Token: 0x04001519 RID: 5401
		private static int _makeReadAsyncBlocking;

		// Token: 0x0400151A RID: 5402
		internal const string UseMinimumLoginTimeoutString = "Switch.System.Data.SqlClient.UseOneSecFloorInTimeoutCalculationDuringLogin";

		// Token: 0x0400151B RID: 5403
		private static int _useMinimumLoginTimeout;

		// Token: 0x0400151C RID: 5404
		internal const string DisableTNIRByDefaultString = "Switch.System.Data.SqlClient.DisableTNIRByDefaultInConnectionString";

		// Token: 0x0400151D RID: 5405
		private static int _disableTNIRByDefault;

		// Token: 0x0400151E RID: 5406
		internal const string SendCancellationAfterBulkCopySuccessString = "Switch.System.Data.SqlClient.SendCancellationAfterBulkCopySuccess";

		// Token: 0x0400151F RID: 5407
		private static int _sendCancellationAfterBulkCopySuccess;

		// Token: 0x04001520 RID: 5408
		internal const string UseCultureInfoKazakhCodePageString = "Switch.System.Data.SqlClient.UseCultureInfoKazakhCodePage";

		// Token: 0x04001521 RID: 5409
		private static int _useCultureInfoKazakhCodePage;

		// Token: 0x04001522 RID: 5410
		internal const string CleanupParserOnAllFailuresString = "Switch.System.Data.SqlClient.CleanupParserOnAllFailures";

		// Token: 0x04001523 RID: 5411
		private static int _cleanupParserOnAllFailures;
	}
}
