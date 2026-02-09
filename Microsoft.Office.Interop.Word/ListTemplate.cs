using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000145 RID: 325
	[TypeLibType(4288)]
	[Guid("0002098F-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ListTemplate
	{
		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06000DD3 RID: 3539
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06000DD4 RID: 3540
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06000DD5 RID: 3541
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06000DD6 RID: 3542
		// (set) Token: 0x06000DD7 RID: 3543
		[DispId(1)]
		bool OutlineNumbered { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x06000DD8 RID: 3544
		// (set) Token: 0x06000DD9 RID: 3545
		[DispId(3)]
		string Name { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x06000DDA RID: 3546
		[DispId(2)]
		ListLevels ListLevels { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000DDB RID: 3547
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ListTemplate Convert([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Level);
	}
}
