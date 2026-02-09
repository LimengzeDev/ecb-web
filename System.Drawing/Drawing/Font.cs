using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Drawing.Internal;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;

namespace System.Drawing
{
	// Token: 0x0200003B RID: 59
	[TypeConverter(typeof(FontConverter))]
	[Editor("System.Drawing.Design.FontEditor, System.Drawing.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	[ComVisible(true)]
	[Serializable]
	public sealed class Font : MarshalByRefObject, ICloneable, ISerializable, IDisposable
	{
		// Token: 0x060005B7 RID: 1463 RVA: 0x000192D8 File Offset: 0x000174D8
		private void CreateNativeFont()
		{
			int num = SafeNativeMethods.Gdip.GdipCreateFont(new HandleRef(this, this.fontFamily.NativeFamily), this.fontSize, this.fontStyle, this.fontUnit, out this.nativeFont);
			if (num == 15)
			{
				throw new ArgumentException(SR.GetString("GdiplusFontStyleNotFound", new object[]
				{
					this.fontFamily.Name,
					this.fontStyle.ToString()
				}));
			}
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0001935C File Offset: 0x0001755C
		private Font(SerializationInfo info, StreamingContext context)
		{
			string familyName = null;
			float emSize = -1f;
			FontStyle style = FontStyle.Regular;
			GraphicsUnit unit = GraphicsUnit.Point;
			SingleConverter singleConverter = new SingleConverter();
			SerializationInfoEnumerator enumerator = info.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (string.Equals(enumerator.Name, "Name", StringComparison.OrdinalIgnoreCase))
				{
					familyName = (string)enumerator.Value;
				}
				else if (string.Equals(enumerator.Name, "Size", StringComparison.OrdinalIgnoreCase))
				{
					if (enumerator.Value is string)
					{
						emSize = (float)singleConverter.ConvertFrom(enumerator.Value);
					}
					else
					{
						emSize = (float)enumerator.Value;
					}
				}
				else if (string.Compare(enumerator.Name, "Style", true, CultureInfo.InvariantCulture) == 0)
				{
					style = (FontStyle)enumerator.Value;
				}
				else if (string.Compare(enumerator.Name, "Unit", true, CultureInfo.InvariantCulture) == 0)
				{
					unit = (GraphicsUnit)enumerator.Value;
				}
			}
			this.Initialize(familyName, emSize, style, unit, 1, Font.IsVerticalName(familyName));
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x0001947C File Offset: 0x0001767C
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		void ISerializable.GetObjectData(SerializationInfo si, StreamingContext context)
		{
			si.AddValue("Name", string.IsNullOrEmpty(this.OriginalFontName) ? this.Name : this.OriginalFontName);
			si.AddValue("Size", this.Size);
			si.AddValue("Style", this.Style);
			si.AddValue("Unit", this.Unit);
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x000194EC File Offset: 0x000176EC
		public Font(Font prototype, FontStyle newStyle)
		{
			this.originalFontName = prototype.OriginalFontName;
			this.Initialize(prototype.FontFamily, prototype.Size, newStyle, prototype.Unit, 1, false);
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x00019538 File Offset: 0x00017738
		public Font(FontFamily family, float emSize, FontStyle style, GraphicsUnit unit)
		{
			this.Initialize(family, emSize, style, unit, 1, false);
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x0001955F File Offset: 0x0001775F
		public Font(FontFamily family, float emSize, FontStyle style, GraphicsUnit unit, byte gdiCharSet)
		{
			this.Initialize(family, emSize, style, unit, gdiCharSet, false);
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x00019587 File Offset: 0x00017787
		public Font(FontFamily family, float emSize, FontStyle style, GraphicsUnit unit, byte gdiCharSet, bool gdiVerticalFont)
		{
			this.Initialize(family, emSize, style, unit, gdiCharSet, gdiVerticalFont);
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x000195B0 File Offset: 0x000177B0
		public Font(string familyName, float emSize, FontStyle style, GraphicsUnit unit, byte gdiCharSet)
		{
			this.Initialize(familyName, emSize, style, unit, gdiCharSet, Font.IsVerticalName(familyName));
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x000195E0 File Offset: 0x000177E0
		public Font(string familyName, float emSize, FontStyle style, GraphicsUnit unit, byte gdiCharSet, bool gdiVerticalFont)
		{
			if (float.IsNaN(emSize) || float.IsInfinity(emSize) || emSize <= 0f)
			{
				throw new ArgumentException(SR.GetString("InvalidBoundArgument", new object[]
				{
					"emSize",
					emSize,
					0,
					"System.Single.MaxValue"
				}), "emSize");
			}
			this.Initialize(familyName, emSize, style, unit, gdiCharSet, gdiVerticalFont);
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x00019669 File Offset: 0x00017869
		public Font(FontFamily family, float emSize, FontStyle style)
		{
			this.Initialize(family, emSize, style, GraphicsUnit.Point, 1, false);
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0001968F File Offset: 0x0001788F
		public Font(FontFamily family, float emSize, GraphicsUnit unit)
		{
			this.Initialize(family, emSize, FontStyle.Regular, unit, 1, false);
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x000196B5 File Offset: 0x000178B5
		public Font(FontFamily family, float emSize)
		{
			this.Initialize(family, emSize, FontStyle.Regular, GraphicsUnit.Point, 1, false);
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x000196DB File Offset: 0x000178DB
		public Font(string familyName, float emSize, FontStyle style, GraphicsUnit unit)
		{
			this.Initialize(familyName, emSize, style, unit, 1, Font.IsVerticalName(familyName));
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x00019707 File Offset: 0x00017907
		public Font(string familyName, float emSize, FontStyle style)
		{
			this.Initialize(familyName, emSize, style, GraphicsUnit.Point, 1, Font.IsVerticalName(familyName));
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x00019732 File Offset: 0x00017932
		public Font(string familyName, float emSize, GraphicsUnit unit)
		{
			this.Initialize(familyName, emSize, FontStyle.Regular, unit, 1, Font.IsVerticalName(familyName));
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x0001975D File Offset: 0x0001795D
		public Font(string familyName, float emSize)
		{
			this.Initialize(familyName, emSize, FontStyle.Regular, GraphicsUnit.Point, 1, Font.IsVerticalName(familyName));
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x00019788 File Offset: 0x00017988
		private Font(IntPtr nativeFont, byte gdiCharSet, bool gdiVerticalFont)
		{
			float emSize = 0f;
			GraphicsUnit unit = GraphicsUnit.Point;
			FontStyle style = FontStyle.Regular;
			IntPtr zero = IntPtr.Zero;
			this.nativeFont = nativeFont;
			int num = SafeNativeMethods.Gdip.GdipGetFontUnit(new HandleRef(this, nativeFont), out unit);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			num = SafeNativeMethods.Gdip.GdipGetFontSize(new HandleRef(this, nativeFont), out emSize);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			num = SafeNativeMethods.Gdip.GdipGetFontStyle(new HandleRef(this, nativeFont), out style);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			num = SafeNativeMethods.Gdip.GdipGetFamily(new HandleRef(this, nativeFont), out zero);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			this.SetFontFamily(new FontFamily(zero));
			this.Initialize(this.fontFamily, emSize, style, unit, gdiCharSet, gdiVerticalFont);
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00019849 File Offset: 0x00017A49
		private void Initialize(string familyName, float emSize, FontStyle style, GraphicsUnit unit, byte gdiCharSet, bool gdiVerticalFont)
		{
			this.originalFontName = familyName;
			this.SetFontFamily(new FontFamily(Font.StripVerticalName(familyName), true));
			this.Initialize(this.fontFamily, emSize, style, unit, gdiCharSet, gdiVerticalFont);
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00019878 File Offset: 0x00017A78
		private void Initialize(FontFamily family, float emSize, FontStyle style, GraphicsUnit unit, byte gdiCharSet, bool gdiVerticalFont)
		{
			if (family == null)
			{
				throw new ArgumentNullException("family");
			}
			if (float.IsNaN(emSize) || float.IsInfinity(emSize) || emSize <= 0f)
			{
				throw new ArgumentException(SR.GetString("InvalidBoundArgument", new object[]
				{
					"emSize",
					emSize,
					0,
					"System.Single.MaxValue"
				}), "emSize");
			}
			this.fontSize = emSize;
			this.fontStyle = style;
			this.fontUnit = unit;
			this.gdiCharSet = gdiCharSet;
			this.gdiVerticalFont = gdiVerticalFont;
			if (this.fontFamily == null)
			{
				this.SetFontFamily(new FontFamily(family.NativeFamily));
			}
			if (this.nativeFont == IntPtr.Zero)
			{
				this.CreateNativeFont();
			}
			int num = SafeNativeMethods.Gdip.GdipGetFontSize(new HandleRef(this, this.nativeFont), out this.fontSize);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00019964 File Offset: 0x00017B64
		public static Font FromHfont(IntPtr hfont)
		{
			IntSecurity.ObjectFromWin32Handle.Demand();
			SafeNativeMethods.LOGFONT logfont = new SafeNativeMethods.LOGFONT();
			SafeNativeMethods.GetObject(new HandleRef(null, hfont), logfont);
			IntPtr dc = UnsafeNativeMethods.GetDC(NativeMethods.NullHandleRef);
			Font result;
			try
			{
				result = Font.FromLogFont(logfont, dc);
			}
			finally
			{
				UnsafeNativeMethods.ReleaseDC(NativeMethods.NullHandleRef, new HandleRef(null, dc));
			}
			return result;
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x000199C8 File Offset: 0x00017BC8
		public static Font FromLogFont(object lf)
		{
			IntPtr dc = UnsafeNativeMethods.GetDC(NativeMethods.NullHandleRef);
			Font result;
			try
			{
				result = Font.FromLogFont(lf, dc);
			}
			finally
			{
				UnsafeNativeMethods.ReleaseDC(NativeMethods.NullHandleRef, new HandleRef(null, dc));
			}
			return result;
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x00019A10 File Offset: 0x00017C10
		public static Font FromLogFont(object lf, IntPtr hdc)
		{
			IntSecurity.ObjectFromWin32Handle.Demand();
			IntPtr zero = IntPtr.Zero;
			int num;
			if (Marshal.SystemDefaultCharSize == 1)
			{
				num = SafeNativeMethods.Gdip.GdipCreateFontFromLogfontA(new HandleRef(null, hdc), lf, out zero);
			}
			else
			{
				num = SafeNativeMethods.Gdip.GdipCreateFontFromLogfontW(new HandleRef(null, hdc), lf, out zero);
			}
			if (num == 16)
			{
				throw new ArgumentException(SR.GetString("GdiplusNotTrueTypeFont_NoName"));
			}
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			if (zero == IntPtr.Zero)
			{
				throw new ArgumentException(SR.GetString("GdiplusNotTrueTypeFont", new object[]
				{
					lf.ToString()
				}));
			}
			bool flag;
			if (Marshal.SystemDefaultCharSize == 1)
			{
				flag = (Marshal.ReadByte(lf, 28) == 64);
			}
			else
			{
				flag = (Marshal.ReadInt16(lf, 28) == 64);
			}
			return new Font(zero, Marshal.ReadByte(lf, 23), flag);
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00019AD8 File Offset: 0x00017CD8
		public static Font FromHdc(IntPtr hdc)
		{
			IntSecurity.ObjectFromWin32Handle.Demand();
			IntPtr zero = IntPtr.Zero;
			int num = SafeNativeMethods.Gdip.GdipCreateFontFromDC(new HandleRef(null, hdc), ref zero);
			if (num == 16)
			{
				throw new ArgumentException(SR.GetString("GdiplusNotTrueTypeFont_NoName"));
			}
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return new Font(zero, 0, false);
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x00019B2C File Offset: 0x00017D2C
		public object Clone()
		{
			IntPtr zero = IntPtr.Zero;
			int num = SafeNativeMethods.Gdip.GdipCloneFont(new HandleRef(this, this.nativeFont), out zero);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return new Font(zero, this.gdiCharSet, this.gdiVerticalFont);
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x00019B71 File Offset: 0x00017D71
		internal IntPtr NativeFont
		{
			get
			{
				return this.nativeFont;
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x00019B79 File Offset: 0x00017D79
		[Browsable(false)]
		public FontFamily FontFamily
		{
			get
			{
				return this.fontFamily;
			}
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x00019B81 File Offset: 0x00017D81
		private void SetFontFamily(FontFamily family)
		{
			this.fontFamily = family;
			new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Assert();
			GC.SuppressFinalize(this.fontFamily);
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00019BA0 File Offset: 0x00017DA0
		~Font()
		{
			this.Dispose(false);
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00019BD0 File Offset: 0x00017DD0
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00019BE0 File Offset: 0x00017DE0
		private void Dispose(bool disposing)
		{
			if (this.nativeFont != IntPtr.Zero)
			{
				try
				{
					SafeNativeMethods.Gdip.GdipDeleteFont(new HandleRef(this, this.nativeFont));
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
					this.nativeFont = IntPtr.Zero;
				}
			}
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x00019C48 File Offset: 0x00017E48
		private static bool IsVerticalName(string familyName)
		{
			return familyName != null && familyName.Length > 0 && familyName[0] == '@';
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x00019C63 File Offset: 0x00017E63
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool Bold
		{
			get
			{
				return (this.Style & FontStyle.Bold) > FontStyle.Regular;
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x00019C70 File Offset: 0x00017E70
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public byte GdiCharSet
		{
			get
			{
				return this.gdiCharSet;
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x00019C78 File Offset: 0x00017E78
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool GdiVerticalFont
		{
			get
			{
				return this.gdiVerticalFont;
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x00019C80 File Offset: 0x00017E80
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool Italic
		{
			get
			{
				return (this.Style & FontStyle.Italic) > FontStyle.Regular;
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x00019C8D File Offset: 0x00017E8D
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Editor("System.Drawing.Design.FontNameEditor, System.Drawing.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[TypeConverter(typeof(FontConverter.FontNameConverter))]
		public string Name
		{
			get
			{
				return this.FontFamily.Name;
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x060005DB RID: 1499 RVA: 0x00019C9A File Offset: 0x00017E9A
		[Browsable(false)]
		public string OriginalFontName
		{
			get
			{
				return this.originalFontName;
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x00019CA2 File Offset: 0x00017EA2
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool Strikeout
		{
			get
			{
				return (this.Style & FontStyle.Strikeout) > FontStyle.Regular;
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x00019CAF File Offset: 0x00017EAF
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool Underline
		{
			get
			{
				return (this.Style & FontStyle.Underline) > FontStyle.Regular;
			}
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00019CBC File Offset: 0x00017EBC
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			Font font = obj as Font;
			return font != null && (font.FontFamily.Equals(this.FontFamily) && font.GdiVerticalFont == this.GdiVerticalFont && font.GdiCharSet == this.GdiCharSet && font.Style == this.Style && font.Size == this.Size) && font.Unit == this.Unit;
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00019D36 File Offset: 0x00017F36
		public override int GetHashCode()
		{
			return (int)(((uint)this.fontStyle << 13 | this.fontStyle >> 19) ^ (FontStyle)((uint)this.fontUnit << 26 | this.fontUnit >> 6) ^ (FontStyle)((uint)this.fontSize << 7 | (uint)this.fontSize >> 25));
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00019D73 File Offset: 0x00017F73
		private static string StripVerticalName(string familyName)
		{
			if (familyName != null && familyName.Length > 1 && familyName[0] == '@')
			{
				return familyName.Substring(1);
			}
			return familyName;
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x00019D98 File Offset: 0x00017F98
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, "[{0}: Name={1}, Size={2}, Units={3}, GdiCharSet={4}, GdiVerticalFont={5}]", new object[]
			{
				base.GetType().Name,
				this.FontFamily.Name,
				this.fontSize,
				(int)this.fontUnit,
				this.gdiCharSet,
				this.gdiVerticalFont
			});
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x00019E10 File Offset: 0x00018010
		public void ToLogFont(object logFont)
		{
			IntPtr dc = UnsafeNativeMethods.GetDC(NativeMethods.NullHandleRef);
			try
			{
				Graphics graphics = Graphics.FromHdcInternal(dc);
				try
				{
					this.ToLogFont(logFont, graphics);
				}
				finally
				{
					graphics.Dispose();
				}
			}
			finally
			{
				UnsafeNativeMethods.ReleaseDC(NativeMethods.NullHandleRef, new HandleRef(null, dc));
			}
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00019E70 File Offset: 0x00018070
		public void ToLogFont(object logFont, Graphics graphics)
		{
			IntSecurity.ObjectFromWin32Handle.Demand();
			if (graphics == null)
			{
				throw new ArgumentNullException("graphics");
			}
			int num;
			if (Marshal.SystemDefaultCharSize == 1)
			{
				num = SafeNativeMethods.Gdip.GdipGetLogFontA(new HandleRef(this, this.NativeFont), new HandleRef(graphics, graphics.NativeGraphics), logFont);
			}
			else
			{
				num = SafeNativeMethods.Gdip.GdipGetLogFontW(new HandleRef(this, this.NativeFont), new HandleRef(graphics, graphics.NativeGraphics), logFont);
			}
			if (this.gdiVerticalFont)
			{
				if (Marshal.SystemDefaultCharSize == 1)
				{
					for (int i = 30; i >= 0; i--)
					{
						Marshal.WriteByte(logFont, 28 + i + 1, Marshal.ReadByte(logFont, 28 + i));
					}
					Marshal.WriteByte(logFont, 28, 64);
				}
				else
				{
					for (int j = 60; j >= 0; j -= 2)
					{
						Marshal.WriteInt16(logFont, 28 + j + 2, Marshal.ReadInt16(logFont, 28 + j));
					}
					Marshal.WriteInt16(logFont, 28, 64);
				}
			}
			if (Marshal.ReadByte(logFont, 23) == 0)
			{
				Marshal.WriteByte(logFont, 23, this.gdiCharSet);
			}
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x00019F6C File Offset: 0x0001816C
		public IntPtr ToHfont()
		{
			SafeNativeMethods.LOGFONT logfont = new SafeNativeMethods.LOGFONT();
			IntSecurity.ObjectFromWin32Handle.Assert();
			try
			{
				this.ToLogFont(logfont);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			IntPtr intPtr = IntUnsafeNativeMethods.IntCreateFontIndirect(logfont);
			if (intPtr == IntPtr.Zero)
			{
				throw new Win32Exception();
			}
			return intPtr;
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x00019FC4 File Offset: 0x000181C4
		public float GetHeight(Graphics graphics)
		{
			if (graphics == null)
			{
				throw new ArgumentNullException("graphics");
			}
			float result;
			int num = SafeNativeMethods.Gdip.GdipGetFontHeight(new HandleRef(this, this.NativeFont), new HandleRef(graphics, graphics.NativeGraphics), out result);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return result;
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0001A00C File Offset: 0x0001820C
		public float GetHeight()
		{
			IntPtr dc = UnsafeNativeMethods.GetDC(NativeMethods.NullHandleRef);
			float result = 0f;
			try
			{
				using (Graphics graphics = Graphics.FromHdcInternal(dc))
				{
					result = this.GetHeight(graphics);
				}
			}
			finally
			{
				UnsafeNativeMethods.ReleaseDC(NativeMethods.NullHandleRef, new HandleRef(null, dc));
			}
			return result;
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0001A078 File Offset: 0x00018278
		public float GetHeight(float dpi)
		{
			float result;
			int num = SafeNativeMethods.Gdip.GdipGetFontHeightGivenDPI(new HandleRef(this, this.NativeFont), dpi, out result);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return result;
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x0001A0A5 File Offset: 0x000182A5
		[Browsable(false)]
		public FontStyle Style
		{
			get
			{
				return this.fontStyle;
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x0001A0AD File Offset: 0x000182AD
		public float Size
		{
			get
			{
				return this.fontSize;
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x0001A0B8 File Offset: 0x000182B8
		[Browsable(false)]
		public float SizeInPoints
		{
			get
			{
				if (this.Unit == GraphicsUnit.Point)
				{
					return this.Size;
				}
				IntPtr dc = UnsafeNativeMethods.GetDC(NativeMethods.NullHandleRef);
				float result;
				try
				{
					using (Graphics graphics = Graphics.FromHdcInternal(dc))
					{
						float num = (float)((double)graphics.DpiY / 72.0);
						float height = this.GetHeight(graphics);
						float num2 = height * (float)this.FontFamily.GetEmHeight(this.Style) / (float)this.FontFamily.GetLineSpacing(this.Style);
						result = num2 / num;
					}
				}
				finally
				{
					UnsafeNativeMethods.ReleaseDC(NativeMethods.NullHandleRef, new HandleRef(null, dc));
				}
				return result;
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x0001A170 File Offset: 0x00018370
		[TypeConverter(typeof(FontConverter.FontUnitConverter))]
		public GraphicsUnit Unit
		{
			get
			{
				return this.fontUnit;
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x0001A178 File Offset: 0x00018378
		[Browsable(false)]
		public int Height
		{
			get
			{
				return (int)Math.Ceiling((double)this.GetHeight());
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x0001A187 File Offset: 0x00018387
		[Browsable(false)]
		public bool IsSystemFont
		{
			get
			{
				return !string.IsNullOrEmpty(this.systemFontName);
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x0001A197 File Offset: 0x00018397
		[Browsable(false)]
		public string SystemFontName
		{
			get
			{
				return this.systemFontName;
			}
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0001A19F File Offset: 0x0001839F
		internal void SetSystemFontName(string systemFontName)
		{
			this.systemFontName = systemFontName;
		}

		// Token: 0x04000338 RID: 824
		private const int LogFontCharSetOffset = 23;

		// Token: 0x04000339 RID: 825
		private const int LogFontNameOffset = 28;

		// Token: 0x0400033A RID: 826
		private IntPtr nativeFont;

		// Token: 0x0400033B RID: 827
		private float fontSize;

		// Token: 0x0400033C RID: 828
		private FontStyle fontStyle;

		// Token: 0x0400033D RID: 829
		private FontFamily fontFamily;

		// Token: 0x0400033E RID: 830
		private GraphicsUnit fontUnit;

		// Token: 0x0400033F RID: 831
		private byte gdiCharSet = 1;

		// Token: 0x04000340 RID: 832
		private bool gdiVerticalFont;

		// Token: 0x04000341 RID: 833
		private string systemFontName = "";

		// Token: 0x04000342 RID: 834
		private string originalFontName;
	}
}
