using System;

namespace MySql.Data.Common
{
	// Token: 0x0200001B RID: 27
	internal class Platform
	{
		// Token: 0x06000112 RID: 274 RVA: 0x00007AEC File Offset: 0x00006AEC
		private Platform()
		{
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00007AF4 File Offset: 0x00006AF4
		public static bool IsWindows()
		{
			OperatingSystem osversion = Environment.OSVersion;
			switch (osversion.Platform)
			{
			case PlatformID.Win32S:
			case PlatformID.Win32Windows:
			case PlatformID.Win32NT:
				return true;
			default:
				return false;
			}
		}
	}
}
