using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000DA RID: 218
	[TypeLibType(4304)]
	[Guid("000CD100-0000-0000-C000-000000000046")]
	[ComImport]
	public interface WebComponent
	{
		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x060007B1 RID: 1969
		[DispId(1)]
		object Shape { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x060007B2 RID: 1970
		// (set) Token: 0x060007B3 RID: 1971
		[DispId(2)]
		string URL { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x060007B4 RID: 1972
		// (set) Token: 0x060007B5 RID: 1973
		[DispId(3)]
		string HTML { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x060007B6 RID: 1974
		// (set) Token: 0x060007B7 RID: 1975
		[DispId(4)]
		string Name { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x060007B8 RID: 1976
		// (set) Token: 0x060007B9 RID: 1977
		[DispId(5)]
		int Width { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x060007BA RID: 1978
		// (set) Token: 0x060007BB RID: 1979
		[DispId(6)]
		int Height { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060007BC RID: 1980
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetPlaceHolderGraphic([MarshalAs(UnmanagedType.BStr)] [In] string PlaceHolderGraphic);

		// Token: 0x060007BD RID: 1981
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Commit();

		// Token: 0x060007BE RID: 1982
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Revert();
	}
}
