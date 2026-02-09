using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200011E RID: 286
	[Guid("000CDB01-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface CustomXMLSchema : _IMsoDispObj
	{
		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x060009D2 RID: 2514
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x060009D3 RID: 2515
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x060009D4 RID: 2516
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x060009D5 RID: 2517
		[DispId(1610809345)]
		string Location { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x060009D6 RID: 2518
		[DispId(1610809346)]
		string NamespaceURI { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060009D7 RID: 2519
		[DispId(1610809347)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060009D8 RID: 2520
		[DispId(1610809348)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reload();
	}
}
