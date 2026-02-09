using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001B9 RID: 441
	[TypeLibType(4112)]
	[DefaultMember("_Default")]
	[Guid("00024473-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IListColumn
	{
		// Token: 0x17000F3E RID: 3902
		// (get) Token: 0x06001E62 RID: 7778
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F3F RID: 3903
		// (get) Token: 0x06001E63 RID: 7779
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F40 RID: 3904
		// (get) Token: 0x06001E64 RID: 7780
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001E65 RID: 7781
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000F41 RID: 3905
		// (get) Token: 0x06001E66 RID: 7782
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F42 RID: 3906
		// (get) Token: 0x06001E67 RID: 7783
		[DispId(2321)]
		ListDataFormat ListDataFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F43 RID: 3907
		// (get) Token: 0x06001E68 RID: 7784
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F44 RID: 3908
		// (get) Token: 0x06001E69 RID: 7785
		// (set) Token: 0x06001E6A RID: 7786
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F45 RID: 3909
		// (get) Token: 0x06001E6B RID: 7787
		[DispId(197)]
		Range Range { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F46 RID: 3910
		// (get) Token: 0x06001E6C RID: 7788
		// (set) Token: 0x06001E6D RID: 7789
		[DispId(2322)]
		XlTotalsCalculation TotalsCalculation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F47 RID: 3911
		// (get) Token: 0x06001E6E RID: 7790
		[DispId(2258)]
		XPath XPath { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F48 RID: 3912
		// (get) Token: 0x06001E6F RID: 7791
		[DispId(2323)]
		string SharePointFormula { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
