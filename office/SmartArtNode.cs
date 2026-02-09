using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001E1 RID: 481
	[Guid("000C03C8-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SmartArtNode : _IMsoDispObj
	{
		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x060010EC RID: 4332
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x060010ED RID: 4333
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x060010EE RID: 4334
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060010EF RID: 4335
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SmartArtNode AddNode([In] MsoSmartArtNodePosition Position = MsoSmartArtNodePosition.msoSmartArtNodeDefault, [In] MsoSmartArtNodeType Type = MsoSmartArtNodeType.msoSmartArtNodeTypeDefault);

		// Token: 0x060010F0 RID: 4336
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060010F1 RID: 4337
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Promote();

		// Token: 0x060010F2 RID: 4338
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Demote();

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x060010F3 RID: 4339
		// (set) Token: 0x060010F4 RID: 4340
		[DispId(6)]
		MsoOrgChartLayoutType OrgChartLayout { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x060010F5 RID: 4341
		[DispId(7)]
		ShapeRange Shapes { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x060010F6 RID: 4342
		[DispId(8)]
		TextFrame2 TextFrame2 { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060010F7 RID: 4343
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Larger();

		// Token: 0x060010F8 RID: 4344
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Smaller();

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x060010F9 RID: 4345
		[DispId(11)]
		int Level { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x060010FA RID: 4346
		[DispId(12)]
		MsoTriState Hidden { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x060010FB RID: 4347
		[DispId(13)]
		SmartArtNodes Nodes { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x060010FC RID: 4348
		[DispId(14)]
		SmartArtNode ParentNode { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x060010FD RID: 4349
		[DispId(15)]
		MsoSmartArtNodeType Type { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060010FE RID: 4350
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReorderUp();

		// Token: 0x060010FF RID: 4351
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReorderDown();
	}
}
