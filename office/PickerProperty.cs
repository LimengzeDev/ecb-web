using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001EB RID: 491
	[TypeLibType(4288)]
	[Guid("000C03E2-0000-0000-C000-000000000046")]
	[ComImport]
	public interface PickerProperty : _IMsoDispObj
	{
		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x06001131 RID: 4401
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x06001132 RID: 4402
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x06001133 RID: 4403
		[DispId(1)]
		string Id { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x06001134 RID: 4404
		[DispId(2)]
		object Value { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x06001135 RID: 4405
		[DispId(3)]
		MsoPickerField Type { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
