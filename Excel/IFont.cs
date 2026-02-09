using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000D5 RID: 213
	[Guid("0002084D-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IFont
	{
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000107 RID: 263
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000108 RID: 264
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000109 RID: 265
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600010A RID: 266
		// (set) Token: 0x0600010B RID: 267
		[DispId(180)]
		object Background { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600010C RID: 268
		// (set) Token: 0x0600010D RID: 269
		[DispId(96)]
		object Bold { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600010E RID: 270
		// (set) Token: 0x0600010F RID: 271
		[DispId(99)]
		object Color { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000110 RID: 272
		// (set) Token: 0x06000111 RID: 273
		[DispId(97)]
		object ColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000112 RID: 274
		// (set) Token: 0x06000113 RID: 275
		[DispId(177)]
		object FontStyle { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000114 RID: 276
		// (set) Token: 0x06000115 RID: 277
		[DispId(101)]
		object Italic { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000116 RID: 278
		// (set) Token: 0x06000117 RID: 279
		[DispId(110)]
		object Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000118 RID: 280
		// (set) Token: 0x06000119 RID: 281
		[DispId(221)]
		object OutlineFont { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600011A RID: 282
		// (set) Token: 0x0600011B RID: 283
		[DispId(103)]
		object Shadow { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600011C RID: 284
		// (set) Token: 0x0600011D RID: 285
		[DispId(104)]
		object Size { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600011E RID: 286
		// (set) Token: 0x0600011F RID: 287
		[DispId(105)]
		object Strikethrough { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000120 RID: 288
		// (set) Token: 0x06000121 RID: 289
		[DispId(179)]
		object Subscript { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000122 RID: 290
		// (set) Token: 0x06000123 RID: 291
		[DispId(178)]
		object Superscript { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000124 RID: 292
		// (set) Token: 0x06000125 RID: 293
		[DispId(106)]
		object Underline { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
