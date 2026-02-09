using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200018E RID: 398
	[Guid("00024447-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IPhonetics : IEnumerable
	{
		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x06001C2D RID: 7213
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x06001C2E RID: 7214
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x06001C2F RID: 7215
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x06001C30 RID: 7216
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x06001C31 RID: 7217
		[DispId(608)]
		int Start { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x06001C32 RID: 7218
		[DispId(609)]
		int Length { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x06001C33 RID: 7219
		// (set) Token: 0x06001C34 RID: 7220
		[DispId(558)]
		bool Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DCE RID: 3534
		// (get) Token: 0x06001C35 RID: 7221
		// (set) Token: 0x06001C36 RID: 7222
		[DispId(1674)]
		int CharacterType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x06001C37 RID: 7223
		// (set) Token: 0x06001C38 RID: 7224
		[DispId(453)]
		int Alignment { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x06001C39 RID: 7225
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DD1 RID: 3537
		// (get) Token: 0x06001C3A RID: 7226
		[DispId(170)]
		object Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001C3B RID: 7227
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001C3C RID: 7228
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([In] int Start, [In] int Length, [MarshalAs(UnmanagedType.BStr)] [In] string Text);

		// Token: 0x17000DD2 RID: 3538
		// (get) Token: 0x06001C3D RID: 7229
		// (set) Token: 0x06001C3E RID: 7230
		[DispId(138)]
		string Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DD3 RID: 3539
		[DispId(0)]
		[IndexerName("_Default")]
		object this[[In] int Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.IDispatch)]
			get;
		}

		// Token: 0x06001C40 RID: 7232
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
