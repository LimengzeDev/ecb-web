using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x020002E9 RID: 745
	public class MessageBox
	{
		// Token: 0x06002CFC RID: 11516 RVA: 0x000027DB File Offset: 0x000009DB
		private MessageBox()
		{
		}

		// Token: 0x06002CFD RID: 11517 RVA: 0x000D1168 File Offset: 0x000CF368
		private static DialogResult Win32ToDialogResult(int value)
		{
			switch (value)
			{
			case 1:
				return DialogResult.OK;
			case 2:
				return DialogResult.Cancel;
			case 3:
				return DialogResult.Abort;
			case 4:
				return DialogResult.Retry;
			case 5:
				return DialogResult.Ignore;
			case 6:
				return DialogResult.Yes;
			case 7:
				return DialogResult.No;
			default:
				return DialogResult.No;
			}
		}

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x06002CFE RID: 11518 RVA: 0x000D119F File Offset: 0x000CF39F
		internal static HelpInfo HelpInfo
		{
			get
			{
				if (MessageBox.helpInfoTable != null && MessageBox.helpInfoTable.Length != 0)
				{
					return MessageBox.helpInfoTable[MessageBox.helpInfoTable.Length - 1];
				}
				return null;
			}
		}

		// Token: 0x06002CFF RID: 11519 RVA: 0x000D11C4 File Offset: 0x000CF3C4
		private static void PopHelpInfo()
		{
			if (MessageBox.helpInfoTable != null)
			{
				if (MessageBox.helpInfoTable.Length == 1)
				{
					MessageBox.helpInfoTable = null;
					return;
				}
				int num = MessageBox.helpInfoTable.Length - 1;
				HelpInfo[] destinationArray = new HelpInfo[num];
				Array.Copy(MessageBox.helpInfoTable, destinationArray, num);
				MessageBox.helpInfoTable = destinationArray;
			}
		}

		// Token: 0x06002D00 RID: 11520 RVA: 0x000D120C File Offset: 0x000CF40C
		private static void PushHelpInfo(HelpInfo hpi)
		{
			int num = 0;
			HelpInfo[] array;
			if (MessageBox.helpInfoTable == null)
			{
				array = new HelpInfo[num + 1];
			}
			else
			{
				num = MessageBox.helpInfoTable.Length;
				array = new HelpInfo[num + 1];
				Array.Copy(MessageBox.helpInfoTable, array, num);
			}
			array[num] = hpi;
			MessageBox.helpInfoTable = array;
		}

		// Token: 0x06002D01 RID: 11521 RVA: 0x000D1254 File Offset: 0x000CF454
		public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options, bool displayHelpButton)
		{
			return MessageBox.ShowCore(null, text, caption, buttons, icon, defaultButton, options, displayHelpButton);
		}

		// Token: 0x06002D02 RID: 11522 RVA: 0x000D1268 File Offset: 0x000CF468
		public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options, string helpFilePath)
		{
			HelpInfo hpi = new HelpInfo(helpFilePath);
			return MessageBox.ShowCore(null, text, caption, buttons, icon, defaultButton, options, hpi);
		}

		// Token: 0x06002D03 RID: 11523 RVA: 0x000D128C File Offset: 0x000CF48C
		public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options, string helpFilePath)
		{
			HelpInfo hpi = new HelpInfo(helpFilePath);
			return MessageBox.ShowCore(owner, text, caption, buttons, icon, defaultButton, options, hpi);
		}

		// Token: 0x06002D04 RID: 11524 RVA: 0x000D12B4 File Offset: 0x000CF4B4
		public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options, string helpFilePath, string keyword)
		{
			HelpInfo hpi = new HelpInfo(helpFilePath, keyword);
			return MessageBox.ShowCore(null, text, caption, buttons, icon, defaultButton, options, hpi);
		}

		// Token: 0x06002D05 RID: 11525 RVA: 0x000D12DC File Offset: 0x000CF4DC
		public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options, string helpFilePath, string keyword)
		{
			HelpInfo hpi = new HelpInfo(helpFilePath, keyword);
			return MessageBox.ShowCore(owner, text, caption, buttons, icon, defaultButton, options, hpi);
		}

		// Token: 0x06002D06 RID: 11526 RVA: 0x000D1304 File Offset: 0x000CF504
		public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options, string helpFilePath, HelpNavigator navigator)
		{
			HelpInfo hpi = new HelpInfo(helpFilePath, navigator);
			return MessageBox.ShowCore(null, text, caption, buttons, icon, defaultButton, options, hpi);
		}

		// Token: 0x06002D07 RID: 11527 RVA: 0x000D132C File Offset: 0x000CF52C
		public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options, string helpFilePath, HelpNavigator navigator)
		{
			HelpInfo hpi = new HelpInfo(helpFilePath, navigator);
			return MessageBox.ShowCore(owner, text, caption, buttons, icon, defaultButton, options, hpi);
		}

		// Token: 0x06002D08 RID: 11528 RVA: 0x000D1354 File Offset: 0x000CF554
		public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options, string helpFilePath, HelpNavigator navigator, object param)
		{
			HelpInfo hpi = new HelpInfo(helpFilePath, navigator, param);
			return MessageBox.ShowCore(null, text, caption, buttons, icon, defaultButton, options, hpi);
		}

		// Token: 0x06002D09 RID: 11529 RVA: 0x000D137C File Offset: 0x000CF57C
		public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options, string helpFilePath, HelpNavigator navigator, object param)
		{
			HelpInfo hpi = new HelpInfo(helpFilePath, navigator, param);
			return MessageBox.ShowCore(owner, text, caption, buttons, icon, defaultButton, options, hpi);
		}

		// Token: 0x06002D0A RID: 11530 RVA: 0x000D13A5 File Offset: 0x000CF5A5
		public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options)
		{
			return MessageBox.ShowCore(null, text, caption, buttons, icon, defaultButton, options, false);
		}

		// Token: 0x06002D0B RID: 11531 RVA: 0x000D13B6 File Offset: 0x000CF5B6
		public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton)
		{
			return MessageBox.ShowCore(null, text, caption, buttons, icon, defaultButton, (MessageBoxOptions)0, false);
		}

		// Token: 0x06002D0C RID: 11532 RVA: 0x000D13C6 File Offset: 0x000CF5C6
		public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
		{
			return MessageBox.ShowCore(null, text, caption, buttons, icon, MessageBoxDefaultButton.Button1, (MessageBoxOptions)0, false);
		}

		// Token: 0x06002D0D RID: 11533 RVA: 0x000D13D5 File Offset: 0x000CF5D5
		public static DialogResult Show(string text, string caption, MessageBoxButtons buttons)
		{
			return MessageBox.ShowCore(null, text, caption, buttons, MessageBoxIcon.None, MessageBoxDefaultButton.Button1, (MessageBoxOptions)0, false);
		}

		// Token: 0x06002D0E RID: 11534 RVA: 0x000D13E4 File Offset: 0x000CF5E4
		public static DialogResult Show(string text, string caption)
		{
			return MessageBox.ShowCore(null, text, caption, MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1, (MessageBoxOptions)0, false);
		}

		// Token: 0x06002D0F RID: 11535 RVA: 0x000D13F3 File Offset: 0x000CF5F3
		public static DialogResult Show(string text)
		{
			return MessageBox.ShowCore(null, text, string.Empty, MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1, (MessageBoxOptions)0, false);
		}

		// Token: 0x06002D10 RID: 11536 RVA: 0x000D1406 File Offset: 0x000CF606
		public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options)
		{
			return MessageBox.ShowCore(owner, text, caption, buttons, icon, defaultButton, options, false);
		}

		// Token: 0x06002D11 RID: 11537 RVA: 0x000D1418 File Offset: 0x000CF618
		public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton)
		{
			return MessageBox.ShowCore(owner, text, caption, buttons, icon, defaultButton, (MessageBoxOptions)0, false);
		}

		// Token: 0x06002D12 RID: 11538 RVA: 0x000D1429 File Offset: 0x000CF629
		public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
		{
			return MessageBox.ShowCore(owner, text, caption, buttons, icon, MessageBoxDefaultButton.Button1, (MessageBoxOptions)0, false);
		}

		// Token: 0x06002D13 RID: 11539 RVA: 0x000D1439 File Offset: 0x000CF639
		public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons)
		{
			return MessageBox.ShowCore(owner, text, caption, buttons, MessageBoxIcon.None, MessageBoxDefaultButton.Button1, (MessageBoxOptions)0, false);
		}

		// Token: 0x06002D14 RID: 11540 RVA: 0x000D1448 File Offset: 0x000CF648
		public static DialogResult Show(IWin32Window owner, string text, string caption)
		{
			return MessageBox.ShowCore(owner, text, caption, MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1, (MessageBoxOptions)0, false);
		}

		// Token: 0x06002D15 RID: 11541 RVA: 0x000D1457 File Offset: 0x000CF657
		public static DialogResult Show(IWin32Window owner, string text)
		{
			return MessageBox.ShowCore(owner, text, string.Empty, MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1, (MessageBoxOptions)0, false);
		}

		// Token: 0x06002D16 RID: 11542 RVA: 0x000D146C File Offset: 0x000CF66C
		private static DialogResult ShowCore(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options, HelpInfo hpi)
		{
			DialogResult result = DialogResult.None;
			try
			{
				MessageBox.PushHelpInfo(hpi);
				result = MessageBox.ShowCore(owner, text, caption, buttons, icon, defaultButton, options, true);
			}
			finally
			{
				MessageBox.PopHelpInfo();
			}
			return result;
		}

		// Token: 0x06002D17 RID: 11543 RVA: 0x000D14AC File Offset: 0x000CF6AC
		private static DialogResult ShowCore(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options, bool showHelp)
		{
			if (!ClientUtils.IsEnumValid(buttons, (int)buttons, 0, 5))
			{
				throw new InvalidEnumArgumentException("buttons", (int)buttons, typeof(MessageBoxButtons));
			}
			if (!WindowsFormsUtils.EnumValidator.IsEnumWithinShiftedRange(icon, 4, 0, 4))
			{
				throw new InvalidEnumArgumentException("icon", (int)icon, typeof(MessageBoxIcon));
			}
			if (!WindowsFormsUtils.EnumValidator.IsEnumWithinShiftedRange(defaultButton, 8, 0, 2))
			{
				throw new InvalidEnumArgumentException("defaultButton", (int)defaultButton, typeof(DialogResult));
			}
			if (!SystemInformation.UserInteractive && (options & (MessageBoxOptions.ServiceNotification | MessageBoxOptions.DefaultDesktopOnly)) == (MessageBoxOptions)0)
			{
				throw new InvalidOperationException(SR.GetString("CantShowModalOnNonInteractive"));
			}
			if (owner != null && (options & (MessageBoxOptions.ServiceNotification | MessageBoxOptions.DefaultDesktopOnly)) != (MessageBoxOptions)0)
			{
				throw new ArgumentException(SR.GetString("CantShowMBServiceWithOwner"), "options");
			}
			if (showHelp && (options & (MessageBoxOptions.ServiceNotification | MessageBoxOptions.DefaultDesktopOnly)) != (MessageBoxOptions)0)
			{
				throw new ArgumentException(SR.GetString("CantShowMBServiceWithHelp"), "options");
			}
			if ((options & ~(MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading)) != (MessageBoxOptions)0)
			{
				IntSecurity.UnmanagedCode.Demand();
			}
			IntSecurity.SafeSubWindows.Demand();
			int num = showHelp ? 16384 : 0;
			num |= (int)(buttons | (MessageBoxButtons)icon | (MessageBoxButtons)defaultButton | (MessageBoxButtons)options);
			IntPtr handle = IntPtr.Zero;
			if (showHelp || (options & (MessageBoxOptions.ServiceNotification | MessageBoxOptions.DefaultDesktopOnly)) == (MessageBoxOptions)0)
			{
				if (owner == null)
				{
					handle = UnsafeNativeMethods.GetActiveWindow();
				}
				else
				{
					handle = Control.GetSafeHandle(owner);
				}
			}
			IntPtr userCookie = IntPtr.Zero;
			if (Application.UseVisualStyles)
			{
				if (UnsafeNativeMethods.GetModuleHandle("shell32.dll") == IntPtr.Zero && UnsafeNativeMethods.LoadLibraryFromSystemPathIfAvailable("shell32.dll") == IntPtr.Zero)
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					throw new Win32Exception(lastWin32Error, SR.GetString("LoadDLLError", new object[]
					{
						"shell32.dll"
					}));
				}
				userCookie = UnsafeNativeMethods.ThemingScope.Activate();
			}
			Application.BeginModalMessageLoop();
			DialogResult result;
			try
			{
				result = MessageBox.Win32ToDialogResult(SafeNativeMethods.MessageBox(new HandleRef(owner, handle), text, caption, num));
			}
			finally
			{
				Application.EndModalMessageLoop();
				UnsafeNativeMethods.ThemingScope.Deactivate(userCookie);
			}
			UnsafeNativeMethods.SendMessage(new HandleRef(owner, handle), 7, 0, 0);
			return result;
		}

		// Token: 0x04001330 RID: 4912
		private const int IDOK = 1;

		// Token: 0x04001331 RID: 4913
		private const int IDCANCEL = 2;

		// Token: 0x04001332 RID: 4914
		private const int IDABORT = 3;

		// Token: 0x04001333 RID: 4915
		private const int IDRETRY = 4;

		// Token: 0x04001334 RID: 4916
		private const int IDIGNORE = 5;

		// Token: 0x04001335 RID: 4917
		private const int IDYES = 6;

		// Token: 0x04001336 RID: 4918
		private const int IDNO = 7;

		// Token: 0x04001337 RID: 4919
		private const int HELP_BUTTON = 16384;

		// Token: 0x04001338 RID: 4920
		[ThreadStatic]
		private static HelpInfo[] helpInfoTable;
	}
}
