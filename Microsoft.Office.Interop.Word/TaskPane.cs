using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000233 RID: 563
	[Guid("B9F1A4E2-0D0A-43B7-8495-139E7ACBD840")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TaskPane
	{
		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x06001AA0 RID: 6816
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x06001AA1 RID: 6817
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x06001AA2 RID: 6818
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x06001AA3 RID: 6819
		// (set) Token: 0x06001AA4 RID: 6820
		[DispId(1003)]
		bool Visible { [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
