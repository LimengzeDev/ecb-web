using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000131 RID: 305
	[TypeLibType(4288)]
	[Guid("0002097B-0000-0000-C000-000000000046")]
	[DefaultMember("Name")]
	[ComImport]
	public interface AutoCaption
	{
		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x06000CDB RID: 3291
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x06000CDC RID: 3292
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x06000CDD RID: 3293
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x06000CDE RID: 3294
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06000CDF RID: 3295
		// (set) Token: 0x06000CE0 RID: 3296
		[DispId(1)]
		bool AutoInsert { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06000CE1 RID: 3297
		[DispId(2)]
		int Index { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06000CE2 RID: 3298
		// (set) Token: 0x06000CE3 RID: 3299
		[DispId(3)]
		object CaptionLabel { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
