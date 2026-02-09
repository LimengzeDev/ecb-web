using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001AA RID: 426
	[Guid("00024464-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ISmartTagOptions
	{
		// Token: 0x17000EE1 RID: 3809
		// (get) Token: 0x06001DCE RID: 7630
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EE2 RID: 3810
		// (get) Token: 0x06001DCF RID: 7631
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EE3 RID: 3811
		// (get) Token: 0x06001DD0 RID: 7632
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EE4 RID: 3812
		// (get) Token: 0x06001DD1 RID: 7633
		// (set) Token: 0x06001DD2 RID: 7634
		[DispId(2218)]
		XlSmartTagDisplayMode DisplaySmartTags { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EE5 RID: 3813
		// (get) Token: 0x06001DD3 RID: 7635
		// (set) Token: 0x06001DD4 RID: 7636
		[DispId(2219)]
		bool EmbedSmartTags { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
