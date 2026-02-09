using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200021D RID: 541
	[Guid("000209E6-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface EmailSignatureEntry
	{
		// Token: 0x17000CE6 RID: 3302
		// (get) Token: 0x060019A6 RID: 6566
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CE7 RID: 3303
		// (get) Token: 0x060019A7 RID: 6567
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CE8 RID: 3304
		// (get) Token: 0x060019A8 RID: 6568
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000CE9 RID: 3305
		// (get) Token: 0x060019A9 RID: 6569
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CEA RID: 3306
		// (get) Token: 0x060019AA RID: 6570
		// (set) Token: 0x060019AB RID: 6571
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060019AC RID: 6572
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
