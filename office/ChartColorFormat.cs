using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001AB RID: 427
	[DefaultMember("_Default")]
	[Guid("000C171D-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ChartColorFormat
	{
		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06000D61 RID: 3425
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06000D62 RID: 3426
		// (set) Token: 0x06000D63 RID: 3427
		[DispId(1646)]
		int SchemeColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06000D64 RID: 3428
		// (set) Token: 0x06000D65 RID: 3429
		[DispId(1055)]
		int RGB { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06000D66 RID: 3430
		[DispId(0)]
		[IndexerName("_Default")]
		int _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06000D67 RID: 3431
		[DispId(108)]
		int Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06000D68 RID: 3432
		[DispId(148)]
		object Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06000D69 RID: 3433
		[DispId(149)]
		int Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
