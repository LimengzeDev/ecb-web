using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200011C RID: 284
	[Guid("000CDB10-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface CustomXMLPrefixMapping : _IMsoDispObj
	{
		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x060009C4 RID: 2500
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x060009C5 RID: 2501
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x060009C6 RID: 2502
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x060009C7 RID: 2503
		[DispId(1610809345)]
		string Prefix { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x060009C8 RID: 2504
		[DispId(1610809346)]
		string NamespaceURI { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
