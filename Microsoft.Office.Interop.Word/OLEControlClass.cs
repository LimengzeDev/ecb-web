using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001D9 RID: 473
	[ClassInterface(0)]
	[ComSourceInterfaces("Microsoft.Office.Interop.Word.OCXEvents\0\0")]
	[Guid("000209F2-0000-0000-C000-000000000046")]
	[TypeLibType(18)]
	[ComImport]
	public class OLEControlClass : _OLEControl, OLEControl, OCXEvents_Event
	{
		// Token: 0x0600184C RID: 6220
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern OLEControlClass();

		// Token: 0x17000C38 RID: 3128
		// (get) Token: 0x0600184D RID: 6221
		// (set) Token: 0x0600184E RID: 6222
		[DispId(-2147417853)]
		public virtual extern float Left { [DispId(-2147417853)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(-2147417853)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C39 RID: 3129
		// (get) Token: 0x0600184F RID: 6223
		// (set) Token: 0x06001850 RID: 6224
		[DispId(-2147417852)]
		public virtual extern float Top { [DispId(-2147417852)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(-2147417852)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x06001851 RID: 6225
		// (set) Token: 0x06001852 RID: 6226
		[DispId(-2147417851)]
		public virtual extern float Height { [DispId(-2147417851)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(-2147417851)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x06001853 RID: 6227
		// (set) Token: 0x06001854 RID: 6228
		[DispId(-2147417850)]
		public virtual extern float Width { [DispId(-2147417850)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(-2147417850)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x06001855 RID: 6229
		// (set) Token: 0x06001856 RID: 6230
		[DispId(-2147418112)]
		public virtual extern string Name { [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x06001857 RID: 6231
		[DispId(-2147417849)]
		public virtual extern object Automation { [DispId(-2147417849)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001858 RID: 6232
		[DispId(-2147417568)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Select();

		// Token: 0x06001859 RID: 6233
		[DispId(-2147417560)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Copy();

		// Token: 0x0600185A RID: 6234
		[DispId(-2147417559)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Cut();

		// Token: 0x0600185B RID: 6235
		[DispId(-2147417520)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Delete();

		// Token: 0x0600185C RID: 6236
		[DispId(-2147417519)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Activate();

		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x0600185D RID: 6237
		// (set) Token: 0x0600185E RID: 6238
		[DispId(-2147415101)]
		public virtual extern string AltHTML { [TypeLibFunc(64)] [DispId(-2147415101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147415101)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x14000095 RID: 149
		// (add) Token: 0x0600185F RID: 6239
		// (remove) Token: 0x06001860 RID: 6240
		public virtual extern event OCXEvents_GotFocusEventHandler GotFocus;

		// Token: 0x14000096 RID: 150
		// (add) Token: 0x06001861 RID: 6241
		// (remove) Token: 0x06001862 RID: 6242
		public virtual extern event OCXEvents_LostFocusEventHandler LostFocus;
	}
}
