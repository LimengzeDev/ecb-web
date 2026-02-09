using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200017B RID: 379
	[Guid("000209D0-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ThreeDFormat
	{
		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x06001349 RID: 4937
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x0600134A RID: 4938
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x0600134B RID: 4939
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x0600134C RID: 4940
		// (set) Token: 0x0600134D RID: 4941
		[DispId(100)]
		float Depth { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x0600134E RID: 4942
		[DispId(101)]
		ColorFormat ExtrusionColor { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x0600134F RID: 4943
		// (set) Token: 0x06001350 RID: 4944
		[DispId(102)]
		MsoExtrusionColorType ExtrusionColorType { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06001351 RID: 4945
		// (set) Token: 0x06001352 RID: 4946
		[DispId(103)]
		MsoTriState Perspective { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x06001353 RID: 4947
		[DispId(104)]
		MsoPresetExtrusionDirection PresetExtrusionDirection { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x06001354 RID: 4948
		// (set) Token: 0x06001355 RID: 4949
		[DispId(105)]
		MsoPresetLightingDirection PresetLightingDirection { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x06001356 RID: 4950
		// (set) Token: 0x06001357 RID: 4951
		[DispId(106)]
		MsoPresetLightingSoftness PresetLightingSoftness { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x06001358 RID: 4952
		// (set) Token: 0x06001359 RID: 4953
		[DispId(107)]
		MsoPresetMaterial PresetMaterial { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x0600135A RID: 4954
		[DispId(108)]
		MsoPresetThreeDFormat PresetThreeDFormat { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x0600135B RID: 4955
		// (set) Token: 0x0600135C RID: 4956
		[DispId(109)]
		float RotationX { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x0600135D RID: 4957
		// (set) Token: 0x0600135E RID: 4958
		[DispId(110)]
		float RotationY { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x0600135F RID: 4959
		// (set) Token: 0x06001360 RID: 4960
		[DispId(111)]
		MsoTriState Visible { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001361 RID: 4961
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotationX([In] float Increment);

		// Token: 0x06001362 RID: 4962
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotationY([In] float Increment);

		// Token: 0x06001363 RID: 4963
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetRotation();

		// Token: 0x06001364 RID: 4964
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetExtrusionDirection([In] MsoPresetExtrusionDirection PresetExtrusionDirection);

		// Token: 0x06001365 RID: 4965
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetThreeDFormat([In] MsoPresetThreeDFormat PresetThreeDFormat);
	}
}
