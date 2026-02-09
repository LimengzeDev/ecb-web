using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200014E RID: 334
	[Guid("00020998-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface KeyBinding
	{
		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06000E1D RID: 3613
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06000E1E RID: 3614
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06000E1F RID: 3615
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06000E20 RID: 3616
		[DispId(1)]
		string Command { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06000E21 RID: 3617
		[DispId(2)]
		string KeyString { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06000E22 RID: 3618
		[DispId(3)]
		bool Protected { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06000E23 RID: 3619
		[DispId(4)]
		WdKeyCategory KeyCategory { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06000E24 RID: 3620
		[DispId(6)]
		int KeyCode { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06000E25 RID: 3621
		[DispId(7)]
		int KeyCode2 { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06000E26 RID: 3622
		[DispId(8)]
		string CommandParameter { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06000E27 RID: 3623
		[DispId(10)]
		object Context { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000E28 RID: 3624
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Clear();

		// Token: 0x06000E29 RID: 3625
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Disable();

		// Token: 0x06000E2A RID: 3626
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Execute();

		// Token: 0x06000E2B RID: 3627
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Rebind([In] WdKeyCategory KeyCategory, [MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CommandParameter);
	}
}
