using System;
using System.IO;
using System.Security.Permissions;

namespace System.Web.Util
{
	// Token: 0x020001D9 RID: 473
	internal static class PathUtil
	{
		// Token: 0x0600179B RID: 6043 RVA: 0x0004A00A File Offset: 0x0004820A
		[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
		private static string GetSystem32Path()
		{
			return Environment.GetFolderPath(Environment.SpecialFolder.System);
		}

		// Token: 0x0600179C RID: 6044 RVA: 0x0004A013 File Offset: 0x00048213
		internal static string GetSystemDllFullPath(string filename)
		{
			return Path.Combine(PathUtil._system32Path, filename);
		}

		// Token: 0x0400171D RID: 5917
		private static string _system32Path = PathUtil.GetSystem32Path();
	}
}
