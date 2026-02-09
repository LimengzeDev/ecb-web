using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200006D RID: 109
	[TypeLibType(4304)]
	[Guid("000C0324-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Balloon : _IMsoDispObj
	{
		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000477 RID: 1143
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000478 RID: 1144
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000479 RID: 1145
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x0600047A RID: 1146
		[DispId(1610809345)]
		object Checkboxes { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x0600047B RID: 1147
		[DispId(1610809346)]
		object Labels { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x0600047D RID: 1149
		// (set) Token: 0x0600047C RID: 1148
		[DispId(1610809347)]
		MsoBalloonType BalloonType { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x0600047F RID: 1151
		// (set) Token: 0x0600047E RID: 1150
		[DispId(1610809349)]
		MsoIconType Icon { [DispId(1610809349)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809349)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000481 RID: 1153
		// (set) Token: 0x06000480 RID: 1152
		[DispId(1610809351)]
		string Heading { [DispId(1610809351)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809351)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000483 RID: 1155
		// (set) Token: 0x06000482 RID: 1154
		[DispId(1610809353)]
		string Text { [DispId(1610809353)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809353)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000485 RID: 1157
		// (set) Token: 0x06000484 RID: 1156
		[DispId(1610809355)]
		MsoModeType Mode { [DispId(1610809355)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809355)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000487 RID: 1159
		// (set) Token: 0x06000486 RID: 1158
		[DispId(1610809357)]
		MsoAnimationType Animation { [DispId(1610809357)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809357)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000489 RID: 1161
		// (set) Token: 0x06000488 RID: 1160
		[DispId(1610809359)]
		MsoButtonSetType Button { [DispId(1610809359)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809359)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x0600048B RID: 1163
		// (set) Token: 0x0600048A RID: 1162
		[DispId(1610809361)]
		string Callback { [DispId(1610809361)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809361)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x0600048D RID: 1165
		// (set) Token: 0x0600048C RID: 1164
		[DispId(1610809363)]
		int Private { [DispId(1610809363)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809363)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600048E RID: 1166
		[DispId(1610809365)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetAvoidRectangle([In] int Left, [In] int Top, [In] int Right, [In] int Bottom);

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x0600048F RID: 1167
		[DispId(1610809366)]
		string Name { [DispId(1610809366)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000490 RID: 1168
		[DispId(1610809367)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		MsoBalloonButtonType Show();

		// Token: 0x06000491 RID: 1169
		[DispId(1610809368)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close();
	}
}
