using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001B0 RID: 432
	[TypeLibType(4112)]
	[Guid("000C1721-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IMsoErrorBars
	{
		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06000E08 RID: 3592
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06000E09 RID: 3593
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000E0A RID: 3594
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06000E0B RID: 3595
		[DispId(128)]
		IMsoBorder Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000E0C RID: 3596
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x06000E0D RID: 3597
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06000E0E RID: 3598
		// (set) Token: 0x06000E0F RID: 3599
		[DispId(1124)]
		XlEndStyleCap EndStyle { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06000E10 RID: 3600
		[DispId(1610743816)]
		IMsoChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06000E11 RID: 3601
		[DispId(148)]
		object Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06000E12 RID: 3602
		[DispId(149)]
		int Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
