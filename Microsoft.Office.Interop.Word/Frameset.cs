using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000217 RID: 535
	[Guid("000209E2-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Type")]
	[ComImport]
	public interface Frameset : IEnumerable
	{
		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x06001930 RID: 6448
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x06001931 RID: 6449
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x06001932 RID: 6450
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001933 RID: 6451
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x06001934 RID: 6452
		[DispId(1003)]
		Frameset ParentFrameset { [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x06001935 RID: 6453
		[DispId(0)]
		[IndexerName("Type")]
		WdFramesetType Type { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x06001936 RID: 6454
		// (set) Token: 0x06001937 RID: 6455
		[DispId(1)]
		WdFramesetSizeType WidthType { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CA6 RID: 3238
		// (get) Token: 0x06001938 RID: 6456
		// (set) Token: 0x06001939 RID: 6457
		[DispId(2)]
		WdFramesetSizeType HeightType { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CA7 RID: 3239
		// (get) Token: 0x0600193A RID: 6458
		// (set) Token: 0x0600193B RID: 6459
		[DispId(3)]
		int Width { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CA8 RID: 3240
		// (get) Token: 0x0600193C RID: 6460
		// (set) Token: 0x0600193D RID: 6461
		[DispId(4)]
		int Height { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CA9 RID: 3241
		// (get) Token: 0x0600193E RID: 6462
		[DispId(5)]
		int ChildFramesetCount { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x0600193F RID: 6463
		[DispId(6)]
		Frameset ChildFramesetItem { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x06001940 RID: 6464
		// (set) Token: 0x06001941 RID: 6465
		[DispId(20)]
		float FramesetBorderWidth { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x06001942 RID: 6466
		// (set) Token: 0x06001943 RID: 6467
		[DispId(21)]
		WdColor FramesetBorderColor { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x06001944 RID: 6468
		// (set) Token: 0x06001945 RID: 6469
		[DispId(30)]
		WdScrollbarType FrameScrollbarType { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x06001946 RID: 6470
		// (set) Token: 0x06001947 RID: 6471
		[DispId(31)]
		bool FrameResizable { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x06001948 RID: 6472
		// (set) Token: 0x06001949 RID: 6473
		[DispId(34)]
		string FrameName { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x0600194A RID: 6474
		// (set) Token: 0x0600194B RID: 6475
		[DispId(35)]
		bool FrameDisplayBorders { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x0600194C RID: 6476
		// (set) Token: 0x0600194D RID: 6477
		[DispId(36)]
		string FrameDefaultURL { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CB2 RID: 3250
		// (get) Token: 0x0600194E RID: 6478
		// (set) Token: 0x0600194F RID: 6479
		[DispId(37)]
		bool FrameLinkToFile { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001950 RID: 6480
		[DispId(50)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Frameset AddNewFrame([In] WdFramesetNewFrameLocation Where);

		// Token: 0x06001951 RID: 6481
		[DispId(51)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
