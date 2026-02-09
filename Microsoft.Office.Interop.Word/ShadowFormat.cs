using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000177 RID: 375
	[TypeLibType(4288)]
	[Guid("000209CC-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ShadowFormat
	{
		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x0600130A RID: 4874
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x0600130B RID: 4875
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x0600130C RID: 4876
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x0600130D RID: 4877
		[DispId(100)]
		ColorFormat ForeColor { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x0600130E RID: 4878
		// (set) Token: 0x0600130F RID: 4879
		[DispId(101)]
		MsoTriState Obscured { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x06001310 RID: 4880
		// (set) Token: 0x06001311 RID: 4881
		[DispId(102)]
		float OffsetX { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x06001312 RID: 4882
		// (set) Token: 0x06001313 RID: 4883
		[DispId(103)]
		float OffsetY { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x06001314 RID: 4884
		// (set) Token: 0x06001315 RID: 4885
		[DispId(104)]
		float Transparency { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x06001316 RID: 4886
		// (set) Token: 0x06001317 RID: 4887
		[DispId(105)]
		MsoShadowType Type { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x06001318 RID: 4888
		// (set) Token: 0x06001319 RID: 4889
		[DispId(106)]
		MsoTriState Visible { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600131A RID: 4890
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementOffsetX([In] float Increment);

		// Token: 0x0600131B RID: 4891
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementOffsetY([In] float Increment);
	}
}
