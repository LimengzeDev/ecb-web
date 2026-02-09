using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000057 RID: 87
	[TypeLibType(4304)]
	[Guid("000C0311-0000-0000-C000-000000000046")]
	[ComImport]
	public interface CalloutFormat : _IMsoDispObj
	{
		// Token: 0x17000148 RID: 328
		// (get) Token: 0x0600024F RID: 591
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000250 RID: 592
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000251 RID: 593
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000252 RID: 594
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutomaticLength();

		// Token: 0x06000253 RID: 595
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CustomDrop([In] float Drop);

		// Token: 0x06000254 RID: 596
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CustomLength([In] float Length);

		// Token: 0x06000255 RID: 597
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresetDrop([In] MsoCalloutDropType DropType);

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000256 RID: 598
		// (set) Token: 0x06000257 RID: 599
		[DispId(100)]
		MsoTriState Accent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000258 RID: 600
		// (set) Token: 0x06000259 RID: 601
		[DispId(101)]
		MsoCalloutAngleType Angle { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x0600025A RID: 602
		// (set) Token: 0x0600025B RID: 603
		[DispId(102)]
		MsoTriState AutoAttach { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x0600025C RID: 604
		[DispId(103)]
		MsoTriState AutoLength { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x0600025D RID: 605
		// (set) Token: 0x0600025E RID: 606
		[DispId(104)]
		MsoTriState Border { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x0600025F RID: 607
		[DispId(105)]
		float Drop { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000260 RID: 608
		[DispId(106)]
		MsoCalloutDropType DropType { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000261 RID: 609
		// (set) Token: 0x06000262 RID: 610
		[DispId(107)]
		float Gap { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000263 RID: 611
		[DispId(108)]
		float Length { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000264 RID: 612
		// (set) Token: 0x06000265 RID: 613
		[DispId(109)]
		MsoCalloutType Type { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
