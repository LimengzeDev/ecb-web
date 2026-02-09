using System;

namespace System.Drawing
{
	// Token: 0x02000036 RID: 54
	public sealed class SystemIcons
	{
		// Token: 0x06000558 RID: 1368 RVA: 0x00003800 File Offset: 0x00001A00
		private SystemIcons()
		{
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x00017E92 File Offset: 0x00016092
		public static Icon Application
		{
			get
			{
				if (SystemIcons._application == null)
				{
					SystemIcons._application = new Icon(SafeNativeMethods.LoadIcon(NativeMethods.NullHandleRef, 32512));
				}
				return SystemIcons._application;
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x00017EB9 File Offset: 0x000160B9
		public static Icon Asterisk
		{
			get
			{
				if (SystemIcons._asterisk == null)
				{
					SystemIcons._asterisk = new Icon(SafeNativeMethods.LoadIcon(NativeMethods.NullHandleRef, 32516));
				}
				return SystemIcons._asterisk;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x00017EE0 File Offset: 0x000160E0
		public static Icon Error
		{
			get
			{
				if (SystemIcons._error == null)
				{
					SystemIcons._error = new Icon(SafeNativeMethods.LoadIcon(NativeMethods.NullHandleRef, 32513));
				}
				return SystemIcons._error;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x00017F07 File Offset: 0x00016107
		public static Icon Exclamation
		{
			get
			{
				if (SystemIcons._exclamation == null)
				{
					SystemIcons._exclamation = new Icon(SafeNativeMethods.LoadIcon(NativeMethods.NullHandleRef, 32515));
				}
				return SystemIcons._exclamation;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x00017F2E File Offset: 0x0001612E
		public static Icon Hand
		{
			get
			{
				if (SystemIcons._hand == null)
				{
					SystemIcons._hand = new Icon(SafeNativeMethods.LoadIcon(NativeMethods.NullHandleRef, 32513));
				}
				return SystemIcons._hand;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x0600055E RID: 1374 RVA: 0x00017F55 File Offset: 0x00016155
		public static Icon Information
		{
			get
			{
				if (SystemIcons._information == null)
				{
					SystemIcons._information = new Icon(SafeNativeMethods.LoadIcon(NativeMethods.NullHandleRef, 32516));
				}
				return SystemIcons._information;
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x00017F7C File Offset: 0x0001617C
		public static Icon Question
		{
			get
			{
				if (SystemIcons._question == null)
				{
					SystemIcons._question = new Icon(SafeNativeMethods.LoadIcon(NativeMethods.NullHandleRef, 32514));
				}
				return SystemIcons._question;
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x00017FA3 File Offset: 0x000161A3
		public static Icon Warning
		{
			get
			{
				if (SystemIcons._warning == null)
				{
					SystemIcons._warning = new Icon(SafeNativeMethods.LoadIcon(NativeMethods.NullHandleRef, 32515));
				}
				return SystemIcons._warning;
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x00017FCA File Offset: 0x000161CA
		public static Icon WinLogo
		{
			get
			{
				if (SystemIcons._winlogo == null)
				{
					SystemIcons._winlogo = new Icon(SafeNativeMethods.LoadIcon(NativeMethods.NullHandleRef, 32517));
				}
				return SystemIcons._winlogo;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x00017FF4 File Offset: 0x000161F4
		public static Icon Shield
		{
			get
			{
				if (SystemIcons._shield == null)
				{
					try
					{
						if (Environment.OSVersion.Version.Major >= 6)
						{
							IntPtr zero = IntPtr.Zero;
							if (SafeNativeMethods.LoadIconWithScaleDown(NativeMethods.NullHandleRef, 32518, 32, 32, ref zero) == 0)
							{
								SystemIcons._shield = new Icon(zero);
							}
						}
					}
					catch
					{
					}
				}
				if (SystemIcons._shield == null)
				{
					SystemIcons._shield = new Icon(typeof(SystemIcons), "ShieldIcon.ico");
				}
				return SystemIcons._shield;
			}
		}

		// Token: 0x0400031D RID: 797
		private static Icon _application;

		// Token: 0x0400031E RID: 798
		private static Icon _asterisk;

		// Token: 0x0400031F RID: 799
		private static Icon _error;

		// Token: 0x04000320 RID: 800
		private static Icon _exclamation;

		// Token: 0x04000321 RID: 801
		private static Icon _hand;

		// Token: 0x04000322 RID: 802
		private static Icon _information;

		// Token: 0x04000323 RID: 803
		private static Icon _question;

		// Token: 0x04000324 RID: 804
		private static Icon _warning;

		// Token: 0x04000325 RID: 805
		private static Icon _winlogo;

		// Token: 0x04000326 RID: 806
		private static Icon _shield;
	}
}
