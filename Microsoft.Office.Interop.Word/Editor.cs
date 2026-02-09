using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000267 RID: 615
	[TypeLibType(4288)]
	[Guid("DD947D72-F33C-4198-9BDF-F86181D05E41")]
	[ComImport]
	public interface Editor
	{
		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x06001BC8 RID: 7112
		[DispId(100)]
		string ID { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x06001BC9 RID: 7113
		[DispId(101)]
		string Name { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x06001BCA RID: 7114
		[DispId(102)]
		Range Range { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x06001BCB RID: 7115
		[DispId(103)]
		Range NextRange { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x06001BCC RID: 7116
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x06001BCD RID: 7117
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E46 RID: 3654
		// (get) Token: 0x06001BCE RID: 7118
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001BCF RID: 7119
		[DispId(500)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001BD0 RID: 7120
		[DispId(501)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DeleteAll();

		// Token: 0x06001BD1 RID: 7121
		[DispId(502)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectAll();
	}
}
