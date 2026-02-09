using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200019F RID: 415
	[TypeLibType(4304)]
	[Guid("000C1716-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IMsoFloor
	{
		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06000CA1 RID: 3233
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000CA2 RID: 3234
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x06000CA3 RID: 3235
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06000CA4 RID: 3236
		[DispId(128)]
		IMsoBorder Border { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000CA5 RID: 3237
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06000CA6 RID: 3238
		[DispId(129)]
		IMsoInterior Interior { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06000CA7 RID: 3239
		[DispId(1663)]
		ChartFillFormat Fill { [DispId(1663)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06000CA8 RID: 3240
		// (set) Token: 0x06000CA9 RID: 3241
		[DispId(161)]
		object PictureType { [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000CAA RID: 3242
		[DispId(211)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Paste();

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06000CAB RID: 3243
		// (set) Token: 0x06000CAC RID: 3244
		[DispId(2419)]
		int Thickness { [DispId(2419)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2419)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06000CAD RID: 3245
		[DispId(1610743820)]
		IMsoChartFormat Format { [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x06000CAE RID: 3246
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x06000CAF RID: 3247
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
