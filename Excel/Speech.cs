using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200028F RID: 655
	[InterfaceType(2)]
	[Guid("00024466-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface Speech
	{
		// Token: 0x0600377A RID: 14202
		[DispId(2017)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Speak([MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpeakAsync, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpeakXML, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Purge);

		// Token: 0x17001BD7 RID: 7127
		// (get) Token: 0x0600377B RID: 14203
		// (set) Token: 0x0600377C RID: 14204
		[DispId(168)]
		XlSpeakDirection Direction { [DispId(168)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(168)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BD8 RID: 7128
		// (get) Token: 0x0600377D RID: 14205
		// (set) Token: 0x0600377E RID: 14206
		[DispId(2235)]
		bool SpeakCellOnEnter { [DispId(2235)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2235)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
