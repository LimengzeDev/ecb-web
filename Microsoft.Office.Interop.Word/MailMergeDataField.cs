using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200011C RID: 284
	[Guid("00020919-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Value")]
	[ComImport]
	public interface MailMergeDataField
	{
		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06000AAC RID: 2732
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06000AAD RID: 2733
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06000AAE RID: 2734
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06000AAF RID: 2735
		[DispId(0)]
		[IndexerName("Value")]
		string Value { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06000AB0 RID: 2736
		[DispId(1)]
		string Name { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06000AB1 RID: 2737
		[DispId(2)]
		int Index { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
