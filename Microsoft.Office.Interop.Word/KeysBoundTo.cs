using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200014D RID: 333
	[Guid("00020997-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface KeysBoundTo : IEnumerable
	{
		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06000E12 RID: 3602
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06000E13 RID: 3603
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06000E14 RID: 3604
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000E15 RID: 3605
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06000E16 RID: 3606
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06000E17 RID: 3607
		[DispId(3)]
		WdKeyCategory KeyCategory { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06000E18 RID: 3608
		[DispId(4)]
		string Command { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06000E19 RID: 3609
		[DispId(5)]
		string CommandParameter { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06000E1A RID: 3610
		[DispId(10)]
		object Context { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007A8 RID: 1960
		[DispId(0)]
		KeyBinding this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000E1C RID: 3612
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		KeyBinding Key([In] int KeyCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object KeyCode2);
	}
}
