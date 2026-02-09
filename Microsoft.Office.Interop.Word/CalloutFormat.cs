using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000170 RID: 368
	[Guid("000209C5-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface CalloutFormat
	{
		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x06001274 RID: 4724
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x06001275 RID: 4725
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x06001276 RID: 4726
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x06001277 RID: 4727
		// (set) Token: 0x06001278 RID: 4728
		[DispId(100)]
		MsoTriState Accent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x06001279 RID: 4729
		// (set) Token: 0x0600127A RID: 4730
		[DispId(101)]
		MsoCalloutAngleType Angle { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x0600127B RID: 4731
		// (set) Token: 0x0600127C RID: 4732
		[DispId(102)]
		MsoTriState AutoAttach { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x0600127D RID: 4733
		[DispId(103)]
		MsoTriState AutoLength { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x0600127E RID: 4734
		// (set) Token: 0x0600127F RID: 4735
		[DispId(104)]
		MsoTriState Border { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x06001280 RID: 4736
		[DispId(105)]
		float Drop { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x06001281 RID: 4737
		[DispId(106)]
		MsoCalloutDropType DropType { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x06001282 RID: 4738
		// (set) Token: 0x06001283 RID: 4739
		[DispId(107)]
		float Gap { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x06001284 RID: 4740
		[DispId(108)]
		float Length { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x06001285 RID: 4741
		// (set) Token: 0x06001286 RID: 4742
		[DispId(109)]
		MsoCalloutType Type { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001287 RID: 4743
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutomaticLength();

		// Token: 0x06001288 RID: 4744
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CustomDrop([In] float Drop);

		// Token: 0x06001289 RID: 4745
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CustomLength([In] float Length);

		// Token: 0x0600128A RID: 4746
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresetDrop([In] MsoCalloutDropType DropType);
	}
}
