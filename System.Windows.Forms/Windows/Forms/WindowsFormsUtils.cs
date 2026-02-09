using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Windows.Forms.Internal;

namespace System.Windows.Forms
{
	// Token: 0x02000438 RID: 1080
	internal sealed class WindowsFormsUtils
	{
		// Token: 0x17001273 RID: 4723
		// (get) Token: 0x06004B3C RID: 19260 RVA: 0x00136610 File Offset: 0x00134810
		public static Point LastCursorPoint
		{
			get
			{
				int messagePos = SafeNativeMethods.GetMessagePos();
				return new Point(NativeMethods.Util.SignedLOWORD(messagePos), NativeMethods.Util.SignedHIWORD(messagePos));
			}
		}

		// Token: 0x06004B3D RID: 19261 RVA: 0x00136634 File Offset: 0x00134834
		public static Graphics CreateMeasurementGraphics()
		{
			return Graphics.FromHdcInternal(WindowsGraphicsCacheManager.MeasurementGraphics.DeviceContext.Hdc);
		}

		// Token: 0x06004B3E RID: 19262 RVA: 0x0013664C File Offset: 0x0013484C
		public static bool ContainsMnemonic(string text)
		{
			if (text != null)
			{
				int length = text.Length;
				int num = text.IndexOf('&', 0);
				if (num >= 0 && num <= length - 2)
				{
					int num2 = text.IndexOf('&', num + 1);
					if (num2 == -1)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06004B3F RID: 19263 RVA: 0x0013668A File Offset: 0x0013488A
		internal static Rectangle ConstrainToScreenWorkingAreaBounds(Rectangle bounds)
		{
			return WindowsFormsUtils.ConstrainToBounds(Screen.GetWorkingArea(bounds), bounds);
		}

		// Token: 0x06004B40 RID: 19264 RVA: 0x00136698 File Offset: 0x00134898
		internal static Rectangle ConstrainToScreenBounds(Rectangle bounds)
		{
			return WindowsFormsUtils.ConstrainToBounds(Screen.FromRectangle(bounds).Bounds, bounds);
		}

		// Token: 0x06004B41 RID: 19265 RVA: 0x001366AC File Offset: 0x001348AC
		internal static Rectangle ConstrainToBounds(Rectangle constrainingBounds, Rectangle bounds)
		{
			if (!constrainingBounds.Contains(bounds))
			{
				bounds.Size = new Size(Math.Min(constrainingBounds.Width - 2, bounds.Width), Math.Min(constrainingBounds.Height - 2, bounds.Height));
				if (bounds.Right > constrainingBounds.Right)
				{
					bounds.X = constrainingBounds.Right - bounds.Width;
				}
				else if (bounds.Left < constrainingBounds.Left)
				{
					bounds.X = constrainingBounds.Left;
				}
				if (bounds.Bottom > constrainingBounds.Bottom)
				{
					bounds.Y = constrainingBounds.Bottom - 1 - bounds.Height;
				}
				else if (bounds.Top < constrainingBounds.Top)
				{
					bounds.Y = constrainingBounds.Top;
				}
			}
			return bounds;
		}

		// Token: 0x06004B42 RID: 19266 RVA: 0x0013678C File Offset: 0x0013498C
		internal static string EscapeTextWithAmpersands(string text)
		{
			if (text == null)
			{
				return null;
			}
			int i = text.IndexOf('&');
			if (i == -1)
			{
				return text;
			}
			StringBuilder stringBuilder = new StringBuilder(text.Substring(0, i));
			while (i < text.Length)
			{
				if (text[i] == '&')
				{
					stringBuilder.Append("&");
				}
				if (i < text.Length)
				{
					stringBuilder.Append(text[i]);
				}
				i++;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06004B43 RID: 19267 RVA: 0x00136800 File Offset: 0x00134A00
		internal static string GetControlInformation(IntPtr hwnd)
		{
			if (hwnd == IntPtr.Zero)
			{
				return "Handle is IntPtr.Zero";
			}
			return "";
		}

		// Token: 0x06004B44 RID: 19268 RVA: 0x00136827 File Offset: 0x00134A27
		internal static string AssertControlInformation(bool condition, Control control)
		{
			if (condition)
			{
				return string.Empty;
			}
			return WindowsFormsUtils.GetControlInformation(control.Handle);
		}

		// Token: 0x06004B45 RID: 19269 RVA: 0x00136840 File Offset: 0x00134A40
		internal static int GetCombinedHashCodes(params int[] args)
		{
			int num = -757577119;
			for (int i = 0; i < args.Length; i++)
			{
				num = (args[i] ^ num) * -1640531535;
			}
			return num;
		}

		// Token: 0x06004B46 RID: 19270 RVA: 0x00136870 File Offset: 0x00134A70
		public static char GetMnemonic(string text, bool bConvertToUpperCase)
		{
			char result = '\0';
			if (text != null)
			{
				int length = text.Length;
				for (int i = 0; i < length - 1; i++)
				{
					if (text[i] == '&')
					{
						if (text[i + 1] == '&')
						{
							i++;
						}
						else
						{
							if (bConvertToUpperCase)
							{
								result = char.ToUpper(text[i + 1], CultureInfo.CurrentCulture);
								break;
							}
							result = char.ToLower(text[i + 1], CultureInfo.CurrentCulture);
							break;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06004B47 RID: 19271 RVA: 0x001368E8 File Offset: 0x00134AE8
		public static HandleRef GetRootHWnd(HandleRef hwnd)
		{
			IntPtr ancestor = UnsafeNativeMethods.GetAncestor(new HandleRef(hwnd, hwnd.Handle), 2);
			return new HandleRef(hwnd.Wrapper, ancestor);
		}

		// Token: 0x06004B48 RID: 19272 RVA: 0x0013691B File Offset: 0x00134B1B
		public static HandleRef GetRootHWnd(Control control)
		{
			return WindowsFormsUtils.GetRootHWnd(new HandleRef(control, control.Handle));
		}

		// Token: 0x06004B49 RID: 19273 RVA: 0x00136930 File Offset: 0x00134B30
		public static string TextWithoutMnemonics(string text)
		{
			if (text == null)
			{
				return null;
			}
			int i = text.IndexOf('&');
			if (i == -1)
			{
				return text;
			}
			StringBuilder stringBuilder = new StringBuilder(text.Substring(0, i));
			while (i < text.Length)
			{
				if (text[i] == '&')
				{
					i++;
				}
				if (i < text.Length)
				{
					stringBuilder.Append(text[i]);
				}
				i++;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06004B4A RID: 19274 RVA: 0x0013699C File Offset: 0x00134B9C
		public static Point TranslatePoint(Point point, Control fromControl, Control toControl)
		{
			NativeMethods.POINT point2 = new NativeMethods.POINT(point.X, point.Y);
			UnsafeNativeMethods.MapWindowPoints(new HandleRef(fromControl, fromControl.Handle), new HandleRef(toControl, toControl.Handle), point2, 1);
			return new Point(point2.x, point2.y);
		}

		// Token: 0x06004B4B RID: 19275 RVA: 0x001369EE File Offset: 0x00134BEE
		public static bool SafeCompareStrings(string string1, string string2, bool ignoreCase)
		{
			return string1 != null && string2 != null && string1.Length == string2.Length && string.Compare(string1, string2, ignoreCase, CultureInfo.InvariantCulture) == 0;
		}

		// Token: 0x06004B4C RID: 19276 RVA: 0x00136A18 File Offset: 0x00134C18
		public static int RotateLeft(int value, int nBits)
		{
			nBits %= 32;
			return value << nBits | value >> 32 - nBits;
		}

		// Token: 0x06004B4D RID: 19277 RVA: 0x00136A30 File Offset: 0x00134C30
		public static string GetComponentName(IComponent component, string defaultNameValue)
		{
			string text = string.Empty;
			if (string.IsNullOrEmpty(defaultNameValue))
			{
				if (component.Site != null)
				{
					text = component.Site.Name;
				}
				if (text == null)
				{
					text = string.Empty;
				}
			}
			else
			{
				text = defaultNameValue;
			}
			return text;
		}

		// Token: 0x17001274 RID: 4724
		// (get) Token: 0x06004B4E RID: 19278 RVA: 0x00136A6D File Offset: 0x00134C6D
		internal static bool TargetsAtLeast_v4_5
		{
			get
			{
				return WindowsFormsUtils._targetsAtLeast_v4_5;
			}
		}

		// Token: 0x06004B4F RID: 19279 RVA: 0x00136A74 File Offset: 0x00134C74
		[SecuritySafeCritical]
		[ReflectionPermission(SecurityAction.Assert, Unrestricted = true)]
		private static bool RunningOnCheck(string propertyName)
		{
			Type type;
			try
			{
				type = typeof(object).GetTypeInfo().Assembly.GetType("System.Runtime.Versioning.BinaryCompatibility", false);
			}
			catch (TypeLoadException)
			{
				return false;
			}
			if (type == null)
			{
				return false;
			}
			PropertyInfo property = type.GetProperty(propertyName, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			return !(property == null) && (bool)property.GetValue(null);
		}

		// Token: 0x04002781 RID: 10113
		public static readonly Size UninitializedSize = new Size(-7199369, -5999471);

		// Token: 0x04002782 RID: 10114
		private static bool _targetsAtLeast_v4_5 = WindowsFormsUtils.RunningOnCheck("TargetsAtLeast_Desktop_V4_5");

		// Token: 0x04002783 RID: 10115
		public static readonly ContentAlignment AnyRightAlign = (ContentAlignment)1092;

		// Token: 0x04002784 RID: 10116
		public static readonly ContentAlignment AnyLeftAlign = (ContentAlignment)273;

		// Token: 0x04002785 RID: 10117
		public static readonly ContentAlignment AnyTopAlign = (ContentAlignment)7;

		// Token: 0x04002786 RID: 10118
		public static readonly ContentAlignment AnyBottomAlign = (ContentAlignment)1792;

		// Token: 0x04002787 RID: 10119
		public static readonly ContentAlignment AnyMiddleAlign = (ContentAlignment)112;

		// Token: 0x04002788 RID: 10120
		public static readonly ContentAlignment AnyCenterAlign = (ContentAlignment)546;

		// Token: 0x02000802 RID: 2050
		public static class EnumValidator
		{
			// Token: 0x06006E4B RID: 28235 RVA: 0x00194038 File Offset: 0x00192238
			public static bool IsValidContentAlignment(ContentAlignment contentAlign)
			{
				if (ClientUtils.GetBitCount((uint)contentAlign) != 1)
				{
					return false;
				}
				int num = 1911;
				return (num & (int)contentAlign) != 0;
			}

			// Token: 0x06006E4C RID: 28236 RVA: 0x0019405C File Offset: 0x0019225C
			public static bool IsEnumWithinShiftedRange(Enum enumValue, int numBitsToShift, int minValAfterShift, int maxValAfterShift)
			{
				int num = Convert.ToInt32(enumValue, CultureInfo.InvariantCulture);
				int num2 = num >> numBitsToShift;
				return num2 << numBitsToShift == num && num2 >= minValAfterShift && num2 <= maxValAfterShift;
			}

			// Token: 0x06006E4D RID: 28237 RVA: 0x00194094 File Offset: 0x00192294
			public static bool IsValidTextImageRelation(TextImageRelation relation)
			{
				return ClientUtils.IsEnumValid(relation, (int)relation, 0, 8, 1);
			}

			// Token: 0x06006E4E RID: 28238 RVA: 0x001940A5 File Offset: 0x001922A5
			public static bool IsValidArrowDirection(ArrowDirection direction)
			{
				return direction <= ArrowDirection.Up || direction - ArrowDirection.Right <= 1;
			}
		}

		// Token: 0x02000803 RID: 2051
		public class ArraySubsetEnumerator : IEnumerator
		{
			// Token: 0x06006E4F RID: 28239 RVA: 0x001940B5 File Offset: 0x001922B5
			public ArraySubsetEnumerator(object[] array, int count)
			{
				this.array = array;
				this.total = count;
				this.current = -1;
			}

			// Token: 0x06006E50 RID: 28240 RVA: 0x001940D2 File Offset: 0x001922D2
			public bool MoveNext()
			{
				if (this.current < this.total - 1)
				{
					this.current++;
					return true;
				}
				return false;
			}

			// Token: 0x06006E51 RID: 28241 RVA: 0x001940F5 File Offset: 0x001922F5
			public void Reset()
			{
				this.current = -1;
			}

			// Token: 0x170017D7 RID: 6103
			// (get) Token: 0x06006E52 RID: 28242 RVA: 0x001940FE File Offset: 0x001922FE
			public object Current
			{
				get
				{
					if (this.current == -1)
					{
						return null;
					}
					return this.array[this.current];
				}
			}

			// Token: 0x0400423B RID: 16955
			private object[] array;

			// Token: 0x0400423C RID: 16956
			private int total;

			// Token: 0x0400423D RID: 16957
			private int current;
		}

		// Token: 0x02000804 RID: 2052
		internal class ReadOnlyControlCollection : Control.ControlCollection
		{
			// Token: 0x06006E53 RID: 28243 RVA: 0x00194118 File Offset: 0x00192318
			public ReadOnlyControlCollection(Control owner, bool isReadOnly) : base(owner)
			{
				this._isReadOnly = isReadOnly;
			}

			// Token: 0x06006E54 RID: 28244 RVA: 0x00194128 File Offset: 0x00192328
			public override void Add(Control value)
			{
				if (this.IsReadOnly)
				{
					throw new NotSupportedException(SR.GetString("ReadonlyControlsCollection"));
				}
				this.AddInternal(value);
			}

			// Token: 0x06006E55 RID: 28245 RVA: 0x00194149 File Offset: 0x00192349
			internal virtual void AddInternal(Control value)
			{
				base.Add(value);
			}

			// Token: 0x06006E56 RID: 28246 RVA: 0x00194152 File Offset: 0x00192352
			public override void Clear()
			{
				if (this.IsReadOnly)
				{
					throw new NotSupportedException(SR.GetString("ReadonlyControlsCollection"));
				}
				base.Clear();
			}

			// Token: 0x06006E57 RID: 28247 RVA: 0x001747AA File Offset: 0x001729AA
			internal virtual void RemoveInternal(Control value)
			{
				base.Remove(value);
			}

			// Token: 0x06006E58 RID: 28248 RVA: 0x00194172 File Offset: 0x00192372
			public override void RemoveByKey(string key)
			{
				if (this.IsReadOnly)
				{
					throw new NotSupportedException(SR.GetString("ReadonlyControlsCollection"));
				}
				base.RemoveByKey(key);
			}

			// Token: 0x170017D8 RID: 6104
			// (get) Token: 0x06006E59 RID: 28249 RVA: 0x00194193 File Offset: 0x00192393
			public override bool IsReadOnly
			{
				get
				{
					return this._isReadOnly;
				}
			}

			// Token: 0x0400423E RID: 16958
			private readonly bool _isReadOnly;
		}

		// Token: 0x02000805 RID: 2053
		internal class TypedControlCollection : WindowsFormsUtils.ReadOnlyControlCollection
		{
			// Token: 0x06006E5A RID: 28250 RVA: 0x0019419B File Offset: 0x0019239B
			public TypedControlCollection(Control owner, Type typeOfControl, bool isReadOnly) : base(owner, isReadOnly)
			{
				this.typeOfControl = typeOfControl;
				this.ownerControl = owner;
			}

			// Token: 0x06006E5B RID: 28251 RVA: 0x001941B3 File Offset: 0x001923B3
			public TypedControlCollection(Control owner, Type typeOfControl) : base(owner, false)
			{
				this.typeOfControl = typeOfControl;
				this.ownerControl = owner;
			}

			// Token: 0x06006E5C RID: 28252 RVA: 0x001941CC File Offset: 0x001923CC
			public override void Add(Control value)
			{
				Control.CheckParentingCycle(this.ownerControl, value);
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (this.IsReadOnly)
				{
					throw new NotSupportedException(SR.GetString("ReadonlyControlsCollection"));
				}
				if (!this.typeOfControl.IsAssignableFrom(value.GetType()))
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("TypedControlCollectionShouldBeOfType", new object[]
					{
						this.typeOfControl.Name
					}), new object[0]), value.GetType().Name);
				}
				base.Add(value);
			}

			// Token: 0x0400423F RID: 16959
			private Type typeOfControl;

			// Token: 0x04004240 RID: 16960
			private Control ownerControl;
		}

		// Token: 0x02000806 RID: 2054
		internal struct DCMapping : IDisposable
		{
			// Token: 0x06006E5D RID: 28253 RVA: 0x00194264 File Offset: 0x00192464
			public DCMapping(HandleRef hDC, Rectangle bounds)
			{
				if (hDC.Handle == IntPtr.Zero)
				{
					throw new ArgumentNullException("hDC");
				}
				NativeMethods.POINT point = new NativeMethods.POINT();
				HandleRef handleRef = NativeMethods.NullHandleRef;
				this.translatedBounds = bounds;
				this.graphics = null;
				this.dc = DeviceContext.FromHdc(hDC.Handle);
				this.dc.SaveHdc();
				bool flag = SafeNativeMethods.GetViewportOrgEx(hDC, point);
				HandleRef handleRef2 = new HandleRef(null, SafeNativeMethods.CreateRectRgn(point.x + bounds.Left, point.y + bounds.Top, point.x + bounds.Right, point.y + bounds.Bottom));
				try
				{
					handleRef = new HandleRef(this, SafeNativeMethods.CreateRectRgn(0, 0, 0, 0));
					int clipRgn = SafeNativeMethods.GetClipRgn(hDC, handleRef);
					NativeMethods.POINT point2 = new NativeMethods.POINT();
					flag = SafeNativeMethods.SetViewportOrgEx(hDC, point.x + bounds.Left, point.y + bounds.Top, point2);
					if (clipRgn != 0)
					{
						NativeMethods.RECT rect = default(NativeMethods.RECT);
						NativeMethods.RegionFlags rgnBox = (NativeMethods.RegionFlags)SafeNativeMethods.GetRgnBox(handleRef, ref rect);
						if (rgnBox == NativeMethods.RegionFlags.SIMPLEREGION)
						{
							NativeMethods.RegionFlags regionFlags = (NativeMethods.RegionFlags)SafeNativeMethods.CombineRgn(handleRef2, handleRef2, handleRef, 1);
						}
					}
					else
					{
						SafeNativeMethods.DeleteObject(handleRef);
						handleRef = new HandleRef(null, IntPtr.Zero);
					}
					NativeMethods.RegionFlags regionFlags2 = (NativeMethods.RegionFlags)SafeNativeMethods.SelectClipRgn(hDC, handleRef2);
				}
				catch (Exception ex)
				{
					if (ClientUtils.IsSecurityOrCriticalException(ex))
					{
						throw;
					}
					this.dc.RestoreHdc();
					this.dc.Dispose();
				}
				finally
				{
					flag = SafeNativeMethods.DeleteObject(handleRef2);
					if (handleRef.Handle != IntPtr.Zero)
					{
						flag = SafeNativeMethods.DeleteObject(handleRef);
					}
				}
			}

			// Token: 0x06006E5E RID: 28254 RVA: 0x00194414 File Offset: 0x00192614
			public void Dispose()
			{
				if (this.graphics != null)
				{
					this.graphics.Dispose();
					this.graphics = null;
				}
				if (this.dc != null)
				{
					this.dc.RestoreHdc();
					this.dc.Dispose();
					this.dc = null;
				}
			}

			// Token: 0x170017D9 RID: 6105
			// (get) Token: 0x06006E5F RID: 28255 RVA: 0x00194460 File Offset: 0x00192660
			public Graphics Graphics
			{
				get
				{
					if (this.graphics == null)
					{
						this.graphics = Graphics.FromHdcInternal(this.dc.Hdc);
						this.graphics.SetClip(new Rectangle(Point.Empty, this.translatedBounds.Size));
					}
					return this.graphics;
				}
			}

			// Token: 0x04004241 RID: 16961
			private DeviceContext dc;

			// Token: 0x04004242 RID: 16962
			private Graphics graphics;

			// Token: 0x04004243 RID: 16963
			private Rectangle translatedBounds;
		}
	}
}
