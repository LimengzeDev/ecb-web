using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000158 RID: 344
	[Guid("000209B2-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TextFrame
	{
		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x06000F3E RID: 3902
		[DispId(8000)]
		Application Application { [DispId(8000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x06000F3F RID: 3903
		[DispId(8001)]
		int Creator { [DispId(8001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x06000F40 RID: 3904
		[DispId(1)]
		Shape Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x06000F41 RID: 3905
		// (set) Token: 0x06000F42 RID: 3906
		[DispId(100)]
		float MarginBottom { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x06000F43 RID: 3907
		// (set) Token: 0x06000F44 RID: 3908
		[DispId(101)]
		float MarginLeft { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x06000F45 RID: 3909
		// (set) Token: 0x06000F46 RID: 3910
		[DispId(102)]
		float MarginRight { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06000F47 RID: 3911
		// (set) Token: 0x06000F48 RID: 3912
		[DispId(103)]
		float MarginTop { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x06000F49 RID: 3913
		// (set) Token: 0x06000F4A RID: 3914
		[DispId(104)]
		MsoTextOrientation Orientation { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06000F4B RID: 3915
		[DispId(1001)]
		Range TextRange { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06000F4C RID: 3916
		[DispId(1002)]
		Range ContainingRange { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x06000F4D RID: 3917
		// (set) Token: 0x06000F4E RID: 3918
		[DispId(5001)]
		TextFrame Next { [DispId(5001)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(5001)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x06000F4F RID: 3919
		// (set) Token: 0x06000F50 RID: 3920
		[DispId(5002)]
		TextFrame Previous { [DispId(5002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(5002)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x06000F51 RID: 3921
		[DispId(5003)]
		bool Overflowing { [DispId(5003)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x06000F52 RID: 3922
		[DispId(5008)]
		int HasText { [DispId(5008)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000F53 RID: 3923
		[DispId(5004)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BreakForwardLink();

		// Token: 0x06000F54 RID: 3924
		[DispId(5006)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool ValidLinkTarget([MarshalAs(UnmanagedType.Interface)] [In] TextFrame TargetTextFrame);

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x06000F55 RID: 3925
		// (set) Token: 0x06000F56 RID: 3926
		[DispId(5009)]
		int AutoSize { [DispId(5009)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5009)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x06000F57 RID: 3927
		// (set) Token: 0x06000F58 RID: 3928
		[DispId(5010)]
		int WordWrap { [DispId(5010)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5010)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
