using System;
using System.Security;
using Microsoft.Win32;

namespace System.Diagnostics
{
	// Token: 0x0200048F RID: 1167
	internal static class AssertWrapper
	{
		// Token: 0x06002B41 RID: 11073 RVA: 0x000C46CB File Offset: 0x000C28CB
		public static void ShowAssert(string stackTrace, StackFrame frame, string message, string detailMessage)
		{
			AssertWrapper.ShowMessageBoxAssert(stackTrace, message, detailMessage);
		}

		// Token: 0x06002B42 RID: 11074 RVA: 0x000C46D8 File Offset: 0x000C28D8
		[SecuritySafeCritical]
		private static void ShowMessageBoxAssert(string stackTrace, string message, string detailMessage)
		{
			string text = string.Concat(new string[]
			{
				message,
				Environment.NewLine,
				detailMessage,
				Environment.NewLine,
				stackTrace
			});
			text = AssertWrapper.TruncateMessageToFitScreen(text);
			int num = 262674;
			if (!Environment.UserInteractive)
			{
				num |= 2097152;
			}
			if (AssertWrapper.IsRTLResources)
			{
				num = (num | 524288 | 1048576);
			}
			int num2;
			if (!UnsafeNativeMethods.IsPackagedProcess.Value)
			{
				num2 = SafeNativeMethods.MessageBox(IntPtr.Zero, text, SR.GetString("DebugAssertTitle"), num);
			}
			else
			{
				num2 = new MessageBoxPopup(text, SR.GetString("DebugAssertTitle"), num).ShowMessageBox();
			}
			if (num2 == 3)
			{
				Environment.Exit(1);
				return;
			}
			if (num2 != 4)
			{
				return;
			}
			if (!Debugger.IsAttached)
			{
				Debugger.Launch();
			}
			Debugger.Break();
		}

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x06002B43 RID: 11075 RVA: 0x000C479E File Offset: 0x000C299E
		private static bool IsRTLResources
		{
			get
			{
				return SR.GetString("RTL") != "RTL_False";
			}
		}

		// Token: 0x06002B44 RID: 11076 RVA: 0x000C47B4 File Offset: 0x000C29B4
		[SecuritySafeCritical]
		private static string TruncateMessageToFitScreen(string message)
		{
			IntPtr hObject = SafeNativeMethods.GetStockObject(17);
			IntPtr hDC = UnsafeNativeMethods.GetDC(IntPtr.Zero);
			NativeMethods.TEXTMETRIC textmetric = new NativeMethods.TEXTMETRIC();
			hObject = UnsafeNativeMethods.SelectObject(hDC, hObject);
			SafeNativeMethods.GetTextMetrics(hDC, textmetric);
			UnsafeNativeMethods.SelectObject(hDC, hObject);
			UnsafeNativeMethods.ReleaseDC(IntPtr.Zero, hDC);
			hDC = IntPtr.Zero;
			int systemMetrics = UnsafeNativeMethods.GetSystemMetrics(1);
			int num = systemMetrics / textmetric.tmHeight - 15;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			while (num2 < num && num4 < message.Length - 1)
			{
				char c = message[num4];
				num3++;
				if (c == '\n' || c == '\r' || num3 > 80)
				{
					num2++;
					num3 = 0;
				}
				if (c == '\r' && message[num4 + 1] == '\n')
				{
					num4 += 2;
				}
				else if (c == '\n' && message[num4 + 1] == '\r')
				{
					num4 += 2;
				}
				else
				{
					num4++;
				}
			}
			if (num4 < message.Length - 1)
			{
				message = SR.GetString("DebugMessageTruncated", new object[]
				{
					message.Substring(0, num4)
				});
			}
			return message;
		}
	}
}
