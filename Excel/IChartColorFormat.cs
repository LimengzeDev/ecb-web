using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200015D RID: 349
	[DefaultMember("_Default")]
	[TypeLibType(4112)]
	[Guid("00024436-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IChartColorFormat
	{
		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x060017CE RID: 6094
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x060017CF RID: 6095
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x060017D0 RID: 6096
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x060017D1 RID: 6097
		// (set) Token: 0x060017D2 RID: 6098
		[DispId(1646)]
		int SchemeColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x060017D3 RID: 6099
		[DispId(1055)]
		int RGB { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x060017D4 RID: 6100
		[DispId(0)]
		[IndexerName("_Default")]
		int _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x060017D5 RID: 6101
		[DispId(108)]
		int Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
