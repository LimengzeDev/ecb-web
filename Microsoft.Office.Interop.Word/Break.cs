using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000258 RID: 600
	[TypeLibType(4288)]
	[Guid("79635BF1-BD1D-4B3F-A520-C1106F1AAAD8")]
	[ComImport]
	public interface Break
	{
		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x06001B33 RID: 6963
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x06001B34 RID: 6964
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x06001B35 RID: 6965
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x06001B36 RID: 6966
		[DispId(2)]
		Range Range { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x06001B37 RID: 6967
		[DispId(3)]
		int PageIndex { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
