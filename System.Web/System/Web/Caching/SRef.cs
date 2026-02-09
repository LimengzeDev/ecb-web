using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;

namespace System.Web.Caching
{
	// Token: 0x02000893 RID: 2195
	internal class SRef
	{
		// Token: 0x0600671A RID: 26394 RVA: 0x0016BE28 File Offset: 0x0016A028
		internal SRef(object target)
		{
			this._sizedRef = HttpRuntime.CreateNonPublicInstance(SRef.s_type, new object[]
			{
				target
			});
		}

		// Token: 0x17001CC8 RID: 7368
		// (get) Token: 0x0600671B RID: 26395 RVA: 0x0016BE4C File Offset: 0x0016A04C
		internal long ApproximateSize
		{
			[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
			get
			{
				object obj = SRef.s_type.InvokeMember("ApproximateSize", BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty, null, this._sizedRef, null, CultureInfo.InvariantCulture);
				return this._lastReportedSize = (long)obj;
			}
		}

		// Token: 0x0600671C RID: 26396 RVA: 0x0016BE8A File Offset: 0x0016A08A
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		internal void Dispose()
		{
			SRef.s_type.InvokeMember("Dispose", BindingFlags.Instance | BindingFlags.Public | BindingFlags.InvokeMethod, null, this._sizedRef, null, CultureInfo.InvariantCulture);
		}

		// Token: 0x0400353C RID: 13628
		private static Type s_type = Type.GetType("System.SizedReference", true, false);

		// Token: 0x0400353D RID: 13629
		private object _sizedRef;

		// Token: 0x0400353E RID: 13630
		private long _lastReportedSize;
	}
}
