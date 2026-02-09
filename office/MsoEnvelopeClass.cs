using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000B4 RID: 180
	[ClassInterface(0)]
	[Guid("0006F01A-0000-0000-C000-000000000046")]
	[ComSourceInterfaces("Microsoft.Office.Core.IMsoEnvelopeVBEvents\0\0")]
	[ComImport]
	public class MsoEnvelopeClass : IMsoEnvelopeVB, MsoEnvelope, IMsoEnvelopeVBEvents_Event
	{
		// Token: 0x06000709 RID: 1801
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern MsoEnvelopeClass();

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x0600070A RID: 1802
		// (set) Token: 0x0600070B RID: 1803
		[DispId(1)]
		public virtual extern string Introduction { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x0600070C RID: 1804
		[DispId(2)]
		public virtual extern object Item { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x0600070D RID: 1805
		[DispId(3)]
		public virtual extern object Parent { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x0600070E RID: 1806
		[DispId(4)]
		public virtual extern object CommandBars { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x0600070F RID: 1807
		// (remove) Token: 0x06000710 RID: 1808
		public virtual extern event IMsoEnvelopeVBEvents_EnvelopeShowEventHandler EnvelopeShow;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000711 RID: 1809
		// (remove) Token: 0x06000712 RID: 1810
		public virtual extern event IMsoEnvelopeVBEvents_EnvelopeHideEventHandler EnvelopeHide;
	}
}
