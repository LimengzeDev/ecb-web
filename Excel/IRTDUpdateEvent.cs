using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000010 RID: 16
	[TypeLibType(4160)]
	[Guid("A43788C1-D91B-11D3-8F39-00C04F3651B8")]
	[ComImport]
	public interface IRTDUpdateEvent
	{
		// Token: 0x060000FD RID: 253
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateNotify();

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060000FE RID: 254
		// (set) Token: 0x060000FF RID: 255
		[DispId(11)]
		int HeartbeatInterval { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000100 RID: 256
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Disconnect();
	}
}
