using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200012A RID: 298
	[Guid("00020974-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TextColumn
	{
		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06000BE5 RID: 3045
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06000BE6 RID: 3046
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06000BE7 RID: 3047
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06000BE8 RID: 3048
		// (set) Token: 0x06000BE9 RID: 3049
		[DispId(100)]
		float Width { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x06000BEA RID: 3050
		// (set) Token: 0x06000BEB RID: 3051
		[DispId(101)]
		float SpaceAfter { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
