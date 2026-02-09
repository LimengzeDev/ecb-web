using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.Win32;

namespace System.Net
{
	// Token: 0x020001E4 RID: 484
	internal class RegBlobWebProxyDataBuilder : WebProxyDataBuilder
	{
		// Token: 0x060012CD RID: 4813 RVA: 0x00063918 File Offset: 0x00061B18
		public RegBlobWebProxyDataBuilder(string connectoid, SafeRegistryHandle registry)
		{
			this.m_Registry = registry;
			this.m_Connectoid = connectoid;
		}

		// Token: 0x060012CE RID: 4814 RVA: 0x00063930 File Offset: 0x00061B30
		[RegistryPermission(SecurityAction.Assert, Read = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Policies\\Microsoft\\Windows\\CurrentVersion\\Internet Settings")]
		private bool ReadRegSettings()
		{
			SafeRegistryHandle safeRegistryHandle = null;
			RegistryKey registryKey = null;
			try
			{
				bool flag = true;
				registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\CurrentVersion\\Internet Settings");
				if (registryKey != null)
				{
					object value = registryKey.GetValue("ProxySettingsPerUser");
					if (value != null && value.GetType() == typeof(int) && (int)value == 0)
					{
						flag = false;
					}
				}
				uint num;
				if (flag)
				{
					if (this.m_Registry != null)
					{
						num = this.m_Registry.RegOpenKeyEx("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Internet Settings\\Connections", 0U, 131097U, out safeRegistryHandle);
					}
					else
					{
						num = 1168U;
					}
				}
				else
				{
					num = SafeRegistryHandle.RegOpenKeyEx(UnsafeNclNativeMethods.RegistryHelper.HKEY_LOCAL_MACHINE, "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Internet Settings\\Connections", 0U, 131097U, out safeRegistryHandle);
				}
				if (num != 0U)
				{
					safeRegistryHandle = null;
				}
				object obj;
				if (safeRegistryHandle != null && safeRegistryHandle.QueryValue((this.m_Connectoid != null) ? this.m_Connectoid : "DefaultConnectionSettings", out obj) == 0U)
				{
					this.m_RegistryBytes = (byte[])obj;
				}
			}
			catch (Exception exception)
			{
				if (NclUtilities.IsFatal(exception))
				{
					throw;
				}
			}
			finally
			{
				if (registryKey != null)
				{
					registryKey.Close();
				}
				if (safeRegistryHandle != null)
				{
					safeRegistryHandle.RegCloseKey();
				}
			}
			return this.m_RegistryBytes != null;
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x00063A50 File Offset: 0x00061C50
		public string ReadString()
		{
			string result = null;
			int num = this.ReadInt32();
			if (num > 0)
			{
				int num2 = this.m_RegistryBytes.Length - this.m_ByteOffset;
				if (num >= num2)
				{
					num = num2;
				}
				result = Encoding.UTF8.GetString(this.m_RegistryBytes, this.m_ByteOffset, num);
				this.m_ByteOffset += num;
			}
			return result;
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x00063AA8 File Offset: 0x00061CA8
		internal unsafe int ReadInt32()
		{
			int result = 0;
			int num = this.m_RegistryBytes.Length - this.m_ByteOffset;
			if (num >= 4)
			{
				fixed (byte* registryBytes = this.m_RegistryBytes)
				{
					if (sizeof(IntPtr) == 4)
					{
						result = ((int*)registryBytes)[this.m_ByteOffset / 4];
					}
					else
					{
						result = Marshal.ReadInt32((IntPtr)((void*)registryBytes), this.m_ByteOffset);
					}
				}
				this.m_ByteOffset += 4;
			}
			return result;
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x00063B24 File Offset: 0x00061D24
		protected override void BuildInternal()
		{
			bool flag = this.ReadRegSettings();
			if (flag)
			{
				flag = (this.ReadInt32() >= 60);
			}
			if (!flag)
			{
				base.SetAutoDetectSettings(true);
				return;
			}
			this.ReadInt32();
			RegBlobWebProxyDataBuilder.ProxyTypeFlags proxyTypeFlags = (RegBlobWebProxyDataBuilder.ProxyTypeFlags)this.ReadInt32();
			string addressString = this.ReadString();
			string bypassListString = this.ReadString();
			if ((proxyTypeFlags & RegBlobWebProxyDataBuilder.ProxyTypeFlags.PROXY_TYPE_PROXY) != (RegBlobWebProxyDataBuilder.ProxyTypeFlags)0)
			{
				base.SetProxyAndBypassList(addressString, bypassListString);
			}
			base.SetAutoDetectSettings((proxyTypeFlags & RegBlobWebProxyDataBuilder.ProxyTypeFlags.PROXY_TYPE_AUTO_DETECT) > (RegBlobWebProxyDataBuilder.ProxyTypeFlags)0);
			string autoProxyUrl = this.ReadString();
			if ((proxyTypeFlags & RegBlobWebProxyDataBuilder.ProxyTypeFlags.PROXY_TYPE_AUTO_PROXY_URL) != (RegBlobWebProxyDataBuilder.ProxyTypeFlags)0)
			{
				base.SetAutoProxyUrl(autoProxyUrl);
			}
		}

		// Token: 0x0400150D RID: 5389
		internal const string PolicyKey = "SOFTWARE\\Policies\\Microsoft\\Windows\\CurrentVersion\\Internet Settings";

		// Token: 0x0400150E RID: 5390
		internal const string ProxyKey = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Internet Settings\\Connections";

		// Token: 0x0400150F RID: 5391
		private const string DefaultConnectionSettings = "DefaultConnectionSettings";

		// Token: 0x04001510 RID: 5392
		private const string ProxySettingsPerUser = "ProxySettingsPerUser";

		// Token: 0x04001511 RID: 5393
		private const int IE50StrucSize = 60;

		// Token: 0x04001512 RID: 5394
		private byte[] m_RegistryBytes;

		// Token: 0x04001513 RID: 5395
		private int m_ByteOffset;

		// Token: 0x04001514 RID: 5396
		private string m_Connectoid;

		// Token: 0x04001515 RID: 5397
		private SafeRegistryHandle m_Registry;

		// Token: 0x02000754 RID: 1876
		[Flags]
		private enum ProxyTypeFlags
		{
			// Token: 0x040031F1 RID: 12785
			PROXY_TYPE_DIRECT = 1,
			// Token: 0x040031F2 RID: 12786
			PROXY_TYPE_PROXY = 2,
			// Token: 0x040031F3 RID: 12787
			PROXY_TYPE_AUTO_PROXY_URL = 4,
			// Token: 0x040031F4 RID: 12788
			PROXY_TYPE_AUTO_DETECT = 8
		}
	}
}
