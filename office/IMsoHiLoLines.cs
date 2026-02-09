using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001C0 RID: 448
	[TypeLibType(4304)]
	[Guid("000C172E-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IMsoHiLoLines
	{
		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x0600101C RID: 4124
		[DispId(1610743808)]
		object Parent { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x0600101D RID: 4125
		[DispId(1610743809)]
		string Name { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600101E RID: 4126
		[DispId(1610743810)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x0600101F RID: 4127
		[DispId(1610743811)]
		IMsoBorder Border { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001020 RID: 4128
		[DispId(1610743812)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06001021 RID: 4129
		[DispId(1610743813)]
		IMsoChartFormat Format { [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06001022 RID: 4130
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06001023 RID: 4131
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
