using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001BC RID: 444
	[TypeLibType(4112)]
	[DefaultMember("_Default")]
	[Guid("00024476-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IXmlNamespace
	{
		// Token: 0x17000F55 RID: 3925
		// (get) Token: 0x06001E7F RID: 7807
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F56 RID: 3926
		// (get) Token: 0x06001E80 RID: 7808
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F57 RID: 3927
		// (get) Token: 0x06001E81 RID: 7809
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F58 RID: 3928
		// (get) Token: 0x06001E82 RID: 7810
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F59 RID: 3929
		// (get) Token: 0x06001E83 RID: 7811
		[DispId(2325)]
		string Uri { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F5A RID: 3930
		// (get) Token: 0x06001E84 RID: 7812
		[DispId(2326)]
		string Prefix { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
