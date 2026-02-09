using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200016F RID: 367
	[Guid("000209C4-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Adjustments
	{
		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x0600126E RID: 4718
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x0600126F RID: 4719
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x06001270 RID: 4720
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x06001271 RID: 4721
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A17 RID: 2583
		[DispId(0)]
		float this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[param: In]
			set;
		}
	}
}
