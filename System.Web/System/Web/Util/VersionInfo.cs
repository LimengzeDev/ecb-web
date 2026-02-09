using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;

namespace System.Web.Util
{
	// Token: 0x02000229 RID: 553
	internal class VersionInfo
	{
		// Token: 0x06001A6F RID: 6767 RVA: 0x000031C1 File Offset: 0x000013C1
		private VersionInfo()
		{
		}

		// Token: 0x06001A70 RID: 6768 RVA: 0x0005306C File Offset: 0x0005126C
		[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
		internal static string GetFileVersion(string filename)
		{
			string result;
			try
			{
				FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(filename);
				result = string.Format(CultureInfo.InvariantCulture, "{0}.{1}.{2}.{3}", new object[]
				{
					versionInfo.FileMajorPart,
					versionInfo.FileMinorPart,
					versionInfo.FileBuildPart,
					versionInfo.FilePrivatePart
				});
			}
			catch
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x06001A71 RID: 6769 RVA: 0x000530EC File Offset: 0x000512EC
		internal static string GetLoadedModuleFileName(string module)
		{
			IntPtr moduleHandle = UnsafeNativeMethods.GetModuleHandle(module);
			if (moduleHandle == IntPtr.Zero)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder(256);
			if (UnsafeNativeMethods.GetModuleFileName(moduleHandle, stringBuilder, 256) == 0)
			{
				return null;
			}
			string text = stringBuilder.ToString();
			if (StringUtil.StringStartsWith(text, "\\\\?\\"))
			{
				text = text.Substring(4);
			}
			return text;
		}

		// Token: 0x06001A72 RID: 6770 RVA: 0x00053148 File Offset: 0x00051348
		internal static string GetLoadedModuleVersion(string module)
		{
			string loadedModuleFileName = VersionInfo.GetLoadedModuleFileName(module);
			if (loadedModuleFileName == null)
			{
				return null;
			}
			return VersionInfo.GetFileVersion(loadedModuleFileName);
		}

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06001A73 RID: 6771 RVA: 0x00053167 File Offset: 0x00051367
		internal static string SystemWebVersion
		{
			get
			{
				return "4.0.30319.42000";
			}
		}

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06001A74 RID: 6772 RVA: 0x00053170 File Offset: 0x00051370
		internal static string EngineVersion
		{
			get
			{
				if (VersionInfo._engineVersion == null)
				{
					object @lock = VersionInfo._lock;
					lock (@lock)
					{
						if (VersionInfo._engineVersion == null)
						{
							VersionInfo._engineVersion = VersionInfo.GetLoadedModuleVersion("webengine4.dll");
						}
					}
				}
				return VersionInfo._engineVersion;
			}
		}

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06001A75 RID: 6773 RVA: 0x000531CC File Offset: 0x000513CC
		internal static string ClrVersion
		{
			get
			{
				if (VersionInfo._mscoreeVersion == null)
				{
					object @lock = VersionInfo._lock;
					lock (@lock)
					{
						if (VersionInfo._mscoreeVersion == null)
						{
							VersionInfo._mscoreeVersion = RuntimeEnvironment.GetSystemVersion().Substring(1);
						}
					}
				}
				return VersionInfo._mscoreeVersion;
			}
		}

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06001A76 RID: 6774 RVA: 0x00053228 File Offset: 0x00051428
		internal static string ExeName
		{
			get
			{
				if (VersionInfo._exeName == null)
				{
					object @lock = VersionInfo._lock;
					lock (@lock)
					{
						if (VersionInfo._exeName == null)
						{
							string text = VersionInfo.GetLoadedModuleFileName(null);
							if (text == null)
							{
								text = string.Empty;
							}
							int num = text.LastIndexOf('\\');
							if (num >= 0)
							{
								text = text.Substring(num + 1);
							}
							num = text.LastIndexOf('.');
							if (num >= 0)
							{
								text = text.Substring(0, num);
							}
							VersionInfo._exeName = text.ToLower(CultureInfo.InvariantCulture);
						}
					}
				}
				return VersionInfo._exeName;
			}
		}

		// Token: 0x0400181F RID: 6175
		private static string _engineVersion;

		// Token: 0x04001820 RID: 6176
		private static string _mscoreeVersion;

		// Token: 0x04001821 RID: 6177
		private static string _exeName;

		// Token: 0x04001822 RID: 6178
		private static object _lock = new object();
	}
}
