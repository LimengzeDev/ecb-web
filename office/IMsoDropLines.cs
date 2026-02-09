using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001BF RID: 447
	[TypeLibType(4304)]
	[Guid("000C172C-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IMsoDropLines
	{
		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06001014 RID: 4116
		[DispId(1610743808)]
		string Name { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001015 RID: 4117
		[DispId(1610743809)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x06001016 RID: 4118
		[DispId(1610743810)]
		object Parent { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x06001017 RID: 4119
		[DispId(1610743811)]
		IMsoBorder Border { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001018 RID: 4120
		[DispId(1610743812)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06001019 RID: 4121
		[DispId(1610743813)]
		IMsoChartFormat Format { [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x0600101A RID: 4122
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x0600101B RID: 4123
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
