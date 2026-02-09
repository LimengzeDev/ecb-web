using System;
using System.Collections;
using CKFinder.Settings;

namespace CKFinder.Connector
{
	// Token: 0x02000030 RID: 48
	public class Config
	{
		// Token: 0x060000E0 RID: 224 RVA: 0x00008550 File Offset: 0x00007550
		private Config()
		{
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x0000855C File Offset: 0x0000755C
		public static Config Current
		{
			get
			{
				if (Config._Current == null)
				{
					Config._Current = new Config();
				}
				return Config._Current;
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000858C File Offset: 0x0000758C
		public bool CheckAuthentication()
		{
			return ConfigFile.Current.CheckAuthentication();
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x000085A8 File Offset: 0x000075A8
		public Thumbnails Thumbnails
		{
			get
			{
				return ConfigFile.Current.Thumbnails;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x000085C4 File Offset: 0x000075C4
		public Images Images
		{
			get
			{
				return ConfigFile.Current.Images;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x000085E0 File Offset: 0x000075E0
		public string LicenseKey
		{
			get
			{
				return ConfigFile.Current.LicenseKey.PadRight(32, ' ');
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x00008608 File Offset: 0x00007608
		public string LicenseName
		{
			get
			{
				return ConfigFile.Current.LicenseName;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00008624 File Offset: 0x00007624
		public Hashtable PluginSettings
		{
			get
			{
				return ConfigFile.Current.PluginSettings;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x00008640 File Offset: 0x00007640
		public string[] Plugins
		{
			get
			{
				return ConfigFile.Current.Plugins;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x0000865C File Offset: 0x0000765C
		public string DefaultResourceTypes
		{
			get
			{
				return ConfigFile.Current.DefaultResourceTypes;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00008678 File Offset: 0x00007678
		public bool ForceSingleExtension
		{
			get
			{
				return ConfigFile.Current.ForceSingleExtension;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00008694 File Offset: 0x00007694
		public bool SecureImageUploads
		{
			get
			{
				return ConfigFile.Current.SecureImageUploads;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000EC RID: 236 RVA: 0x000086B0 File Offset: 0x000076B0
		public bool CheckSizeAfterScaling
		{
			get
			{
				return ConfigFile.Current.CheckSizeAfterScaling;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000ED RID: 237 RVA: 0x000086CC File Offset: 0x000076CC
		public string RoleSessionVar
		{
			get
			{
				return ConfigFile.Current.RoleSessionVar;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000EE RID: 238 RVA: 0x000086E8 File Offset: 0x000076E8
		public ResourceTypeManager ResourceTypes
		{
			get
			{
				return ConfigFile.Current.ResourceType;
			}
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00008704 File Offset: 0x00007704
		public ResourceType GetResourceTypeConfig(string resourceTypeName)
		{
			return ConfigFile.Current.ResourceType.GetByName(resourceTypeName);
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00008728 File Offset: 0x00007728
		public AccessControlManager AccessControl
		{
			get
			{
				return ConfigFile.Current.AccessControl;
			}
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00008744 File Offset: 0x00007744
		public bool CheckIsNonHtmlExtension(string extension)
		{
			string[] htmlExtensions = ConfigFile.Current.HtmlExtensions;
			return htmlExtensions.Length == 0 || !Util.ArrayContains(htmlExtensions, extension, CaseInsensitiveComparer.DefaultInvariant);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00008778 File Offset: 0x00007778
		public bool CheckIsHiddenFolder(string folderName)
		{
			return ConfigFile.Current.HideFoldersRegex.IsMatch(folderName);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x0000879C File Offset: 0x0000779C
		public bool CheckIsHidenPath(string path)
		{
			string[] array = path.Split("/".ToCharArray());
			for (int i = 0; i < array.Length; i++)
			{
				if (ConfigFile.Current.HideFoldersRegex.IsMatch(array[i]))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x000087F4 File Offset: 0x000077F4
		public bool CheckIsHiddenFile(string fileName)
		{
			return ConfigFile.Current.HideFilesRegex.IsMatch(fileName);
		}

		// Token: 0x04000097 RID: 151
		private static Config _Current;
	}
}
