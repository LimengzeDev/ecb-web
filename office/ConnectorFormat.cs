using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000059 RID: 89
	[TypeLibType(4304)]
	[Guid("000C0313-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ConnectorFormat : _IMsoDispObj
	{
		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000274 RID: 628
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000275 RID: 629
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000276 RID: 630
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000277 RID: 631
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginConnect([MarshalAs(UnmanagedType.Interface)] [In] Shape ConnectedShape, [In] int ConnectionSite);

		// Token: 0x06000278 RID: 632
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginDisconnect();

		// Token: 0x06000279 RID: 633
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EndConnect([MarshalAs(UnmanagedType.Interface)] [In] Shape ConnectedShape, [In] int ConnectionSite);

		// Token: 0x0600027A RID: 634
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EndDisconnect();

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x0600027B RID: 635
		[DispId(100)]
		MsoTriState BeginConnected { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x0600027C RID: 636
		[DispId(101)]
		Shape BeginConnectedShape { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x0600027D RID: 637
		[DispId(102)]
		int BeginConnectionSite { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x0600027E RID: 638
		[DispId(103)]
		MsoTriState EndConnected { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x0600027F RID: 639
		[DispId(104)]
		Shape EndConnectedShape { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000280 RID: 640
		[DispId(105)]
		int EndConnectionSite { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000281 RID: 641
		// (set) Token: 0x06000282 RID: 642
		[DispId(106)]
		MsoConnectorType Type { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
