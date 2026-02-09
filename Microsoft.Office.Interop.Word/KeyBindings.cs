using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200014C RID: 332
	[TypeLibType(4288)]
	[Guid("00020996-0000-0000-C000-000000000046")]
	[ComImport]
	public interface KeyBindings : IEnumerable
	{
		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06000E08 RID: 3592
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06000E09 RID: 3593
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06000E0A RID: 3594
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000E0B RID: 3595
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06000E0C RID: 3596
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06000E0D RID: 3597
		[DispId(10)]
		object Context { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700079F RID: 1951
		[DispId(0)]
		KeyBinding this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000E0F RID: 3599
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		KeyBinding Add([In] WdKeyCategory KeyCategory, [MarshalAs(UnmanagedType.BStr)] [In] string Command, [In] int KeyCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object KeyCode2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CommandParameter);

		// Token: 0x06000E10 RID: 3600
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearAll();

		// Token: 0x06000E11 RID: 3601
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		KeyBinding Key([In] int KeyCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object KeyCode2);
	}
}
