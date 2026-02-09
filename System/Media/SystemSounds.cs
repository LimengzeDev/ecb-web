using System;
using System.Security.Permissions;

namespace System.Media
{
	// Token: 0x020003A4 RID: 932
	[HostProtection(SecurityAction.LinkDemand, UI = true)]
	public sealed class SystemSounds
	{
		// Token: 0x060022CD RID: 8909 RVA: 0x000A59C1 File Offset: 0x000A3BC1
		private SystemSounds()
		{
		}

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x060022CE RID: 8910 RVA: 0x000A59C9 File Offset: 0x000A3BC9
		public static SystemSound Asterisk
		{
			get
			{
				if (SystemSounds.asterisk == null)
				{
					SystemSounds.asterisk = new SystemSound(64);
				}
				return SystemSounds.asterisk;
			}
		}

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x060022CF RID: 8911 RVA: 0x000A59E9 File Offset: 0x000A3BE9
		public static SystemSound Beep
		{
			get
			{
				if (SystemSounds.beep == null)
				{
					SystemSounds.beep = new SystemSound(0);
				}
				return SystemSounds.beep;
			}
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x060022D0 RID: 8912 RVA: 0x000A5A08 File Offset: 0x000A3C08
		public static SystemSound Exclamation
		{
			get
			{
				if (SystemSounds.exclamation == null)
				{
					SystemSounds.exclamation = new SystemSound(48);
				}
				return SystemSounds.exclamation;
			}
		}

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x060022D1 RID: 8913 RVA: 0x000A5A28 File Offset: 0x000A3C28
		public static SystemSound Hand
		{
			get
			{
				if (SystemSounds.hand == null)
				{
					SystemSounds.hand = new SystemSound(16);
				}
				return SystemSounds.hand;
			}
		}

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x060022D2 RID: 8914 RVA: 0x000A5A48 File Offset: 0x000A3C48
		public static SystemSound Question
		{
			get
			{
				if (SystemSounds.question == null)
				{
					SystemSounds.question = new SystemSound(32);
				}
				return SystemSounds.question;
			}
		}

		// Token: 0x04001F93 RID: 8083
		private static volatile SystemSound asterisk;

		// Token: 0x04001F94 RID: 8084
		private static volatile SystemSound beep;

		// Token: 0x04001F95 RID: 8085
		private static volatile SystemSound exclamation;

		// Token: 0x04001F96 RID: 8086
		private static volatile SystemSound hand;

		// Token: 0x04001F97 RID: 8087
		private static volatile SystemSound question;

		// Token: 0x020007E3 RID: 2019
		private class NativeMethods
		{
			// Token: 0x060043BA RID: 17338 RVA: 0x0011CB9D File Offset: 0x0011AD9D
			private NativeMethods()
			{
			}

			// Token: 0x040034D1 RID: 13521
			internal const int MB_ICONHAND = 16;

			// Token: 0x040034D2 RID: 13522
			internal const int MB_ICONQUESTION = 32;

			// Token: 0x040034D3 RID: 13523
			internal const int MB_ICONEXCLAMATION = 48;

			// Token: 0x040034D4 RID: 13524
			internal const int MB_ICONASTERISK = 64;
		}
	}
}
