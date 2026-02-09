using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001F2 RID: 498
	[Guid("000C03F0-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface IMsoContactCard : _IMsoDispObj
	{
		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x0600115D RID: 4445
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x0600115E RID: 4446
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x0600115F RID: 4447
		[DispId(1)]
		string Address { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x06001160 RID: 4448
		[DispId(2)]
		MsoContactCardAddressType AddressType { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x06001161 RID: 4449
		[DispId(3)]
		MsoContactCardType CardType { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x06001162 RID: 4450
		[DispId(4)]
		object Parent { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
