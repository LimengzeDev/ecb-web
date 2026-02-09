using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001AC RID: 428
	[Guid("00024466-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ISpeech
	{
		// Token: 0x06001DED RID: 7661
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Speak([MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpeakAsync, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpeakXML, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Purge);

		// Token: 0x17000EF2 RID: 3826
		// (get) Token: 0x06001DEE RID: 7662
		// (set) Token: 0x06001DEF RID: 7663
		[DispId(168)]
		XlSpeakDirection Direction { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EF3 RID: 3827
		// (get) Token: 0x06001DF0 RID: 7664
		// (set) Token: 0x06001DF1 RID: 7665
		[DispId(2235)]
		bool SpeakCellOnEnter { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
