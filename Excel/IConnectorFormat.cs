using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x02000185 RID: 389
	[TypeLibType(4112)]
	[Guid("0002443E-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IConnectorFormat
	{
		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x06001BBB RID: 7099
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x06001BBC RID: 7100
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D81 RID: 3457
		// (get) Token: 0x06001BBD RID: 7101
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001BBE RID: 7102
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginConnect([MarshalAs(UnmanagedType.Interface)] [In] Shape ConnectedShape, [In] int ConnectionSite);

		// Token: 0x06001BBF RID: 7103
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginDisconnect();

		// Token: 0x06001BC0 RID: 7104
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EndConnect([MarshalAs(UnmanagedType.Interface)] [In] Shape ConnectedShape, [In] int ConnectionSite);

		// Token: 0x06001BC1 RID: 7105
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EndDisconnect();

		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x06001BC2 RID: 7106
		[DispId(1756)]
		MsoTriState BeginConnected { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x06001BC3 RID: 7107
		[DispId(1757)]
		Shape BeginConnectedShape { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x06001BC4 RID: 7108
		[DispId(1758)]
		int BeginConnectionSite { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x06001BC5 RID: 7109
		[DispId(1759)]
		MsoTriState EndConnected { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x06001BC6 RID: 7110
		[DispId(1760)]
		Shape EndConnectedShape { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x06001BC7 RID: 7111
		[DispId(1761)]
		int EndConnectionSite { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x06001BC8 RID: 7112
		// (set) Token: 0x06001BC9 RID: 7113
		[DispId(108)]
		MsoConnectorType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
