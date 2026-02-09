using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000232 RID: 562
	[DefaultMember("Visible")]
	[Guid("47CEF4AE-DC32-4220-8AA5-19CCC0E6633A")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Reviewer
	{
		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x06001A9B RID: 6811
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D81 RID: 3457
		// (get) Token: 0x06001A9C RID: 6812
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x06001A9D RID: 6813
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x06001A9E RID: 6814
		// (set) Token: 0x06001A9F RID: 6815
		[DispId(0)]
		[IndexerName("Visible")]
		bool Visible { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
