using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000F9 RID: 249
	[TypeLibType(4288)]
	[Guid("0002093E-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Endnote
	{
		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06000845 RID: 2117
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06000846 RID: 2118
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06000847 RID: 2119
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06000848 RID: 2120
		[DispId(4)]
		Range Range { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06000849 RID: 2121
		[DispId(5)]
		Range Reference { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x0600084A RID: 2122
		[DispId(6)]
		int Index { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600084B RID: 2123
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
