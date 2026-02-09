using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001A8 RID: 424
	[DefaultMember("_Default")]
	[Guid("00024462-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ISmartTagRecognizer
	{
		// Token: 0x17000ED3 RID: 3795
		// (get) Token: 0x06001DBD RID: 7613
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ED4 RID: 3796
		// (get) Token: 0x06001DBE RID: 7614
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000ED5 RID: 3797
		// (get) Token: 0x06001DBF RID: 7615
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000ED6 RID: 3798
		// (get) Token: 0x06001DC0 RID: 7616
		// (set) Token: 0x06001DC1 RID: 7617
		[DispId(600)]
		bool Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ED7 RID: 3799
		// (get) Token: 0x06001DC2 RID: 7618
		[DispId(2216)]
		string progID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000ED8 RID: 3800
		// (get) Token: 0x06001DC3 RID: 7619
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000ED9 RID: 3801
		// (get) Token: 0x06001DC4 RID: 7620
		[DispId(289)]
		string FullName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
