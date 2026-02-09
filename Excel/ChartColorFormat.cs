using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000246 RID: 582
	[Guid("00024436-0000-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface ChartColorFormat
	{
		// Token: 0x17001876 RID: 6262
		// (get) Token: 0x060031E1 RID: 12769
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001877 RID: 6263
		// (get) Token: 0x060031E2 RID: 12770
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001878 RID: 6264
		// (get) Token: 0x060031E3 RID: 12771
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001879 RID: 6265
		// (get) Token: 0x060031E4 RID: 12772
		// (set) Token: 0x060031E5 RID: 12773
		[DispId(1646)]
		int SchemeColor { [DispId(1646)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1646)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700187A RID: 6266
		// (get) Token: 0x060031E6 RID: 12774
		[DispId(1055)]
		int RGB { [DispId(1055)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700187B RID: 6267
		// (get) Token: 0x060031E7 RID: 12775
		[DispId(0)]
		[IndexerName("_Default")]
		int _Default { [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700187C RID: 6268
		// (get) Token: 0x060031E8 RID: 12776
		[DispId(108)]
		int Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }
	}
}
