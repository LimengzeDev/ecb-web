using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001F8 RID: 504
	[DefaultMember("PictureOffsetX")]
	[Guid("000C03D3-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Crop : _IMsoDispObj
	{
		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x0600117D RID: 4477
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x0600117E RID: 4478
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x0600117F RID: 4479
		// (set) Token: 0x06001180 RID: 4480
		[DispId(0)]
		[IndexerName("PictureOffsetX")]
		float PictureOffsetX { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x06001181 RID: 4481
		// (set) Token: 0x06001182 RID: 4482
		[DispId(1)]
		float PictureOffsetY { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x06001183 RID: 4483
		// (set) Token: 0x06001184 RID: 4484
		[DispId(2)]
		float PictureWidth { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x06001185 RID: 4485
		// (set) Token: 0x06001186 RID: 4486
		[DispId(3)]
		float PictureHeight { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x06001187 RID: 4487
		// (set) Token: 0x06001188 RID: 4488
		[DispId(5)]
		float ShapeLeft { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x06001189 RID: 4489
		// (set) Token: 0x0600118A RID: 4490
		[DispId(6)]
		float ShapeTop { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x0600118B RID: 4491
		// (set) Token: 0x0600118C RID: 4492
		[DispId(7)]
		float ShapeWidth { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x0600118D RID: 4493
		// (set) Token: 0x0600118E RID: 4494
		[DispId(8)]
		float ShapeHeight { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
