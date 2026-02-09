using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x02000009 RID: 9
	[Guid("000C031B-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ShadowFormat : _IMsoDispObj
	{
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600006F RID: 111
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000070 RID: 112
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000071 RID: 113
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000072 RID: 114
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementOffsetX([In] float Increment);

		// Token: 0x06000073 RID: 115
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementOffsetY([In] float Increment);

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000074 RID: 116
		// (set) Token: 0x06000075 RID: 117
		[DispId(100)]
		ColorFormat ForeColor { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000076 RID: 118
		// (set) Token: 0x06000077 RID: 119
		[DispId(101)]
		MsoTriState Obscured { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000078 RID: 120
		// (set) Token: 0x06000079 RID: 121
		[DispId(102)]
		float OffsetX { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600007A RID: 122
		// (set) Token: 0x0600007B RID: 123
		[DispId(103)]
		float OffsetY { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600007C RID: 124
		// (set) Token: 0x0600007D RID: 125
		[DispId(104)]
		float Transparency { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600007E RID: 126
		// (set) Token: 0x0600007F RID: 127
		[DispId(105)]
		MsoShadowType Type { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000080 RID: 128
		// (set) Token: 0x06000081 RID: 129
		[DispId(106)]
		MsoTriState Visible { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
