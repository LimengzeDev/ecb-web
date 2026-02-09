using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000290 RID: 656
	[InterfaceType(2)]
	[Guid("00024467-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface Protection
	{
		// Token: 0x17001BD9 RID: 7129
		// (get) Token: 0x0600377F RID: 14207
		[DispId(2032)]
		bool AllowFormattingCells { [DispId(2032)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BDA RID: 7130
		// (get) Token: 0x06003780 RID: 14208
		[DispId(2033)]
		bool AllowFormattingColumns { [DispId(2033)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BDB RID: 7131
		// (get) Token: 0x06003781 RID: 14209
		[DispId(2034)]
		bool AllowFormattingRows { [DispId(2034)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BDC RID: 7132
		// (get) Token: 0x06003782 RID: 14210
		[DispId(2035)]
		bool AllowInsertingColumns { [DispId(2035)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BDD RID: 7133
		// (get) Token: 0x06003783 RID: 14211
		[DispId(2036)]
		bool AllowInsertingRows { [DispId(2036)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BDE RID: 7134
		// (get) Token: 0x06003784 RID: 14212
		[DispId(2037)]
		bool AllowInsertingHyperlinks { [DispId(2037)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BDF RID: 7135
		// (get) Token: 0x06003785 RID: 14213
		[DispId(2038)]
		bool AllowDeletingColumns { [DispId(2038)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BE0 RID: 7136
		// (get) Token: 0x06003786 RID: 14214
		[DispId(2039)]
		bool AllowDeletingRows { [DispId(2039)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BE1 RID: 7137
		// (get) Token: 0x06003787 RID: 14215
		[DispId(2040)]
		bool AllowSorting { [DispId(2040)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BE2 RID: 7138
		// (get) Token: 0x06003788 RID: 14216
		[DispId(2041)]
		bool AllowFiltering { [DispId(2041)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BE3 RID: 7139
		// (get) Token: 0x06003789 RID: 14217
		[DispId(2042)]
		bool AllowUsingPivotTables { [DispId(2042)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BE4 RID: 7140
		// (get) Token: 0x0600378A RID: 14218
		[DispId(2236)]
		AllowEditRanges AllowEditRanges { [DispId(2236)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
