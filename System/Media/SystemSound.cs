using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;

namespace System.Media
{
	// Token: 0x020003A5 RID: 933
	[HostProtection(SecurityAction.LinkDemand, UI = true)]
	public class SystemSound
	{
		// Token: 0x060022D3 RID: 8915 RVA: 0x000A5A68 File Offset: 0x000A3C68
		internal SystemSound(int soundType)
		{
			this.soundType = soundType;
		}

		// Token: 0x060022D4 RID: 8916 RVA: 0x000A5A78 File Offset: 0x000A3C78
		public void Play()
		{
			IntSecurity.UnmanagedCode.Assert();
			try
			{
				SystemSound.SafeNativeMethods.MessageBeep(this.soundType);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x04001F98 RID: 8088
		private int soundType;

		// Token: 0x020007E4 RID: 2020
		private class SafeNativeMethods
		{
			// Token: 0x060043BB RID: 17339 RVA: 0x0011CBA5 File Offset: 0x0011ADA5
			private SafeNativeMethods()
			{
			}

			// Token: 0x060043BC RID: 17340
			[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			internal static extern bool MessageBeep(int type);
		}
	}
}
