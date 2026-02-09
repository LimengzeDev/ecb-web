using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using Microsoft.Win32;

namespace Microsoft.Web.Infrastructure
{
	// Token: 0x0200000A RID: 10
	[SecurityCritical]
	internal sealed class KillBitHelper : IDisposable
	{
		// Token: 0x06000020 RID: 32 RVA: 0x000026B0 File Offset: 0x000008B0
		public KillBitHelper() : this(new RegistryKeyWrapper(Registry.LocalMachine))
		{
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000026C2 File Offset: 0x000008C2
		internal KillBitHelper(IRegistryKey localMachine)
		{
			this._localMachine = localMachine;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000026D1 File Offset: 0x000008D1
		[SecuritySafeCritical]
		public void Dispose()
		{
			this._localMachine.Dispose();
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000026E0 File Offset: 0x000008E0
		private List<Version> GetKillBittedVersions()
		{
			List<Version> list = new List<Version>();
			string pathList = this._localMachine.ToString() + "\\SOFTWARE\\Microsoft\\ASP.NET\\Security\\DisableLoadList\\";
			new RegistryPermission(RegistryPermissionAccess.Read, pathList).Assert();
			try
			{
				IRegistryKey registryKey = this._localMachine.OpenSubKey("SOFTWARE\\Microsoft\\ASP.NET\\Security\\DisableLoadList\\");
				if (registryKey != null)
				{
					using (registryKey)
					{
						foreach (string text in registryKey.GetSubKeyNames())
						{
							if (text.StartsWith("Microsoft.Web.Infrastructure", StringComparison.OrdinalIgnoreCase))
							{
								IRegistryKey registryKey3 = registryKey.OpenSubKey(text);
								using (registryKey3)
								{
									object value = registryKey3.GetValue("Flags");
									if (value is int && (int)value != 0)
									{
										string text2 = (string)registryKey3.GetValue("FileVersion");
										if (!string.IsNullOrEmpty(text2))
										{
											list.Add(Version.Parse(text2));
										}
									}
								}
							}
						}
					}
				}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return list;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x0000280C File Offset: 0x00000A0C
		private static Version GetThisAssemblyFileVersion()
		{
			AssemblyFileVersionAttribute assemblyFileVersionAttribute = CommonAssemblies.MicrosoftWebInfrastructure.GetCustomAttributes(typeof(AssemblyFileVersionAttribute), false).Cast<AssemblyFileVersionAttribute>().Single<AssemblyFileVersionAttribute>();
			return Version.Parse(assemblyFileVersionAttribute.Version);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002844 File Offset: 0x00000A44
		internal bool IsThisAssemblyKillBitted()
		{
			List<Version> killBittedVersions = this.GetKillBittedVersions();
			return killBittedVersions.Any(new Func<Version, bool>(KillBitHelper.KillBitMatchesThisAssemblyVersion));
		}

		// Token: 0x06000026 RID: 38 RVA: 0x0000286A File Offset: 0x00000A6A
		private static bool KillBitMatchesThisAssemblyVersion(Version killBittedVersion)
		{
			return KillBitHelper._thisAssemblyFileVersion.Major == killBittedVersion.Major && KillBitHelper._thisAssemblyFileVersion.Minor == killBittedVersion.Minor && KillBitHelper._thisAssemblyFileVersion.Build <= killBittedVersion.Build;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000028A8 File Offset: 0x00000AA8
		public void ThrowIfKillBitIsSet()
		{
			if (this.IsThisAssemblyKillBitted())
			{
				string message = string.Format(CultureInfo.InvariantCulture, "Kill bit was set. Please see {0} for more information.", new object[]
				{
					"http://go.microsoft.com/fwlink/?LinkID=204759"
				});
				throw new InvalidOperationException(message);
			}
		}

		// Token: 0x04000010 RID: 16
		private const string _killBitRegKeyName = "SOFTWARE\\Microsoft\\ASP.NET\\Security\\DisableLoadList\\";

		// Token: 0x04000011 RID: 17
		private const string _killBitFwdLink = "http://go.microsoft.com/fwlink/?LinkID=204759";

		// Token: 0x04000012 RID: 18
		private static readonly Version _thisAssemblyFileVersion = KillBitHelper.GetThisAssemblyFileVersion();

		// Token: 0x04000013 RID: 19
		private readonly IRegistryKey _localMachine;
	}
}
