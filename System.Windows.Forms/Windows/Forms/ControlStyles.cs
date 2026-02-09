using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x02000160 RID: 352
	[Flags]
	public enum ControlStyles
	{
		// Token: 0x0400086C RID: 2156
		ContainerControl = 1,
		// Token: 0x0400086D RID: 2157
		UserPaint = 2,
		// Token: 0x0400086E RID: 2158
		Opaque = 4,
		// Token: 0x0400086F RID: 2159
		ResizeRedraw = 16,
		// Token: 0x04000870 RID: 2160
		FixedWidth = 32,
		// Token: 0x04000871 RID: 2161
		FixedHeight = 64,
		// Token: 0x04000872 RID: 2162
		StandardClick = 256,
		// Token: 0x04000873 RID: 2163
		Selectable = 512,
		// Token: 0x04000874 RID: 2164
		UserMouse = 1024,
		// Token: 0x04000875 RID: 2165
		SupportsTransparentBackColor = 2048,
		// Token: 0x04000876 RID: 2166
		StandardDoubleClick = 4096,
		// Token: 0x04000877 RID: 2167
		AllPaintingInWmPaint = 8192,
		// Token: 0x04000878 RID: 2168
		CacheText = 16384,
		// Token: 0x04000879 RID: 2169
		EnableNotifyMessage = 32768,
		// Token: 0x0400087A RID: 2170
		[EditorBrowsable(EditorBrowsableState.Never)]
		DoubleBuffer = 65536,
		// Token: 0x0400087B RID: 2171
		OptimizedDoubleBuffer = 131072,
		// Token: 0x0400087C RID: 2172
		UseTextForAccessibility = 262144
	}
}
