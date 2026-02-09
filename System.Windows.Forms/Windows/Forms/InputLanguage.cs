using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using Microsoft.Win32;

namespace System.Windows.Forms
{
	// Token: 0x0200028E RID: 654
	public sealed class InputLanguage
	{
		// Token: 0x060026C6 RID: 9926 RVA: 0x000B732A File Offset: 0x000B552A
		internal InputLanguage(IntPtr handle)
		{
			this.handle = handle;
		}

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x060026C7 RID: 9927 RVA: 0x000B7339 File Offset: 0x000B5539
		public CultureInfo Culture
		{
			get
			{
				return new CultureInfo((int)((long)this.handle) & 65535);
			}
		}

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x060026C8 RID: 9928 RVA: 0x000B7352 File Offset: 0x000B5552
		// (set) Token: 0x060026C9 RID: 9929 RVA: 0x000B7368 File Offset: 0x000B5568
		public static InputLanguage CurrentInputLanguage
		{
			get
			{
				Application.OleRequired();
				return new InputLanguage(SafeNativeMethods.GetKeyboardLayout(0));
			}
			set
			{
				IntSecurity.AffectThreadBehavior.Demand();
				Application.OleRequired();
				if (value == null)
				{
					value = InputLanguage.DefaultInputLanguage;
				}
				IntPtr value2 = SafeNativeMethods.ActivateKeyboardLayout(new HandleRef(value, value.handle), 0);
				if (value2 == IntPtr.Zero)
				{
					throw new ArgumentException(SR.GetString("ErrorBadInputLanguage"), "value");
				}
			}
		}

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x060026CA RID: 9930 RVA: 0x000B73C4 File Offset: 0x000B55C4
		public static InputLanguage DefaultInputLanguage
		{
			get
			{
				IntPtr[] array = new IntPtr[1];
				UnsafeNativeMethods.SystemParametersInfo(89, 0, array, 0);
				return new InputLanguage(array[0]);
			}
		}

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x060026CB RID: 9931 RVA: 0x000B73EB File Offset: 0x000B55EB
		public IntPtr Handle
		{
			get
			{
				return this.handle;
			}
		}

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x060026CC RID: 9932 RVA: 0x000B73F4 File Offset: 0x000B55F4
		public static InputLanguageCollection InstalledInputLanguages
		{
			get
			{
				int keyboardLayoutList = SafeNativeMethods.GetKeyboardLayoutList(0, null);
				IntPtr[] array = new IntPtr[keyboardLayoutList];
				SafeNativeMethods.GetKeyboardLayoutList(keyboardLayoutList, array);
				InputLanguage[] array2 = new InputLanguage[keyboardLayoutList];
				for (int i = 0; i < keyboardLayoutList; i++)
				{
					array2[i] = new InputLanguage(array[i]);
				}
				return new InputLanguageCollection(array2);
			}
		}

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x060026CD RID: 9933 RVA: 0x000B743C File Offset: 0x000B563C
		public string LayoutName
		{
			get
			{
				string text = null;
				IntPtr intPtr = this.handle;
				int num = (int)((long)intPtr) & 65535;
				int num2 = (int)((long)intPtr) >> 16 & 4095;
				new RegistryPermission(PermissionState.Unrestricted).Assert();
				try
				{
					if (num2 == num || num2 == 0)
					{
						string text2 = Convert.ToString(num, 16);
						text2 = InputLanguage.PadWithZeroes(text2, 8);
						RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Keyboard Layouts\\" + text2);
						text = InputLanguage.GetLocalizedKeyboardLayoutName(registryKey.GetValue("Layout Display Name") as string);
						if (text == null)
						{
							text = (string)registryKey.GetValue("Layout Text");
						}
						registryKey.Close();
					}
					else
					{
						RegistryKey registryKey2 = Registry.CurrentUser.OpenSubKey("Keyboard Layout\\Substitutes");
						string[] array = null;
						if (registryKey2 != null)
						{
							array = registryKey2.GetValueNames();
							foreach (string text3 in array)
							{
								int num3 = Convert.ToInt32(text3, 16);
								if (num3 == (int)((long)intPtr) || (num3 & 268435455) == ((int)((long)intPtr) & 268435455) || (num3 & 65535) == num)
								{
									intPtr = (IntPtr)Convert.ToInt32((string)registryKey2.GetValue(text3), 16);
									num = ((int)((long)intPtr) & 65535);
									num2 = ((int)((long)intPtr) >> 16 & 4095);
									break;
								}
							}
							registryKey2.Close();
						}
						RegistryKey registryKey3 = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Keyboard Layouts");
						if (registryKey3 != null)
						{
							array = registryKey3.GetSubKeyNames();
							foreach (string text4 in array)
							{
								if (intPtr == (IntPtr)Convert.ToInt32(text4, 16))
								{
									RegistryKey registryKey4 = registryKey3.OpenSubKey(text4);
									text = InputLanguage.GetLocalizedKeyboardLayoutName(registryKey4.GetValue("Layout Display Name") as string);
									if (text == null)
									{
										text = (string)registryKey4.GetValue("Layout Text");
									}
									registryKey4.Close();
									break;
								}
							}
						}
						if (text == null)
						{
							foreach (string text5 in array)
							{
								if (num == (65535 & Convert.ToInt32(text5.Substring(4, 4), 16)))
								{
									RegistryKey registryKey5 = registryKey3.OpenSubKey(text5);
									string text6 = (string)registryKey5.GetValue("Layout Id");
									if (text6 != null)
									{
										int num4 = Convert.ToInt32(text6, 16);
										if (num4 == num2)
										{
											text = InputLanguage.GetLocalizedKeyboardLayoutName(registryKey5.GetValue("Layout Display Name") as string);
											if (text == null)
											{
												text = (string)registryKey5.GetValue("Layout Text");
											}
										}
									}
									registryKey5.Close();
									if (text != null)
									{
										break;
									}
								}
							}
						}
						registryKey3.Close();
					}
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				if (text == null)
				{
					text = SR.GetString("UnknownInputLanguageLayout");
				}
				return text;
			}
		}

		// Token: 0x060026CE RID: 9934 RVA: 0x000B7724 File Offset: 0x000B5924
		private static string GetLocalizedKeyboardLayoutName(string layoutDisplayName)
		{
			if (layoutDisplayName != null && Environment.OSVersion.Version.Major >= 5)
			{
				StringBuilder stringBuilder = new StringBuilder(512);
				if (UnsafeNativeMethods.SHLoadIndirectString(layoutDisplayName, stringBuilder, (uint)stringBuilder.Capacity, IntPtr.Zero) == 0U)
				{
					return stringBuilder.ToString();
				}
			}
			return null;
		}

		// Token: 0x060026CF RID: 9935 RVA: 0x000B776F File Offset: 0x000B596F
		internal static InputLanguageChangedEventArgs CreateInputLanguageChangedEventArgs(Message m)
		{
			return new InputLanguageChangedEventArgs(new InputLanguage(m.LParam), (byte)((long)m.WParam));
		}

		// Token: 0x060026D0 RID: 9936 RVA: 0x000B7790 File Offset: 0x000B5990
		internal static InputLanguageChangingEventArgs CreateInputLanguageChangingEventArgs(Message m)
		{
			InputLanguage inputLanguage = new InputLanguage(m.LParam);
			bool sysCharSet = !(m.WParam == IntPtr.Zero);
			return new InputLanguageChangingEventArgs(inputLanguage, sysCharSet);
		}

		// Token: 0x060026D1 RID: 9937 RVA: 0x000B77C6 File Offset: 0x000B59C6
		public override bool Equals(object value)
		{
			return value is InputLanguage && this.handle == ((InputLanguage)value).handle;
		}

		// Token: 0x060026D2 RID: 9938 RVA: 0x000B77E8 File Offset: 0x000B59E8
		public static InputLanguage FromCulture(CultureInfo culture)
		{
			int keyboardLayoutId = culture.KeyboardLayoutId;
			foreach (object obj in InputLanguage.InstalledInputLanguages)
			{
				InputLanguage inputLanguage = (InputLanguage)obj;
				if (((int)((long)inputLanguage.handle) & 65535) == keyboardLayoutId)
				{
					return inputLanguage;
				}
			}
			return null;
		}

		// Token: 0x060026D3 RID: 9939 RVA: 0x000B7860 File Offset: 0x000B5A60
		public override int GetHashCode()
		{
			return (int)((long)this.handle);
		}

		// Token: 0x060026D4 RID: 9940 RVA: 0x000B786E File Offset: 0x000B5A6E
		private static string PadWithZeroes(string input, int length)
		{
			return "0000000000000000".Substring(0, length - input.Length) + input;
		}

		// Token: 0x04001068 RID: 4200
		private readonly IntPtr handle;
	}
}
