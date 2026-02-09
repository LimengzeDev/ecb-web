using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Web.Util
{
	// Token: 0x020001F2 RID: 498
	internal static class Debug
	{
		// Token: 0x060018BF RID: 6335 RVA: 0x00003A85 File Offset: 0x00001C85
		[Conditional("DBG")]
		internal static void Trace(string tagName, string message)
		{
		}

		// Token: 0x060018C0 RID: 6336 RVA: 0x00003A85 File Offset: 0x00001C85
		[Conditional("DBG")]
		internal static void Trace(string tagName, string message, bool includePrefix)
		{
		}

		// Token: 0x060018C1 RID: 6337 RVA: 0x00003A85 File Offset: 0x00001C85
		[Conditional("DBG")]
		internal static void Trace(string tagName, string message, Exception e)
		{
		}

		// Token: 0x060018C2 RID: 6338 RVA: 0x00003A85 File Offset: 0x00001C85
		[Conditional("DBG")]
		internal static void Trace(string tagName, Exception e)
		{
		}

		// Token: 0x060018C3 RID: 6339 RVA: 0x00003A85 File Offset: 0x00001C85
		[Conditional("DBG")]
		internal static void Trace(string tagName, string message, Exception e, bool includePrefix)
		{
		}

		// Token: 0x060018C4 RID: 6340 RVA: 0x00003A85 File Offset: 0x00001C85
		[Conditional("DBG")]
		public static void TraceException(string tagName, Exception e)
		{
		}

		// Token: 0x060018C5 RID: 6341 RVA: 0x00003A85 File Offset: 0x00001C85
		[Conditional("DBG")]
		internal static void Assert(bool assertion, string message)
		{
		}

		// Token: 0x060018C6 RID: 6342 RVA: 0x00003A85 File Offset: 0x00001C85
		[Conditional("DBG")]
		internal static void Assert(bool assertion)
		{
		}

		// Token: 0x060018C7 RID: 6343 RVA: 0x00003A85 File Offset: 0x00001C85
		[Conditional("DBG")]
		internal static void Fail(string message)
		{
		}

		// Token: 0x060018C8 RID: 6344 RVA: 0x0000782E File Offset: 0x00005A2E
		internal static bool IsTagEnabled(string tagName)
		{
			return false;
		}

		// Token: 0x060018C9 RID: 6345 RVA: 0x0000782E File Offset: 0x00005A2E
		internal static bool IsTagPresent(string tagName)
		{
			return false;
		}

		// Token: 0x060018CA RID: 6346 RVA: 0x0004CAAF File Offset: 0x0004ACAF
		internal static bool IsDebuggerPresent()
		{
			return Debug.NativeMethods.IsDebuggerPresent() || Debugger.IsAttached;
		}

		// Token: 0x060018CB RID: 6347 RVA: 0x00003A85 File Offset: 0x00001C85
		[Conditional("DBG")]
		internal static void Break()
		{
		}

		// Token: 0x060018CC RID: 6348 RVA: 0x00003A85 File Offset: 0x00001C85
		[Conditional("DBG")]
		internal static void AlwaysValidate(string tagName)
		{
		}

		// Token: 0x060018CD RID: 6349 RVA: 0x00003A85 File Offset: 0x00001C85
		[Conditional("DBG")]
		internal static void CheckValid(bool assertion, string message)
		{
		}

		// Token: 0x060018CE RID: 6350 RVA: 0x00003A85 File Offset: 0x00001C85
		[Conditional("DBG")]
		internal static void Validate(object obj)
		{
		}

		// Token: 0x060018CF RID: 6351 RVA: 0x00003A85 File Offset: 0x00001C85
		[Conditional("DBG")]
		internal static void ValidateArrayBounds<T>(T[] array, int offset, int count)
		{
		}

		// Token: 0x060018D0 RID: 6352 RVA: 0x00003A85 File Offset: 0x00001C85
		[Conditional("DBG")]
		internal static void Validate(string tagName, object obj)
		{
		}

		// Token: 0x060018D1 RID: 6353 RVA: 0x00003A85 File Offset: 0x00001C85
		[Conditional("DBG")]
		internal static void Dump(string tagName, object obj)
		{
		}

		// Token: 0x060018D2 RID: 6354 RVA: 0x00028862 File Offset: 0x00026A62
		internal static string FormatUtcDate(DateTime utcTime)
		{
			return string.Empty;
		}

		// Token: 0x060018D3 RID: 6355 RVA: 0x00028862 File Offset: 0x00026A62
		internal static string FormatLocalDate(DateTime localTime)
		{
			return string.Empty;
		}

		// Token: 0x04001789 RID: 6025
		internal const string TAG_INTERNAL = "Internal";

		// Token: 0x0400178A RID: 6026
		internal const string TAG_EXTERNAL = "External";

		// Token: 0x0400178B RID: 6027
		internal const string TAG_ALL = "*";

		// Token: 0x0400178C RID: 6028
		internal const string DATE_FORMAT = "yyyy/MM/dd HH:mm:ss.ffff";

		// Token: 0x0400178D RID: 6029
		internal const string TIME_FORMAT = "HH:mm:ss:ffff";

		// Token: 0x02000949 RID: 2377
		[SuppressUnmanagedCodeSecurity]
		private static class NativeMethods
		{
			// Token: 0x06006989 RID: 27017
			[DllImport("kernel32.dll")]
			internal static extern bool IsDebuggerPresent();
		}
	}
}
