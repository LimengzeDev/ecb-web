using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001BF RID: 447
	[Guid("00024479-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IXmlSchema
	{
		// Token: 0x17000F67 RID: 3943
		// (get) Token: 0x06001E96 RID: 7830
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F68 RID: 3944
		// (get) Token: 0x06001E97 RID: 7831
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F69 RID: 3945
		// (get) Token: 0x06001E98 RID: 7832
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F6A RID: 3946
		// (get) Token: 0x06001E99 RID: 7833
		[DispId(2332)]
		XmlNamespace Namespace { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F6B RID: 3947
		// (get) Token: 0x06001E9A RID: 7834
		[DispId(2333)]
		string XML { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F6C RID: 3948
		// (get) Token: 0x06001E9B RID: 7835
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
