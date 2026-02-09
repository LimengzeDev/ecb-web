using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001F6 RID: 502
	[TypeLibType(4288)]
	[DefaultMember("Type")]
	[Guid("000C03D1-0000-0000-C000-000000000046")]
	[ComImport]
	public interface PictureEffect : _IMsoDispObj
	{
		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x0600116D RID: 4461
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x0600116E RID: 4462
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x0600116F RID: 4463
		[DispId(0)]
		[IndexerName("Type")]
		MsoPictureEffectType Type { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x06001171 RID: 4465
		// (set) Token: 0x06001170 RID: 4464
		[DispId(1)]
		int Position { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001172 RID: 4466
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x06001173 RID: 4467
		[DispId(3)]
		EffectParameters EffectParameters { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x06001175 RID: 4469
		// (set) Token: 0x06001174 RID: 4468
		[DispId(4)]
		MsoTriState Visible { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
