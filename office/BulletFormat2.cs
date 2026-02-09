using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001C7 RID: 455
	[Guid("000C03B9-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface BulletFormat2 : _IMsoDispObj
	{
		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x0600107A RID: 4218
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x0600107B RID: 4219
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x0600107C RID: 4220
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x0600107D RID: 4221
		// (set) Token: 0x0600107E RID: 4222
		[DispId(2)]
		int Character { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x0600107F RID: 4223
		[DispId(3)]
		Font2 Font { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x06001080 RID: 4224
		[DispId(4)]
		int Number { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001081 RID: 4225
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Picture([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x06001082 RID: 4226
		// (set) Token: 0x06001083 RID: 4227
		[DispId(6)]
		float RelativeSize { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x06001084 RID: 4228
		// (set) Token: 0x06001085 RID: 4229
		[DispId(7)]
		int StartValue { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x06001086 RID: 4230
		// (set) Token: 0x06001087 RID: 4231
		[DispId(8)]
		MsoNumberedBulletStyle Style { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x06001088 RID: 4232
		// (set) Token: 0x06001089 RID: 4233
		[DispId(9)]
		MsoBulletType Type { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x0600108A RID: 4234
		// (set) Token: 0x0600108B RID: 4235
		[DispId(10)]
		MsoTriState UseTextColor { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x0600108C RID: 4236
		// (set) Token: 0x0600108D RID: 4237
		[DispId(11)]
		MsoTriState UseTextFont { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x0600108E RID: 4238
		// (set) Token: 0x0600108F RID: 4239
		[DispId(12)]
		MsoTriState Visible { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
