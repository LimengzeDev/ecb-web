using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200015B RID: 347
	[TypeLibType(4288)]
	[Guid("000209A6-0000-0000-C000-000000000046")]
	[DefaultMember("Percentage")]
	[ComImport]
	public interface Zoom
	{
		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x06001008 RID: 4104
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x06001009 RID: 4105
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x0600100A RID: 4106
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x0600100B RID: 4107
		// (set) Token: 0x0600100C RID: 4108
		[DispId(0)]
		[IndexerName("Percentage")]
		int Percentage { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x0600100D RID: 4109
		// (set) Token: 0x0600100E RID: 4110
		[DispId(1)]
		WdPageFit PageFit { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x0600100F RID: 4111
		// (set) Token: 0x06001010 RID: 4112
		[DispId(2)]
		int PageRows { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06001011 RID: 4113
		// (set) Token: 0x06001012 RID: 4114
		[DispId(3)]
		int PageColumns { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
