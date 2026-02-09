using System;

namespace System.Drawing.Text
{
	// Token: 0x02000088 RID: 136
	public sealed class InstalledFontCollection : FontCollection
	{
		// Token: 0x060008CC RID: 2252 RVA: 0x00022118 File Offset: 0x00020318
		public InstalledFontCollection()
		{
			this.nativeFontCollection = IntPtr.Zero;
			int num = SafeNativeMethods.Gdip.GdipNewInstalledFontCollection(out this.nativeFontCollection);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}
	}
}
