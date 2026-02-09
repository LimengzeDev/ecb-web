using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000058 RID: 88
	[DefaultMember("RGB")]
	[Guid("000C0312-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface ColorFormat : _IMsoDispObj
	{
		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000266 RID: 614
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000267 RID: 615
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000268 RID: 616
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000269 RID: 617
		// (set) Token: 0x0600026A RID: 618
		[DispId(0)]
		[ComAliasName("Microsoft.Office.Core.MsoRGBType")]
		[IndexerName("RGB")]
		int RGB { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("Microsoft.Office.Core.MsoRGBType")] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: ComAliasName("Microsoft.Office.Core.MsoRGBType")] [param: In] set; }

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x0600026B RID: 619
		// (set) Token: 0x0600026C RID: 620
		[DispId(100)]
		int SchemeColor { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x0600026D RID: 621
		[DispId(101)]
		MsoColorType Type { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x0600026E RID: 622
		// (set) Token: 0x0600026F RID: 623
		[DispId(103)]
		float TintAndShade { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000270 RID: 624
		// (set) Token: 0x06000271 RID: 625
		[DispId(104)]
		MsoThemeColorIndex ObjectThemeColor { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000272 RID: 626
		// (set) Token: 0x06000273 RID: 627
		[DispId(105)]
		float Brightness { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
