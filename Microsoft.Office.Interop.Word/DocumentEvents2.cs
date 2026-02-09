using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200026A RID: 618
	[TypeLibType(4112)]
	[InterfaceType(2)]
	[Guid("00020A02-0000-0000-C000-000000000046")]
	[ComImport]
	public interface DocumentEvents2
	{
		// Token: 0x06001C0A RID: 7178
		[DispId(4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void New();

		// Token: 0x06001C0B RID: 7179
		[DispId(5)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Open();

		// Token: 0x06001C0C RID: 7180
		[DispId(6)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Close();

		// Token: 0x06001C0D RID: 7181
		[DispId(7)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Sync(MsoSyncEventType SyncEventType);

		// Token: 0x06001C0E RID: 7182
		[DispId(8)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void XMLAfterInsert([MarshalAs(UnmanagedType.Interface)] [In] XMLNode NewXMLNode, [In] bool InUndoRedo);

		// Token: 0x06001C0F RID: 7183
		[DispId(9)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void XMLBeforeDelete([MarshalAs(UnmanagedType.Interface)] [In] Range DeletedRange, [MarshalAs(UnmanagedType.Interface)] [In] XMLNode OldXMLNode, [In] bool InUndoRedo);
	}
}
