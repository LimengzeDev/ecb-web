using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000116 RID: 278
	[Guid("0002091F-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface MailMergeFields : IEnumerable
	{
		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06000A5D RID: 2653
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06000A5E RID: 2654
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06000A5F RID: 2655
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000A60 RID: 2656
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06000A61 RID: 2657
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700059A RID: 1434
		[DispId(0)]
		MailMergeField this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000A63 RID: 2659
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x06000A64 RID: 2660
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddAsk([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Prompt, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultAskText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AskOnce);

		// Token: 0x06000A65 RID: 2661
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddFillIn([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Prompt, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultFillInText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AskOnce);

		// Token: 0x06000A66 RID: 2662
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddIf([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.BStr)] [In] string MergeField, [In] WdMailMergeComparison Comparison, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CompareTo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TrueAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TrueText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FalseAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FalseText);

		// Token: 0x06000A67 RID: 2663
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddMergeRec([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000A68 RID: 2664
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddMergeSeq([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000A69 RID: 2665
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddNext([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000A6A RID: 2666
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddNextIf([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.BStr)] [In] string MergeField, [In] WdMailMergeComparison Comparison, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CompareTo);

		// Token: 0x06000A6B RID: 2667
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddSet([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ValueText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ValueAutoText);

		// Token: 0x06000A6C RID: 2668
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeField AddSkipIf([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.BStr)] [In] string MergeField, [In] WdMailMergeComparison Comparison, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CompareTo);
	}
}
