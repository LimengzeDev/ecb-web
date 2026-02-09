using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200010E RID: 270
	[TypeLibType(4288)]
	[DefaultMember("Valid")]
	[Guid("00020927-0000-0000-C000-000000000046")]
	[ComImport]
	public interface TextInput
	{
		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x060009D9 RID: 2521
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x060009DA RID: 2522
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x060009DB RID: 2523
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x060009DC RID: 2524
		[DispId(0)]
		[IndexerName("Valid")]
		bool Valid { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x060009DD RID: 2525
		// (set) Token: 0x060009DE RID: 2526
		[DispId(1)]
		string Default { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x060009DF RID: 2527
		[DispId(2)]
		WdTextFormFieldType Type { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x060009E0 RID: 2528
		[DispId(3)]
		string Format { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x060009E1 RID: 2529
		// (set) Token: 0x060009E2 RID: 2530
		[DispId(4)]
		int Width { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060009E3 RID: 2531
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Clear();

		// Token: 0x060009E4 RID: 2532
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EditType([In] WdTextFormFieldType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Enabled);
	}
}
