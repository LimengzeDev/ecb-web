using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000F0 RID: 240
	[Guid("00020947-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface AutoCorrectEntry
	{
		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x060007E2 RID: 2018
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x060007E3 RID: 2019
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x060007E4 RID: 2020
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x060007E5 RID: 2021
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x060007E6 RID: 2022
		// (set) Token: 0x060007E7 RID: 2023
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x060007E8 RID: 2024
		// (set) Token: 0x060007E9 RID: 2025
		[DispId(3)]
		string Value { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x060007EA RID: 2026
		[DispId(4)]
		bool RichText { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060007EB RID: 2027
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060007EC RID: 2028
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Apply([MarshalAs(UnmanagedType.Interface)] [In] Range Range);
	}
}
