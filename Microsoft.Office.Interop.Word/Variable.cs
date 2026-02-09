using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000CE RID: 206
	[DefaultMember("Value")]
	[TypeLibType(4288)]
	[Guid("00020966-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Variable
	{
		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060002FB RID: 763
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060002FC RID: 764
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060002FD RID: 765
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060002FE RID: 766
		[DispId(1)]
		string Name { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060002FF RID: 767
		// (set) Token: 0x06000300 RID: 768
		[DispId(0)]
		[IndexerName("Value")]
		string Value { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000301 RID: 769
		[DispId(2)]
		int Index { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000302 RID: 770
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
