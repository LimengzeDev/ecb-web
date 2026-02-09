using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000177 RID: 375
	[TypeLibType(4112)]
	[Guid("000208C7-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IFloor
	{
		// Token: 0x17000CA6 RID: 3238
		// (get) Token: 0x06001A3A RID: 6714
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CA7 RID: 3239
		// (get) Token: 0x06001A3B RID: 6715
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CA8 RID: 3240
		// (get) Token: 0x06001A3C RID: 6716
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000CA9 RID: 3241
		// (get) Token: 0x06001A3D RID: 6717
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001A3E RID: 6718
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x06001A3F RID: 6719
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001A40 RID: 6720
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x06001A41 RID: 6721
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x06001A42 RID: 6722
		[DispId(1663)]
		ChartFillFormat Fill { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x06001A43 RID: 6723
		// (set) Token: 0x06001A44 RID: 6724
		[DispId(161)]
		object PictureType { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06001A45 RID: 6725
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Paste();
	}
}
