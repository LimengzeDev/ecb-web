using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000267 RID: 615
	[Guid("00020843-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface DataTable
	{
		// Token: 0x17001A2D RID: 6701
		// (get) Token: 0x060034D1 RID: 13521
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A2E RID: 6702
		// (get) Token: 0x060034D2 RID: 13522
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A2F RID: 6703
		// (get) Token: 0x060034D3 RID: 13523
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001A30 RID: 6704
		// (get) Token: 0x060034D4 RID: 13524
		// (set) Token: 0x060034D5 RID: 13525
		[DispId(171)]
		bool ShowLegendKey { [DispId(171)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(171)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A31 RID: 6705
		// (get) Token: 0x060034D6 RID: 13526
		// (set) Token: 0x060034D7 RID: 13527
		[DispId(1671)]
		bool HasBorderHorizontal { [DispId(1671)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1671)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A32 RID: 6706
		// (get) Token: 0x060034D8 RID: 13528
		// (set) Token: 0x060034D9 RID: 13529
		[DispId(1672)]
		bool HasBorderVertical { [DispId(1672)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1672)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A33 RID: 6707
		// (get) Token: 0x060034DA RID: 13530
		// (set) Token: 0x060034DB RID: 13531
		[DispId(1673)]
		bool HasBorderOutline { [DispId(1673)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1673)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A34 RID: 6708
		// (get) Token: 0x060034DC RID: 13532
		[DispId(128)]
		Border Border { [DispId(128)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A35 RID: 6709
		// (get) Token: 0x060034DD RID: 13533
		[DispId(146)]
		Font Font { [DispId(146)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060034DE RID: 13534
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x060034DF RID: 13535
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17001A36 RID: 6710
		// (get) Token: 0x060034E0 RID: 13536
		// (set) Token: 0x060034E1 RID: 13537
		[DispId(1525)]
		object AutoScaleFont { [DispId(1525)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1525)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
