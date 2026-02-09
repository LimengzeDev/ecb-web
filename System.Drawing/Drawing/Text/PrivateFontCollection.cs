using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace System.Drawing.Text
{
	// Token: 0x02000089 RID: 137
	public sealed class PrivateFontCollection : FontCollection
	{
		// Token: 0x060008CD RID: 2253 RVA: 0x0002214C File Offset: 0x0002034C
		public PrivateFontCollection()
		{
			this.nativeFontCollection = IntPtr.Zero;
			int num = SafeNativeMethods.Gdip.GdipNewPrivateFontCollection(out this.nativeFontCollection);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			if (!LocalAppContextSwitches.DoNotRemoveGdiFontsResourcesFromFontCollection)
			{
				this.gdiFonts = new List<string>();
			}
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x00022194 File Offset: 0x00020394
		protected override void Dispose(bool disposing)
		{
			if (this.nativeFontCollection != IntPtr.Zero)
			{
				try
				{
					SafeNativeMethods.Gdip.GdipDeletePrivateFontCollection(out this.nativeFontCollection);
					if (this.gdiFonts != null)
					{
						foreach (string fileName in this.gdiFonts)
						{
							SafeNativeMethods.RemoveFontFile(fileName);
						}
						this.gdiFonts.Clear();
						this.gdiFonts = null;
					}
				}
				catch (Exception ex)
				{
					if (ClientUtils.IsSecurityOrCriticalException(ex))
					{
						throw;
					}
				}
				finally
				{
					this.nativeFontCollection = IntPtr.Zero;
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x0002225C File Offset: 0x0002045C
		public void AddFontFile(string filename)
		{
			IntSecurity.DemandReadFileIO(filename);
			int num = SafeNativeMethods.Gdip.GdipPrivateAddFontFile(new HandleRef(this, this.nativeFontCollection), filename);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			if (SafeNativeMethods.AddFontFile(filename) != 0 && this.gdiFonts != null)
			{
				this.gdiFonts.Add(filename);
			}
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x000222A8 File Offset: 0x000204A8
		public void AddMemoryFont(IntPtr memory, int length)
		{
			IntSecurity.ObjectFromWin32Handle.Demand();
			int num = SafeNativeMethods.Gdip.GdipPrivateAddMemoryFont(new HandleRef(this, this.nativeFontCollection), new HandleRef(null, memory), length);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x04000728 RID: 1832
		private List<string> gdiFonts;
	}
}
