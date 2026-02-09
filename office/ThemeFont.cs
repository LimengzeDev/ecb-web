using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200015B RID: 347
	[TypeLibType(4160)]
	[DefaultMember("Name")]
	[Guid("000C03A3-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ThemeFont : _IMsoDispObj
	{
		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06000B7B RID: 2939
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06000B7C RID: 2940
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06000B7D RID: 2941
		// (set) Token: 0x06000B7E RID: 2942
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06000B7F RID: 2943
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
