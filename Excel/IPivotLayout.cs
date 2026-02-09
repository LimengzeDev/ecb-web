using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000191 RID: 401
	[TypeLibType(4112)]
	[Guid("0002444A-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IPivotLayout
	{
		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x06001C83 RID: 7299
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x06001C84 RID: 7300
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x06001C85 RID: 7301
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x06001C86 RID: 7302
		[DispId(713)]
		object ColumnFields { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x06001C87 RID: 7303
		[DispId(715)]
		object DataFields { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x06001C88 RID: 7304
		[DispId(714)]
		object PageFields { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x06001C89 RID: 7305
		[DispId(712)]
		object RowFields { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x06001C8A RID: 7306
		[DispId(711)]
		object HiddenFields { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x06001C8B RID: 7307
		[DispId(710)]
		object VisibleFields { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E02 RID: 3586
		// (get) Token: 0x06001C8C RID: 7308
		[DispId(718)]
		object PivotFields { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E03 RID: 3587
		// (get) Token: 0x06001C8D RID: 7309
		[DispId(1839)]
		CubeFields CubeFields { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E04 RID: 3588
		// (get) Token: 0x06001C8E RID: 7310
		[DispId(1496)]
		PivotCache PivotCache { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x06001C8F RID: 7311
		[DispId(716)]
		PivotTable PivotTable { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E06 RID: 3590
		// (get) Token: 0x06001C90 RID: 7312
		// (set) Token: 0x06001C91 RID: 7313
		[DispId(698)]
		string InnerDetail { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001C92 RID: 7314
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddFields([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AppendField);
	}
}
