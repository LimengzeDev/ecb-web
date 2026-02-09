using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001FD RID: 509
	[Guid("000C03F1-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ContactCard : _IMsoDispObj
	{
		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x0600118F RID: 4495
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x06001190 RID: 4496
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001191 RID: 4497
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close();

		// Token: 0x06001192 RID: 4498
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Show([In] MsoContactCardStyle CardStyle, [In] int RectangleLeft, [In] int RectangleRight, [In] int RectangleTop, [In] int RectangleBottom, [In] int HorizontalPosition, [In] bool ShowWithDelay = false);
	}
}
