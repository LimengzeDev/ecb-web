using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x0200026E RID: 622
	[InterfaceType(2)]
	[Guid("0002443E-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface ConnectorFormat
	{
		// Token: 0x17001AB5 RID: 6837
		// (get) Token: 0x060035CE RID: 13774
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001AB6 RID: 6838
		// (get) Token: 0x060035CF RID: 13775
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001AB7 RID: 6839
		// (get) Token: 0x060035D0 RID: 13776
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060035D1 RID: 13777
		[DispId(1750)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void BeginConnect([MarshalAs(UnmanagedType.Interface)] [In] Shape ConnectedShape, [In] int ConnectionSite);

		// Token: 0x060035D2 RID: 13778
		[DispId(1753)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void BeginDisconnect();

		// Token: 0x060035D3 RID: 13779
		[DispId(1754)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void EndConnect([MarshalAs(UnmanagedType.Interface)] [In] Shape ConnectedShape, [In] int ConnectionSite);

		// Token: 0x060035D4 RID: 13780
		[DispId(1755)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void EndDisconnect();

		// Token: 0x17001AB8 RID: 6840
		// (get) Token: 0x060035D5 RID: 13781
		[DispId(1756)]
		MsoTriState BeginConnected { [DispId(1756)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001AB9 RID: 6841
		// (get) Token: 0x060035D6 RID: 13782
		[DispId(1757)]
		Shape BeginConnectedShape { [DispId(1757)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001ABA RID: 6842
		// (get) Token: 0x060035D7 RID: 13783
		[DispId(1758)]
		int BeginConnectionSite { [DispId(1758)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001ABB RID: 6843
		// (get) Token: 0x060035D8 RID: 13784
		[DispId(1759)]
		MsoTriState EndConnected { [DispId(1759)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001ABC RID: 6844
		// (get) Token: 0x060035D9 RID: 13785
		[DispId(1760)]
		Shape EndConnectedShape { [DispId(1760)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001ABD RID: 6845
		// (get) Token: 0x060035DA RID: 13786
		[DispId(1761)]
		int EndConnectionSite { [DispId(1761)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001ABE RID: 6846
		// (get) Token: 0x060035DB RID: 13787
		// (set) Token: 0x060035DC RID: 13788
		[DispId(108)]
		MsoConnectorType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
