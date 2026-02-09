using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200011A RID: 282
	[TypeLibType(4288)]
	[Guid("0002091B-0000-0000-C000-000000000046")]
	[DefaultMember("Name")]
	[ComImport]
	public interface MailMergeFieldName
	{
		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06000AA1 RID: 2721
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06000AA2 RID: 2722
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06000AA3 RID: 2723
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06000AA4 RID: 2724
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06000AA5 RID: 2725
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
