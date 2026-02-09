using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200014A RID: 330
	[TypeLibType(4288)]
	[Guid("00020994-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ListGallery
	{
		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06000DFC RID: 3580
		[DispId(1)]
		ListTemplates ListTemplates { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06000DFD RID: 3581
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x06000DFE RID: 3582
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x06000DFF RID: 3583
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x06000E00 RID: 3584
		[DispId(101)]
		bool Modified { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000E01 RID: 3585
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset([In] int Index);
	}
}
