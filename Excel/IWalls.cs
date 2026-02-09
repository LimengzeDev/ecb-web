using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000178 RID: 376
	[TypeLibType(4112)]
	[Guid("000208C8-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IWalls
	{
		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x06001A46 RID: 6726
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x06001A47 RID: 6727
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x06001A48 RID: 6728
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x06001A49 RID: 6729
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001A4A RID: 6730
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000CB2 RID: 3250
		// (get) Token: 0x06001A4B RID: 6731
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001A4C RID: 6732
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x17000CB3 RID: 3251
		// (get) Token: 0x06001A4D RID: 6733
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CB4 RID: 3252
		// (get) Token: 0x06001A4E RID: 6734
		[DispId(1663)]
		ChartFillFormat Fill { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CB5 RID: 3253
		// (get) Token: 0x06001A4F RID: 6735
		// (set) Token: 0x06001A50 RID: 6736
		[DispId(161)]
		object PictureType { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06001A51 RID: 6737
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Paste();

		// Token: 0x17000CB6 RID: 3254
		// (get) Token: 0x06001A52 RID: 6738
		// (set) Token: 0x06001A53 RID: 6739
		[DispId(162)]
		object PictureUnit { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
