using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000266 RID: 614
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("AED7E08C-14F0-4F33-921D-4C5353137BF6")]
	[ComImport]
	public interface Editors
	{
		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x06001BC2 RID: 7106
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x06001BC3 RID: 7107
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E3E RID: 3646
		// (get) Token: 0x06001BC4 RID: 7108
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E3F RID: 3647
		// (get) Token: 0x06001BC5 RID: 7109
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001BC6 RID: 7110
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Editor Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x06001BC7 RID: 7111
		[DispId(501)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Editor Add([MarshalAs(UnmanagedType.Struct)] [In] ref object EditorID);
	}
}
