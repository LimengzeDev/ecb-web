using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200013C RID: 316
	[Guid("00020986-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface PageNumbers : IEnumerable
	{
		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x06000D5F RID: 3423
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x06000D60 RID: 3424
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x06000D61 RID: 3425
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000D62 RID: 3426
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06000D63 RID: 3427
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06000D64 RID: 3428
		// (set) Token: 0x06000D65 RID: 3429
		[DispId(2)]
		WdPageNumberStyle NumberStyle { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06000D66 RID: 3430
		// (set) Token: 0x06000D67 RID: 3431
		[DispId(3)]
		bool IncludeChapterNumber { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x06000D68 RID: 3432
		// (set) Token: 0x06000D69 RID: 3433
		[DispId(4)]
		int HeadingLevelForChapter { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x06000D6A RID: 3434
		// (set) Token: 0x06000D6B RID: 3435
		[DispId(5)]
		WdSeparatorType ChapterPageSeparator { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x06000D6C RID: 3436
		// (set) Token: 0x06000D6D RID: 3437
		[DispId(6)]
		bool RestartNumberingAtSection { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06000D6E RID: 3438
		// (set) Token: 0x06000D6F RID: 3439
		[DispId(7)]
		int StartingNumber { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06000D70 RID: 3440
		// (set) Token: 0x06000D71 RID: 3441
		[DispId(8)]
		bool ShowFirstPageNumber { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000739 RID: 1849
		[DispId(0)]
		PageNumber this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000D73 RID: 3443
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PageNumber Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageNumberAlignment, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FirstPage);

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x06000D74 RID: 3444
		// (set) Token: 0x06000D75 RID: 3445
		[DispId(10)]
		bool DoubleQuote { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
