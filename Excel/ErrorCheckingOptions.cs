using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000284 RID: 644
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("0002445B-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ErrorCheckingOptions
	{
		// Token: 0x17001B7F RID: 7039
		// (get) Token: 0x060036FC RID: 14076
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B80 RID: 7040
		// (get) Token: 0x060036FD RID: 14077
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B81 RID: 7041
		// (get) Token: 0x060036FE RID: 14078
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001B82 RID: 7042
		// (get) Token: 0x060036FF RID: 14079
		// (set) Token: 0x06003700 RID: 14080
		[DispId(2201)]
		bool BackgroundChecking { [DispId(2201)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2201)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B83 RID: 7043
		// (get) Token: 0x06003701 RID: 14081
		// (set) Token: 0x06003702 RID: 14082
		[DispId(2202)]
		XlColorIndex IndicatorColorIndex { [DispId(2202)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2202)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B84 RID: 7044
		// (get) Token: 0x06003703 RID: 14083
		// (set) Token: 0x06003704 RID: 14084
		[DispId(2203)]
		bool EvaluateToError { [DispId(2203)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2203)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B85 RID: 7045
		// (get) Token: 0x06003705 RID: 14085
		// (set) Token: 0x06003706 RID: 14086
		[DispId(2204)]
		bool TextDate { [DispId(2204)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2204)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B86 RID: 7046
		// (get) Token: 0x06003707 RID: 14087
		// (set) Token: 0x06003708 RID: 14088
		[DispId(2205)]
		bool NumberAsText { [DispId(2205)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2205)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B87 RID: 7047
		// (get) Token: 0x06003709 RID: 14089
		// (set) Token: 0x0600370A RID: 14090
		[DispId(2206)]
		bool InconsistentFormula { [DispId(2206)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2206)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B88 RID: 7048
		// (get) Token: 0x0600370B RID: 14091
		// (set) Token: 0x0600370C RID: 14092
		[DispId(2207)]
		bool OmittedCells { [DispId(2207)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2207)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B89 RID: 7049
		// (get) Token: 0x0600370D RID: 14093
		// (set) Token: 0x0600370E RID: 14094
		[DispId(2208)]
		bool UnlockedFormulaCells { [DispId(2208)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2208)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B8A RID: 7050
		// (get) Token: 0x0600370F RID: 14095
		// (set) Token: 0x06003710 RID: 14096
		[DispId(2209)]
		bool EmptyCellReferences { [DispId(2209)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2209)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B8B RID: 7051
		// (get) Token: 0x06003711 RID: 14097
		// (set) Token: 0x06003712 RID: 14098
		[DispId(2296)]
		bool ListDataValidation { [DispId(2296)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2296)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
