using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000141 RID: 321
	[DefaultMember("Style")]
	[Guid("0002098B-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface HeadingStyle
	{
		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06000DA1 RID: 3489
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06000DA2 RID: 3490
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06000DA3 RID: 3491
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06000DA4 RID: 3492
		// (set) Token: 0x06000DA5 RID: 3493
		[DispId(0)]
		[IndexerName("Style")]
		object Style { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x06000DA6 RID: 3494
		// (set) Token: 0x06000DA7 RID: 3495
		[DispId(2)]
		short Level { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000DA8 RID: 3496
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
