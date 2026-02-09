using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000148 RID: 328
	[Guid("00020992-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface List
	{
		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x06000DE9 RID: 3561
		[DispId(1)]
		Range Range { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06000DEA RID: 3562
		[DispId(2)]
		ListParagraphs ListParagraphs { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06000DEB RID: 3563
		[DispId(3)]
		bool SingleListTemplate { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x06000DEC RID: 3564
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06000DED RID: 3565
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06000DEE RID: 3566
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000DEF RID: 3567
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ConvertNumbersToText([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType);

		// Token: 0x06000DF0 RID: 3568
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveNumbers([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType);

		// Token: 0x06000DF1 RID: 3569
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int CountNumberedItems([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Level);

		// Token: 0x06000DF2 RID: 3570
		[TypeLibFunc(64)]
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyListTemplateOld([MarshalAs(UnmanagedType.Interface)] [In] ListTemplate ListTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ContinuePreviousList);

		// Token: 0x06000DF3 RID: 3571
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		WdContinue CanContinuePreviousList([MarshalAs(UnmanagedType.Interface)] [In] ListTemplate ListTemplate);

		// Token: 0x06000DF4 RID: 3572
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyListTemplate([MarshalAs(UnmanagedType.Interface)] [In] ListTemplate ListTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ContinuePreviousList, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultListBehavior);

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06000DF5 RID: 3573
		[DispId(4)]
		string StyleName { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
