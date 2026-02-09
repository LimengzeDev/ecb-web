using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000011 RID: 17
	[Guid("EC0E6191-DB51-11D3-8F3E-00C04F3651B8")]
	[TypeLibType(4160)]
	[ComImport]
	public interface IRtdServer
	{
		// Token: 0x06000101 RID: 257
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int ServerStart([MarshalAs(UnmanagedType.Interface)] [In] IRTDUpdateEvent CallbackObject);

		// Token: 0x06000102 RID: 258
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ConnectData([In] int TopicID, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_VARIANT)] [In] ref object[] Strings, [In] [Out] ref bool GetNewValues);

		// Token: 0x06000103 RID: 259
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_VARIANT)]
		object[] RefreshData([In] [Out] ref int TopicCount);

		// Token: 0x06000104 RID: 260
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DisconnectData([In] int TopicID);

		// Token: 0x06000105 RID: 261
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Heartbeat();

		// Token: 0x06000106 RID: 262
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ServerTerminate();
	}
}
