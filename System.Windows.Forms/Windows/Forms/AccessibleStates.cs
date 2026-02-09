using System;

namespace System.Windows.Forms
{
	// Token: 0x0200010C RID: 268
	[Flags]
	public enum AccessibleStates
	{
		// Token: 0x040004F0 RID: 1264
		None = 0,
		// Token: 0x040004F1 RID: 1265
		Unavailable = 1,
		// Token: 0x040004F2 RID: 1266
		Selected = 2,
		// Token: 0x040004F3 RID: 1267
		Focused = 4,
		// Token: 0x040004F4 RID: 1268
		Pressed = 8,
		// Token: 0x040004F5 RID: 1269
		Checked = 16,
		// Token: 0x040004F6 RID: 1270
		Mixed = 32,
		// Token: 0x040004F7 RID: 1271
		Indeterminate = 32,
		// Token: 0x040004F8 RID: 1272
		ReadOnly = 64,
		// Token: 0x040004F9 RID: 1273
		HotTracked = 128,
		// Token: 0x040004FA RID: 1274
		Default = 256,
		// Token: 0x040004FB RID: 1275
		Expanded = 512,
		// Token: 0x040004FC RID: 1276
		Collapsed = 1024,
		// Token: 0x040004FD RID: 1277
		Busy = 2048,
		// Token: 0x040004FE RID: 1278
		Floating = 4096,
		// Token: 0x040004FF RID: 1279
		Marqueed = 8192,
		// Token: 0x04000500 RID: 1280
		Animated = 16384,
		// Token: 0x04000501 RID: 1281
		Invisible = 32768,
		// Token: 0x04000502 RID: 1282
		Offscreen = 65536,
		// Token: 0x04000503 RID: 1283
		Sizeable = 131072,
		// Token: 0x04000504 RID: 1284
		Moveable = 262144,
		// Token: 0x04000505 RID: 1285
		SelfVoicing = 524288,
		// Token: 0x04000506 RID: 1286
		Focusable = 1048576,
		// Token: 0x04000507 RID: 1287
		Selectable = 2097152,
		// Token: 0x04000508 RID: 1288
		Linked = 4194304,
		// Token: 0x04000509 RID: 1289
		Traversed = 8388608,
		// Token: 0x0400050A RID: 1290
		MultiSelectable = 16777216,
		// Token: 0x0400050B RID: 1291
		ExtSelectable = 33554432,
		// Token: 0x0400050C RID: 1292
		AlertLow = 67108864,
		// Token: 0x0400050D RID: 1293
		AlertMedium = 134217728,
		// Token: 0x0400050E RID: 1294
		AlertHigh = 268435456,
		// Token: 0x0400050F RID: 1295
		Protected = 536870912,
		// Token: 0x04000510 RID: 1296
		HasPopup = 1073741824,
		// Token: 0x04000511 RID: 1297
		[Obsolete("This enumeration value has been deprecated. There is no replacement. http://go.microsoft.com/fwlink/?linkid=14202")]
		Valid = 1073741823
	}
}
