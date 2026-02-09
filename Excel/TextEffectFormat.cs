using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x0200000A RID: 10
	[Guid("000C031F-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TextEffectFormat : _IMsoDispObj
	{
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000082 RID: 130
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000083 RID: 131
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000084 RID: 132
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000085 RID: 133
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ToggleVerticalText();

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000086 RID: 134
		// (set) Token: 0x06000087 RID: 135
		[DispId(100)]
		MsoTextEffectAlignment Alignment { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000088 RID: 136
		// (set) Token: 0x06000089 RID: 137
		[DispId(101)]
		MsoTriState FontBold { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600008A RID: 138
		// (set) Token: 0x0600008B RID: 139
		[DispId(102)]
		MsoTriState FontItalic { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600008C RID: 140
		// (set) Token: 0x0600008D RID: 141
		[DispId(103)]
		string FontName { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600008E RID: 142
		// (set) Token: 0x0600008F RID: 143
		[DispId(104)]
		float FontSize { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000090 RID: 144
		// (set) Token: 0x06000091 RID: 145
		[DispId(105)]
		MsoTriState KernedPairs { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000092 RID: 146
		// (set) Token: 0x06000093 RID: 147
		[DispId(106)]
		MsoTriState NormalizedHeight { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000094 RID: 148
		// (set) Token: 0x06000095 RID: 149
		[DispId(107)]
		MsoPresetTextEffectShape PresetShape { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000096 RID: 150
		// (set) Token: 0x06000097 RID: 151
		[DispId(108)]
		MsoPresetTextEffect PresetTextEffect { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000098 RID: 152
		// (set) Token: 0x06000099 RID: 153
		[DispId(109)]
		MsoTriState RotatedChars { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600009A RID: 154
		// (set) Token: 0x0600009B RID: 155
		[DispId(110)]
		string Text { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600009C RID: 156
		// (set) Token: 0x0600009D RID: 157
		[DispId(111)]
		float Tracking { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
