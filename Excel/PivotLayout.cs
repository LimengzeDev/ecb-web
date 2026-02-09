using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000277 RID: 631
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("0002444A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface PivotLayout
	{
		// Token: 0x17001AFF RID: 6911
		// (get) Token: 0x06003643 RID: 13891
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B00 RID: 6912
		// (get) Token: 0x06003644 RID: 13892
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B01 RID: 6913
		// (get) Token: 0x06003645 RID: 13893
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001B02 RID: 6914
		// (get) Token: 0x06003646 RID: 13894
		[DispId(713)]
		object ColumnFields { [DispId(713)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001B03 RID: 6915
		// (get) Token: 0x06003647 RID: 13895
		[DispId(715)]
		object DataFields { [DispId(715)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001B04 RID: 6916
		// (get) Token: 0x06003648 RID: 13896
		[DispId(714)]
		object PageFields { [DispId(714)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001B05 RID: 6917
		// (get) Token: 0x06003649 RID: 13897
		[DispId(712)]
		object RowFields { [TypeLibFunc(64)] [DispId(712)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001B06 RID: 6918
		// (get) Token: 0x0600364A RID: 13898
		[DispId(711)]
		object HiddenFields { [TypeLibFunc(64)] [DispId(711)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001B07 RID: 6919
		// (get) Token: 0x0600364B RID: 13899
		[DispId(710)]
		object VisibleFields { [TypeLibFunc(64)] [DispId(710)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001B08 RID: 6920
		// (get) Token: 0x0600364C RID: 13900
		[DispId(718)]
		object PivotFields { [TypeLibFunc(64)] [DispId(718)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001B09 RID: 6921
		// (get) Token: 0x0600364D RID: 13901
		[DispId(1839)]
		CubeFields CubeFields { [DispId(1839)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B0A RID: 6922
		// (get) Token: 0x0600364E RID: 13902
		[DispId(1496)]
		PivotCache PivotCache { [DispId(1496)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B0B RID: 6923
		// (get) Token: 0x0600364F RID: 13903
		[DispId(716)]
		PivotTable PivotTable { [DispId(716)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B0C RID: 6924
		// (get) Token: 0x06003650 RID: 13904
		// (set) Token: 0x06003651 RID: 13905
		[DispId(698)]
		string InnerDetail { [DispId(698)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(698)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06003652 RID: 13906
		[DispId(708)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void AddFields([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AppendField);
	}
}
