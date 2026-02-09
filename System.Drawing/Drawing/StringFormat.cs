using System;
using System.ComponentModel;
using System.Drawing.Text;
using System.Runtime.InteropServices;

namespace System.Drawing
{
	// Token: 0x02000047 RID: 71
	public sealed class StringFormat : MarshalByRefObject, ICloneable, IDisposable
	{
		// Token: 0x060006B9 RID: 1721 RVA: 0x0001B78D File Offset: 0x0001998D
		private StringFormat(IntPtr format)
		{
			this.nativeFormat = format;
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x0001B79C File Offset: 0x0001999C
		public StringFormat() : this((StringFormatFlags)0, 0)
		{
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x0001B7A6 File Offset: 0x000199A6
		public StringFormat(StringFormatFlags options) : this(options, 0)
		{
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x0001B7B0 File Offset: 0x000199B0
		public StringFormat(StringFormatFlags options, int language)
		{
			int num = SafeNativeMethods.Gdip.GdipCreateStringFormat(options, language, out this.nativeFormat);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x0001B7DC File Offset: 0x000199DC
		public StringFormat(StringFormat format)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			int num = SafeNativeMethods.Gdip.GdipCloneStringFormat(new HandleRef(format, format.nativeFormat), out this.nativeFormat);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x0001B81F File Offset: 0x00019A1F
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x0001B830 File Offset: 0x00019A30
		private void Dispose(bool disposing)
		{
			if (this.nativeFormat != IntPtr.Zero)
			{
				try
				{
					SafeNativeMethods.Gdip.GdipDeleteStringFormat(new HandleRef(this, this.nativeFormat));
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
					this.nativeFormat = IntPtr.Zero;
				}
			}
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x0001B898 File Offset: 0x00019A98
		public object Clone()
		{
			IntPtr zero = IntPtr.Zero;
			int num = SafeNativeMethods.Gdip.GdipCloneStringFormat(new HandleRef(this, this.nativeFormat), out zero);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return new StringFormat(zero);
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x0001B8D4 File Offset: 0x00019AD4
		// (set) Token: 0x060006C2 RID: 1730 RVA: 0x0001B900 File Offset: 0x00019B00
		public StringFormatFlags FormatFlags
		{
			get
			{
				StringFormatFlags result;
				int num = SafeNativeMethods.Gdip.GdipGetStringFormatFlags(new HandleRef(this, this.nativeFormat), out result);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return result;
			}
			set
			{
				int num = SafeNativeMethods.Gdip.GdipSetStringFormatFlags(new HandleRef(this, this.nativeFormat), value);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
			}
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x0001B92C File Offset: 0x00019B2C
		public void SetMeasurableCharacterRanges(CharacterRange[] ranges)
		{
			int num = SafeNativeMethods.Gdip.GdipSetStringFormatMeasurableCharacterRanges(new HandleRef(this, this.nativeFormat), ranges.Length, ranges);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x0001B95C File Offset: 0x00019B5C
		// (set) Token: 0x060006C5 RID: 1733 RVA: 0x0001B98C File Offset: 0x00019B8C
		public StringAlignment Alignment
		{
			get
			{
				StringAlignment result = StringAlignment.Near;
				int num = SafeNativeMethods.Gdip.GdipGetStringFormatAlign(new HandleRef(this, this.nativeFormat), out result);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return result;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(StringAlignment));
				}
				int num = SafeNativeMethods.Gdip.GdipSetStringFormatAlign(new HandleRef(this, this.nativeFormat), value);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x0001B9DC File Offset: 0x00019BDC
		// (set) Token: 0x060006C7 RID: 1735 RVA: 0x0001BA0C File Offset: 0x00019C0C
		public StringAlignment LineAlignment
		{
			get
			{
				StringAlignment result = StringAlignment.Near;
				int num = SafeNativeMethods.Gdip.GdipGetStringFormatLineAlign(new HandleRef(this, this.nativeFormat), out result);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return result;
			}
			set
			{
				if (value < StringAlignment.Near || value > StringAlignment.Far)
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(StringAlignment));
				}
				int num = SafeNativeMethods.Gdip.GdipSetStringFormatLineAlign(new HandleRef(this, this.nativeFormat), value);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x0001BA54 File Offset: 0x00019C54
		// (set) Token: 0x060006C9 RID: 1737 RVA: 0x0001BA80 File Offset: 0x00019C80
		public HotkeyPrefix HotkeyPrefix
		{
			get
			{
				HotkeyPrefix result;
				int num = SafeNativeMethods.Gdip.GdipGetStringFormatHotkeyPrefix(new HandleRef(this, this.nativeFormat), out result);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return result;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(HotkeyPrefix));
				}
				int num = SafeNativeMethods.Gdip.GdipSetStringFormatHotkeyPrefix(new HandleRef(this, this.nativeFormat), value);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
			}
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x0001BAD0 File Offset: 0x00019CD0
		public void SetTabStops(float firstTabOffset, float[] tabStops)
		{
			if (firstTabOffset < 0f)
			{
				throw new ArgumentException(SR.GetString("InvalidArgument", new object[]
				{
					"firstTabOffset",
					firstTabOffset
				}));
			}
			int num = SafeNativeMethods.Gdip.GdipSetStringFormatTabStops(new HandleRef(this, this.nativeFormat), firstTabOffset, tabStops.Length, tabStops);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x0001BB30 File Offset: 0x00019D30
		public float[] GetTabStops(out float firstTabOffset)
		{
			int num = 0;
			int num2 = SafeNativeMethods.Gdip.GdipGetStringFormatTabStopCount(new HandleRef(this, this.nativeFormat), out num);
			if (num2 != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num2);
			}
			float[] array = new float[num];
			num2 = SafeNativeMethods.Gdip.GdipGetStringFormatTabStops(new HandleRef(this, this.nativeFormat), num, out firstTabOffset, array);
			if (num2 != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num2);
			}
			return array;
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x0001BB84 File Offset: 0x00019D84
		// (set) Token: 0x060006CD RID: 1741 RVA: 0x0001BBB0 File Offset: 0x00019DB0
		public StringTrimming Trimming
		{
			get
			{
				StringTrimming result;
				int num = SafeNativeMethods.Gdip.GdipGetStringFormatTrimming(new HandleRef(this, this.nativeFormat), out result);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return result;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 5))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(StringTrimming));
				}
				int num = SafeNativeMethods.Gdip.GdipSetStringFormatTrimming(new HandleRef(this, this.nativeFormat), value);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060006CE RID: 1742 RVA: 0x0001BC00 File Offset: 0x00019E00
		public static StringFormat GenericDefault
		{
			get
			{
				IntPtr format;
				int num = SafeNativeMethods.Gdip.GdipStringFormatGetGenericDefault(out format);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return new StringFormat(format);
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x0001BC28 File Offset: 0x00019E28
		public static StringFormat GenericTypographic
		{
			get
			{
				IntPtr format;
				int num = SafeNativeMethods.Gdip.GdipStringFormatGetGenericTypographic(out format);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return new StringFormat(format);
			}
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x0001BC50 File Offset: 0x00019E50
		public void SetDigitSubstitution(int language, StringDigitSubstitute substitute)
		{
			int num = SafeNativeMethods.Gdip.GdipSetStringFormatDigitSubstitution(new HandleRef(this, this.nativeFormat), language, substitute);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060006D1 RID: 1745 RVA: 0x0001BC7C File Offset: 0x00019E7C
		public StringDigitSubstitute DigitSubstitutionMethod
		{
			get
			{
				int num = 0;
				StringDigitSubstitute result;
				int num2 = SafeNativeMethods.Gdip.GdipGetStringFormatDigitSubstitution(new HandleRef(this, this.nativeFormat), out num, out result);
				if (num2 != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num2);
				}
				return result;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060006D2 RID: 1746 RVA: 0x0001BCAC File Offset: 0x00019EAC
		public int DigitSubstitutionLanguage
		{
			get
			{
				int result = 0;
				StringDigitSubstitute stringDigitSubstitute;
				int num = SafeNativeMethods.Gdip.GdipGetStringFormatDigitSubstitution(new HandleRef(this, this.nativeFormat), out result, out stringDigitSubstitute);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return result;
			}
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x0001BCDC File Offset: 0x00019EDC
		~StringFormat()
		{
			this.Dispose(false);
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x0001BD0C File Offset: 0x00019F0C
		public override string ToString()
		{
			return "[StringFormat, FormatFlags=" + this.FormatFlags.ToString() + "]";
		}

		// Token: 0x04000583 RID: 1411
		internal IntPtr nativeFormat;
	}
}
