using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000224 RID: 548
	[TypeLibType(4288)]
	[Guid("B923FDE0-F08C-11D3-91B0-00105A0A19FD")]
	[DefaultMember("Value")]
	[ComImport]
	public interface CustomProperty
	{
		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x060019F6 RID: 6646
		[DispId(1)]
		string Name { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x060019F7 RID: 6647
		// (set) Token: 0x060019F8 RID: 6648
		[DispId(0)]
		[IndexerName("Value")]
		string Value { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D1A RID: 3354
		// (get) Token: 0x060019F9 RID: 6649
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D1B RID: 3355
		// (get) Token: 0x060019FA RID: 6650
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D1C RID: 3356
		// (get) Token: 0x060019FB RID: 6651
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060019FC RID: 6652
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
