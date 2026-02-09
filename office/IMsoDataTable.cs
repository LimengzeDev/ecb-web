using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001B9 RID: 441
	[Guid("000C1711-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface IMsoDataTable
	{
		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06000F5E RID: 3934
		// (set) Token: 0x06000F5D RID: 3933
		[DispId(1610743808)]
		bool ShowLegendKey { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06000F60 RID: 3936
		// (set) Token: 0x06000F5F RID: 3935
		[DispId(1610743810)]
		bool HasBorderHorizontal { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x06000F62 RID: 3938
		// (set) Token: 0x06000F61 RID: 3937
		[DispId(1610743812)]
		bool HasBorderVertical { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x06000F64 RID: 3940
		// (set) Token: 0x06000F63 RID: 3939
		[DispId(1610743814)]
		bool HasBorderOutline { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06000F65 RID: 3941
		[DispId(1610743816)]
		IMsoBorder Border { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06000F66 RID: 3942
		[DispId(1610743817)]
		ChartFont Font { [DispId(1610743817)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000F67 RID: 3943
		[DispId(1610743818)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06000F68 RID: 3944
		[DispId(1610743819)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06000F69 RID: 3945
		[DispId(1610743820)]
		object Parent { [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06000F6A RID: 3946
		// (set) Token: 0x06000F6B RID: 3947
		[DispId(1610743821)]
		object AutoScaleFont { [DispId(1610743821)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743821)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06000F6C RID: 3948
		[DispId(1610743823)]
		IMsoChartFormat Format { [DispId(1610743823)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06000F6D RID: 3949
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06000F6E RID: 3950
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
