using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000258 RID: 600
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("000208C0-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Corners
	{
		// Token: 0x170019B2 RID: 6578
		// (get) Token: 0x06003414 RID: 13332
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170019B3 RID: 6579
		// (get) Token: 0x06003415 RID: 13333
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170019B4 RID: 6580
		// (get) Token: 0x06003416 RID: 13334
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170019B5 RID: 6581
		// (get) Token: 0x06003417 RID: 13335
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06003418 RID: 13336
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();
	}
}
