using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000151 RID: 337
	[Guid("0002442C-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IODBCError
	{
		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x0600172B RID: 5931
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x0600172C RID: 5932
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x0600172D RID: 5933
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x0600172E RID: 5934
		[DispId(1603)]
		string SqlState { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x0600172F RID: 5935
		[DispId(1490)]
		string ErrorString { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
