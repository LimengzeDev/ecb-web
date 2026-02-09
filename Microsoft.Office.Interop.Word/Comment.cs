using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000FA RID: 250
	[Guid("0002093D-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Comment
	{
		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x0600084C RID: 2124
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x0600084D RID: 2125
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x0600084E RID: 2126
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x0600084F RID: 2127
		[DispId(1003)]
		Range Range { [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06000850 RID: 2128
		[DispId(1004)]
		Range Reference { [DispId(1004)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06000851 RID: 2129
		[DispId(1005)]
		Range Scope { [DispId(1005)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06000852 RID: 2130
		[DispId(1006)]
		int Index { [DispId(1006)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06000853 RID: 2131
		// (set) Token: 0x06000854 RID: 2132
		[DispId(1007)]
		string Author { [DispId(1007)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1007)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06000855 RID: 2133
		// (set) Token: 0x06000856 RID: 2134
		[DispId(1008)]
		string Initial { [DispId(1008)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1008)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06000857 RID: 2135
		// (set) Token: 0x06000858 RID: 2136
		[DispId(1009)]
		bool ShowTip { [DispId(1009)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1009)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000859 RID: 2137
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600085A RID: 2138
		[DispId(1011)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Edit();

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x0600085B RID: 2139
		[DispId(1010)]
		DateTime Date { [DispId(1010)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x0600085C RID: 2140
		[DispId(1012)]
		bool IsInk { [DispId(1012)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
