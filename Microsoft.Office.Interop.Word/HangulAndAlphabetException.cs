using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200016E RID: 366
	[TypeLibType(4288)]
	[Guid("000209D2-0000-0000-C000-000000000046")]
	[ComImport]
	public interface HangulAndAlphabetException
	{
		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x06001268 RID: 4712
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x06001269 RID: 4713
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x0600126A RID: 4714
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x0600126B RID: 4715
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x0600126C RID: 4716
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600126D RID: 4717
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
