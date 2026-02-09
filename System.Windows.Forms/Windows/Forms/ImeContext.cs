using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x0200015A RID: 346
	public static class ImeContext
	{
		// Token: 0x06000FAA RID: 4010 RVA: 0x00034A04 File Offset: 0x00032C04
		public static void Disable(IntPtr handle)
		{
			if (ImeModeConversion.InputLanguageTable != ImeModeConversion.UnsupportedTable)
			{
				if (ImeContext.IsOpen(handle))
				{
					ImeContext.SetOpenStatus(false, handle);
				}
				IntPtr value = UnsafeNativeMethods.ImmAssociateContext(new HandleRef(null, handle), NativeMethods.NullHandleRef);
				if (value != IntPtr.Zero)
				{
					ImeContext.originalImeContext = value;
				}
			}
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x00034A54 File Offset: 0x00032C54
		public static void Enable(IntPtr handle)
		{
			if (ImeModeConversion.InputLanguageTable != ImeModeConversion.UnsupportedTable)
			{
				IntPtr intPtr = UnsafeNativeMethods.ImmGetContext(new HandleRef(null, handle));
				if (intPtr == IntPtr.Zero)
				{
					if (ImeContext.originalImeContext == IntPtr.Zero)
					{
						intPtr = UnsafeNativeMethods.ImmCreateContext();
						if (intPtr != IntPtr.Zero)
						{
							UnsafeNativeMethods.ImmAssociateContext(new HandleRef(null, handle), new HandleRef(null, intPtr));
						}
					}
					else
					{
						UnsafeNativeMethods.ImmAssociateContext(new HandleRef(null, handle), new HandleRef(null, ImeContext.originalImeContext));
					}
				}
				else
				{
					UnsafeNativeMethods.ImmReleaseContext(new HandleRef(null, handle), new HandleRef(null, intPtr));
				}
				if (!ImeContext.IsOpen(handle))
				{
					ImeContext.SetOpenStatus(true, handle);
				}
			}
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x00034B04 File Offset: 0x00032D04
		public static ImeMode GetImeMode(IntPtr handle)
		{
			IntPtr intPtr = IntPtr.Zero;
			ImeMode[] inputLanguageTable = ImeModeConversion.InputLanguageTable;
			ImeMode result;
			if (inputLanguageTable == ImeModeConversion.UnsupportedTable)
			{
				result = ImeMode.Inherit;
			}
			else
			{
				intPtr = UnsafeNativeMethods.ImmGetContext(new HandleRef(null, handle));
				if (intPtr == IntPtr.Zero)
				{
					result = ImeMode.Disable;
				}
				else if (!ImeContext.IsOpen(handle))
				{
					result = inputLanguageTable[3];
				}
				else
				{
					int num = 0;
					int num2 = 0;
					UnsafeNativeMethods.ImmGetConversionStatus(new HandleRef(null, intPtr), ref num, ref num2);
					if ((num & 1) != 0)
					{
						if ((num & 2) != 0)
						{
							result = (((num & 8) != 0) ? inputLanguageTable[6] : inputLanguageTable[7]);
						}
						else
						{
							result = (((num & 8) != 0) ? inputLanguageTable[4] : inputLanguageTable[5]);
						}
					}
					else
					{
						result = (((num & 8) != 0) ? inputLanguageTable[8] : inputLanguageTable[9]);
					}
				}
			}
			if (intPtr != IntPtr.Zero)
			{
				UnsafeNativeMethods.ImmReleaseContext(new HandleRef(null, handle), new HandleRef(null, intPtr));
			}
			return result;
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x0000704A File Offset: 0x0000524A
		[Conditional("DEBUG")]
		internal static void TraceImeStatus(Control ctl)
		{
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x0000704A File Offset: 0x0000524A
		[Conditional("DEBUG")]
		private static void TraceImeStatus(IntPtr handle)
		{
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x00034BC8 File Offset: 0x00032DC8
		public static bool IsOpen(IntPtr handle)
		{
			IntPtr intPtr = UnsafeNativeMethods.ImmGetContext(new HandleRef(null, handle));
			bool result = false;
			if (intPtr != IntPtr.Zero)
			{
				result = UnsafeNativeMethods.ImmGetOpenStatus(new HandleRef(null, intPtr));
				UnsafeNativeMethods.ImmReleaseContext(new HandleRef(null, handle), new HandleRef(null, intPtr));
			}
			return result;
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x00034C14 File Offset: 0x00032E14
		public static void SetImeStatus(ImeMode imeMode, IntPtr handle)
		{
			if (imeMode != ImeMode.Inherit && imeMode != ImeMode.NoControl)
			{
				ImeMode[] inputLanguageTable = ImeModeConversion.InputLanguageTable;
				if (inputLanguageTable != ImeModeConversion.UnsupportedTable)
				{
					int num = 0;
					int sentence = 0;
					if (imeMode == ImeMode.Disable)
					{
						ImeContext.Disable(handle);
					}
					else
					{
						ImeContext.Enable(handle);
					}
					switch (imeMode)
					{
					case ImeMode.NoControl:
					case ImeMode.Disable:
						return;
					case ImeMode.On:
						imeMode = ImeMode.Hiragana;
						goto IL_78;
					case ImeMode.Off:
						if (inputLanguageTable != ImeModeConversion.JapaneseTable)
						{
							imeMode = ImeMode.Alpha;
							goto IL_78;
						}
						break;
					default:
						if (imeMode != ImeMode.Close)
						{
							goto IL_78;
						}
						break;
					}
					if (inputLanguageTable != ImeModeConversion.KoreanTable)
					{
						ImeContext.SetOpenStatus(false, handle);
						return;
					}
					imeMode = ImeMode.Alpha;
					IL_78:
					if (ImeModeConversion.ImeModeConversionBits.ContainsKey(imeMode))
					{
						ImeModeConversion imeModeConversion = ImeModeConversion.ImeModeConversionBits[imeMode];
						IntPtr handle2 = UnsafeNativeMethods.ImmGetContext(new HandleRef(null, handle));
						UnsafeNativeMethods.ImmGetConversionStatus(new HandleRef(null, handle2), ref num, ref sentence);
						num |= imeModeConversion.setBits;
						num &= ~imeModeConversion.clearBits;
						bool flag = UnsafeNativeMethods.ImmSetConversionStatus(new HandleRef(null, handle2), num, sentence);
						UnsafeNativeMethods.ImmReleaseContext(new HandleRef(null, handle), new HandleRef(null, handle2));
					}
				}
			}
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x00034D0C File Offset: 0x00032F0C
		public static void SetOpenStatus(bool open, IntPtr handle)
		{
			if (ImeModeConversion.InputLanguageTable != ImeModeConversion.UnsupportedTable)
			{
				IntPtr intPtr = UnsafeNativeMethods.ImmGetContext(new HandleRef(null, handle));
				if (intPtr != IntPtr.Zero)
				{
					bool flag = UnsafeNativeMethods.ImmSetOpenStatus(new HandleRef(null, intPtr), open);
					if (flag)
					{
						flag = UnsafeNativeMethods.ImmReleaseContext(new HandleRef(null, handle), new HandleRef(null, intPtr));
					}
				}
			}
		}

		// Token: 0x04000841 RID: 2113
		private static IntPtr originalImeContext;
	}
}
