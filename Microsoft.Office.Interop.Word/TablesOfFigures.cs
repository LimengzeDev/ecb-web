using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000113 RID: 275
	[TypeLibType(4288)]
	[Guid("00020922-0000-0000-C000-000000000046")]
	[ComImport]
	public interface TablesOfFigures : IEnumerable
	{
		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06000A09 RID: 2569
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06000A0A RID: 2570
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06000A0B RID: 2571
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000A0C RID: 2572
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06000A0D RID: 2573
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06000A0E RID: 2574
		// (set) Token: 0x06000A0F RID: 2575
		[DispId(2)]
		WdTofFormat Format { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000573 RID: 1395
		[DispId(0)]
		TableOfFigures this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000A11 RID: 2577
		[TypeLibFunc(64)]
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TableOfFigures AddOld([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Caption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludeLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseHeadingStyles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UpperHeadingLevel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LowerHeadingLevel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TableID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RightAlignPageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludePageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddedStyles);

		// Token: 0x06000A12 RID: 2578
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Field MarkEntry([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Entry, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EntryAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TableID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Level);

		// Token: 0x06000A13 RID: 2579
		[DispId(444)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TableOfFigures Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Caption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludeLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseHeadingStyles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UpperHeadingLevel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LowerHeadingLevel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TableID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RightAlignPageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludePageNumbers, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddedStyles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseHyperlinks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HidePageNumbersInWeb);
	}
}
