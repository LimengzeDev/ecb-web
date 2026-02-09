using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000D1 RID: 209
	[Guid("000C1531-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ODSOColumn : _IMsoDispObj
	{
		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x0600078F RID: 1935
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06000790 RID: 1936
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06000791 RID: 1937
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06000792 RID: 1938
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06000793 RID: 1939
		[DispId(3)]
		object Parent { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06000794 RID: 1940
		[DispId(4)]
		string Value { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
