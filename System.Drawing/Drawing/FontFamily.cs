using System;
using System.Drawing.Text;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace System.Drawing
{
	// Token: 0x0200003C RID: 60
	public sealed class FontFamily : MarshalByRefObject, IDisposable
	{
		// Token: 0x060005F0 RID: 1520 RVA: 0x0001A1A8 File Offset: 0x000183A8
		private void SetNativeFamily(IntPtr family)
		{
			this.nativeFamily = family;
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0001A1B1 File Offset: 0x000183B1
		internal FontFamily(IntPtr family)
		{
			this.SetNativeFamily(family);
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x0001A1C0 File Offset: 0x000183C0
		internal FontFamily(string name, bool createDefaultOnFail)
		{
			this.createDefaultOnFail = createDefaultOnFail;
			this.CreateFontFamily(name, null);
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x0001A1D7 File Offset: 0x000183D7
		public FontFamily(string name)
		{
			this.CreateFontFamily(name, null);
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x0001A1E7 File Offset: 0x000183E7
		public FontFamily(string name, FontCollection fontCollection)
		{
			this.CreateFontFamily(name, fontCollection);
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0001A1F8 File Offset: 0x000183F8
		private void CreateFontFamily(string name, FontCollection fontCollection)
		{
			IntPtr intPtr = IntPtr.Zero;
			IntPtr handle = (fontCollection == null) ? IntPtr.Zero : fontCollection.nativeFontCollection;
			int num = SafeNativeMethods.Gdip.GdipCreateFontFamilyFromName(name, new HandleRef(fontCollection, handle), out intPtr);
			if (num != 0)
			{
				if (this.createDefaultOnFail)
				{
					intPtr = FontFamily.GetGdipGenericSansSerif();
				}
				else
				{
					if (num == 14)
					{
						throw new ArgumentException(SR.GetString("GdiplusFontFamilyNotFound", new object[]
						{
							name
						}));
					}
					if (num == 16)
					{
						throw new ArgumentException(SR.GetString("GdiplusNotTrueTypeFont", new object[]
						{
							name
						}));
					}
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
			}
			this.SetNativeFamily(intPtr);
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x0001A28C File Offset: 0x0001848C
		public FontFamily(GenericFontFamilies genericFamily)
		{
			IntPtr zero = IntPtr.Zero;
			int num;
			switch (genericFamily)
			{
			case GenericFontFamilies.Serif:
				num = SafeNativeMethods.Gdip.GdipGetGenericFontFamilySerif(out zero);
				goto IL_3C;
			case GenericFontFamilies.SansSerif:
				num = SafeNativeMethods.Gdip.GdipGetGenericFontFamilySansSerif(out zero);
				goto IL_3C;
			}
			num = SafeNativeMethods.Gdip.GdipGetGenericFontFamilyMonospace(out zero);
			IL_3C:
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			this.SetNativeFamily(zero);
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x0001A2E8 File Offset: 0x000184E8
		~FontFamily()
		{
			this.Dispose(false);
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x0001A318 File Offset: 0x00018518
		internal IntPtr NativeFamily
		{
			get
			{
				return this.nativeFamily;
			}
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x0001A320 File Offset: 0x00018520
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			FontFamily fontFamily = obj as FontFamily;
			return fontFamily != null && fontFamily.NativeFamily == this.NativeFamily;
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x0001A350 File Offset: 0x00018550
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, "[{0}: Name={1}]", new object[]
			{
				base.GetType().Name,
				this.Name
			});
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x0001A37E File Offset: 0x0001857E
		public override int GetHashCode()
		{
			return this.GetName(0).GetHashCode();
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x0001A38C File Offset: 0x0001858C
		private static int CurrentLanguage
		{
			get
			{
				return CultureInfo.CurrentUICulture.LCID;
			}
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0001A398 File Offset: 0x00018598
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0001A3A8 File Offset: 0x000185A8
		private void Dispose(bool disposing)
		{
			if (this.nativeFamily != IntPtr.Zero)
			{
				try
				{
					SafeNativeMethods.Gdip.GdipDeleteFontFamily(new HandleRef(this, this.nativeFamily));
				}
				catch (Exception ex)
				{
					if (ClientUtils.IsCriticalException(ex))
					{
						throw;
					}
				}
				finally
				{
					this.nativeFamily = IntPtr.Zero;
				}
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x0001A410 File Offset: 0x00018610
		public string Name
		{
			get
			{
				return this.GetName(FontFamily.CurrentLanguage);
			}
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0001A420 File Offset: 0x00018620
		public string GetName(int language)
		{
			StringBuilder stringBuilder = new StringBuilder(32);
			int num = SafeNativeMethods.Gdip.GdipGetFamilyName(new HandleRef(this, this.NativeFamily), stringBuilder, language);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x0001A459 File Offset: 0x00018659
		public static FontFamily[] Families
		{
			get
			{
				return new InstalledFontCollection().Families;
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x0001A465 File Offset: 0x00018665
		public static FontFamily GenericSansSerif
		{
			get
			{
				return new FontFamily(FontFamily.GetGdipGenericSansSerif());
			}
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0001A474 File Offset: 0x00018674
		private static IntPtr GetGdipGenericSansSerif()
		{
			IntPtr zero = IntPtr.Zero;
			int num = SafeNativeMethods.Gdip.GdipGetGenericFontFamilySansSerif(out zero);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return zero;
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x0001A49A File Offset: 0x0001869A
		public static FontFamily GenericSerif
		{
			get
			{
				return new FontFamily(FontFamily.GetNativeGenericSerif());
			}
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0001A4A8 File Offset: 0x000186A8
		private static IntPtr GetNativeGenericSerif()
		{
			IntPtr zero = IntPtr.Zero;
			int num = SafeNativeMethods.Gdip.GdipGetGenericFontFamilySerif(out zero);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return zero;
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000606 RID: 1542 RVA: 0x0001A4CE File Offset: 0x000186CE
		public static FontFamily GenericMonospace
		{
			get
			{
				return new FontFamily(FontFamily.GetNativeGenericMonospace());
			}
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0001A4DC File Offset: 0x000186DC
		private static IntPtr GetNativeGenericMonospace()
		{
			IntPtr zero = IntPtr.Zero;
			int num = SafeNativeMethods.Gdip.GdipGetGenericFontFamilyMonospace(out zero);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return zero;
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x0001A502 File Offset: 0x00018702
		[Obsolete("Do not use method GetFamilies, use property Families instead")]
		public static FontFamily[] GetFamilies(Graphics graphics)
		{
			if (graphics == null)
			{
				throw new ArgumentNullException("graphics");
			}
			return new InstalledFontCollection().Families;
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x0001A51C File Offset: 0x0001871C
		public bool IsStyleAvailable(FontStyle style)
		{
			int num2;
			int num = SafeNativeMethods.Gdip.GdipIsStyleAvailable(new HandleRef(this, this.NativeFamily), style, out num2);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return num2 != 0;
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x0001A54C File Offset: 0x0001874C
		public int GetEmHeight(FontStyle style)
		{
			int result = 0;
			int num = SafeNativeMethods.Gdip.GdipGetEmHeight(new HandleRef(this, this.NativeFamily), style, out result);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return result;
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x0001A57C File Offset: 0x0001877C
		public int GetCellAscent(FontStyle style)
		{
			int result = 0;
			int num = SafeNativeMethods.Gdip.GdipGetCellAscent(new HandleRef(this, this.NativeFamily), style, out result);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return result;
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x0001A5AC File Offset: 0x000187AC
		public int GetCellDescent(FontStyle style)
		{
			int result = 0;
			int num = SafeNativeMethods.Gdip.GdipGetCellDescent(new HandleRef(this, this.NativeFamily), style, out result);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return result;
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x0001A5DC File Offset: 0x000187DC
		public int GetLineSpacing(FontStyle style)
		{
			int result = 0;
			int num = SafeNativeMethods.Gdip.GdipGetLineSpacing(new HandleRef(this, this.NativeFamily), style, out result);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return result;
		}

		// Token: 0x04000343 RID: 835
		private const int LANG_NEUTRAL = 0;

		// Token: 0x04000344 RID: 836
		private IntPtr nativeFamily;

		// Token: 0x04000345 RID: 837
		private bool createDefaultOnFail;
	}
}
