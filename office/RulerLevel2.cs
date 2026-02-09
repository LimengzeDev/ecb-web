using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001CE RID: 462
	[TypeLibType(4288)]
	[Guid("000C03C3-0000-0000-C000-000000000046")]
	[ComImport]
	public interface RulerLevel2 : _IMsoDispObj
	{
		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x060010AC RID: 4268
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x060010AD RID: 4269
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x060010AE RID: 4270
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x060010AF RID: 4271
		// (set) Token: 0x060010B0 RID: 4272
		[DispId(2)]
		float FirstMargin { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x060010B1 RID: 4273
		// (set) Token: 0x060010B2 RID: 4274
		[DispId(3)]
		float LeftMargin { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
