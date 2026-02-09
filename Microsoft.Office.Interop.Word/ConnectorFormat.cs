using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000172 RID: 370
	[Guid("000209C7-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface ConnectorFormat
	{
		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x060012A4 RID: 4772
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x060012A5 RID: 4773
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x060012A6 RID: 4774
		[DispId(100)]
		MsoTriState BeginConnected { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x060012A7 RID: 4775
		[DispId(101)]
		Shape BeginConnectedShape { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x060012A8 RID: 4776
		[DispId(102)]
		int BeginConnectionSite { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x060012A9 RID: 4777
		[DispId(103)]
		MsoTriState EndConnected { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x060012AA RID: 4778
		[DispId(104)]
		Shape EndConnectedShape { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x060012AB RID: 4779
		[DispId(105)]
		int EndConnectionSite { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x060012AC RID: 4780
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x060012AD RID: 4781
		// (set) Token: 0x060012AE RID: 4782
		[DispId(106)]
		MsoConnectorType Type { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060012AF RID: 4783
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginConnect([MarshalAs(UnmanagedType.Interface)] out Shape ConnectedShape, [In] int ConnectionSite);

		// Token: 0x060012B0 RID: 4784
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginDisconnect();

		// Token: 0x060012B1 RID: 4785
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EndConnect([MarshalAs(UnmanagedType.Interface)] out Shape ConnectedShape, [In] int ConnectionSite);

		// Token: 0x060012B2 RID: 4786
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EndDisconnect();
	}
}
