using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000F4 RID: 244
	[TypeLibType(4288)]
	[Guid("00020943-0000-0000-C000-000000000046")]
	[ComImport]
	public interface TwoInitialCapsException
	{
		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06000801 RID: 2049
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000802 RID: 2050
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000803 RID: 2051
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000804 RID: 2052
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000805 RID: 2053
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000806 RID: 2054
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
