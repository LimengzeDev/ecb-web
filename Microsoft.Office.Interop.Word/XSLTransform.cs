using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000264 RID: 612
	[TypeLibType(4288)]
	[Guid("E3124493-7D6A-410F-9A48-CC822C033CEC")]
	[ComImport]
	public interface XSLTransform
	{
		// Token: 0x17000E32 RID: 3634
		// (get) Token: 0x06001BB3 RID: 7091
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E33 RID: 3635
		// (get) Token: 0x06001BB4 RID: 7092
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E34 RID: 3636
		// (get) Token: 0x06001BB5 RID: 7093
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x06001BB6 RID: 7094
		// (set) Token: 0x06001BB7 RID: 7095
		[DispId(2)]
		string Alias { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E36 RID: 3638
		// (get) Token: 0x06001BB8 RID: 7096
		// (set) Token: 0x06001BB9 RID: 7097
		[DispId(3)]
		string Location { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001BBA RID: 7098
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
