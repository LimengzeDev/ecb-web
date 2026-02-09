using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001C4 RID: 452
	[Guid("000C1730-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface IMsoChartFormat
	{
		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x0600106C RID: 4204
		[DispId(1610743808)]
		FillFormat Fill { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x0600106D RID: 4205
		[DispId(1610743809)]
		GlowFormat Glow { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x0600106E RID: 4206
		[DispId(1610743810)]
		LineFormat Line { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x0600106F RID: 4207
		[DispId(1610743811)]
		object Parent { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x06001070 RID: 4208
		[DispId(1610743812)]
		PictureFormat PictureFormat { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x06001071 RID: 4209
		[DispId(1610743813)]
		ShadowFormat Shadow { [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x06001072 RID: 4210
		[DispId(1610743814)]
		SoftEdgeFormat SoftEdge { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x06001073 RID: 4211
		[DispId(1610743815)]
		TextFrame2 TextFrame2 { [DispId(1610743815)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x06001074 RID: 4212
		[DispId(1610743816)]
		ThreeDFormat ThreeD { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x06001075 RID: 4213
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x06001076 RID: 4214
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x06001077 RID: 4215
		[DispId(200)]
		Adjustments Adjustments { [DispId(200)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x06001078 RID: 4216
		// (set) Token: 0x06001079 RID: 4217
		[DispId(201)]
		MsoAutoShapeType AutoShapeType { [DispId(201)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(201)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
