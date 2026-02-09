using System;
using System.Runtime.InteropServices;

namespace System.Web.Caching
{
	// Token: 0x020008A1 RID: 2209
	[StructLayout(LayoutKind.Explicit)]
	internal struct UsageEntry
	{
		// Token: 0x0400358B RID: 13707
		[FieldOffset(0)]
		internal UsageEntryLink _ref1;

		// Token: 0x0400358C RID: 13708
		[FieldOffset(4)]
		internal int _cFree;

		// Token: 0x0400358D RID: 13709
		[FieldOffset(8)]
		internal UsageEntryLink _ref2;

		// Token: 0x0400358E RID: 13710
		[FieldOffset(16)]
		internal DateTime _utcDate;

		// Token: 0x0400358F RID: 13711
		[FieldOffset(24)]
		internal CacheEntry _cacheEntry;
	}
}
