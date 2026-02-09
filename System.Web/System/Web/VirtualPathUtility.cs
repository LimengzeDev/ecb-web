using System;
using System.Web.Util;

namespace System.Web
{
	// Token: 0x0200010A RID: 266
	public static class VirtualPathUtility
	{
		// Token: 0x06001091 RID: 4241 RVA: 0x0002E118 File Offset: 0x0002C318
		public static bool IsAbsolute(string virtualPath)
		{
			VirtualPath virtualPath2 = VirtualPath.Create(virtualPath);
			return !virtualPath2.IsRelative && virtualPath2.VirtualPathStringIfAvailable != null;
		}

		// Token: 0x06001092 RID: 4242 RVA: 0x0002E140 File Offset: 0x0002C340
		public static bool IsAppRelative(string virtualPath)
		{
			VirtualPath virtualPath2 = VirtualPath.Create(virtualPath);
			return virtualPath2.VirtualPathStringIfAvailable == null;
		}

		// Token: 0x06001093 RID: 4243 RVA: 0x0002E160 File Offset: 0x0002C360
		public static string ToAppRelative(string virtualPath)
		{
			VirtualPath virtualPath2 = VirtualPath.CreateNonRelative(virtualPath);
			return virtualPath2.AppRelativeVirtualPathString;
		}

		// Token: 0x06001094 RID: 4244 RVA: 0x0002E17C File Offset: 0x0002C37C
		public static string ToAppRelative(string virtualPath, string applicationPath)
		{
			VirtualPath virtualPath2 = VirtualPath.CreateNonRelative(virtualPath);
			if (virtualPath2.AppRelativeVirtualPathStringIfAvailable != null)
			{
				return virtualPath2.AppRelativeVirtualPathStringIfAvailable;
			}
			VirtualPath virtualPath3 = VirtualPath.CreateAbsoluteTrailingSlash(applicationPath);
			return UrlPath.MakeVirtualPathAppRelative(virtualPath2.VirtualPathString, virtualPath3.VirtualPathString, true);
		}

		// Token: 0x06001095 RID: 4245 RVA: 0x0002E1B8 File Offset: 0x0002C3B8
		public static string ToAbsolute(string virtualPath)
		{
			VirtualPath virtualPath2 = VirtualPath.CreateNonRelative(virtualPath);
			return virtualPath2.VirtualPathString;
		}

		// Token: 0x06001096 RID: 4246 RVA: 0x0002E1D4 File Offset: 0x0002C3D4
		public static string ToAbsolute(string virtualPath, string applicationPath)
		{
			VirtualPath virtualPath2 = VirtualPath.CreateNonRelative(virtualPath);
			if (virtualPath2.VirtualPathStringIfAvailable != null)
			{
				return virtualPath2.VirtualPathStringIfAvailable;
			}
			VirtualPath virtualPath3 = VirtualPath.CreateAbsoluteTrailingSlash(applicationPath);
			return UrlPath.MakeVirtualPathAppAbsolute(virtualPath2.AppRelativeVirtualPathString, virtualPath3.VirtualPathString);
		}

		// Token: 0x06001097 RID: 4247 RVA: 0x0002E210 File Offset: 0x0002C410
		public static string GetFileName(string virtualPath)
		{
			VirtualPath virtualPath2 = VirtualPath.CreateNonRelative(virtualPath);
			return virtualPath2.FileName;
		}

		// Token: 0x06001098 RID: 4248 RVA: 0x0002E22C File Offset: 0x0002C42C
		public static string GetDirectory(string virtualPath)
		{
			VirtualPath virtualPath2 = VirtualPath.CreateNonRelative(virtualPath);
			virtualPath2 = virtualPath2.Parent;
			if (virtualPath2 == null)
			{
				return null;
			}
			return virtualPath2.VirtualPathStringWhicheverAvailable;
		}

		// Token: 0x06001099 RID: 4249 RVA: 0x0002E258 File Offset: 0x0002C458
		public static string GetExtension(string virtualPath)
		{
			VirtualPath virtualPath2 = VirtualPath.Create(virtualPath);
			return virtualPath2.Extension;
		}

		// Token: 0x0600109A RID: 4250 RVA: 0x0002E272 File Offset: 0x0002C472
		public static string AppendTrailingSlash(string virtualPath)
		{
			return UrlPath.AppendSlashToPathIfNeeded(virtualPath);
		}

		// Token: 0x0600109B RID: 4251 RVA: 0x0002E27A File Offset: 0x0002C47A
		public static string RemoveTrailingSlash(string virtualPath)
		{
			return UrlPath.RemoveSlashFromPathIfNeeded(virtualPath);
		}

		// Token: 0x0600109C RID: 4252 RVA: 0x0002E284 File Offset: 0x0002C484
		public static string Combine(string basePath, string relativePath)
		{
			VirtualPath virtualPath = VirtualPath.Combine(VirtualPath.CreateNonRelative(basePath), VirtualPath.Create(relativePath));
			return virtualPath.VirtualPathStringWhicheverAvailable;
		}

		// Token: 0x0600109D RID: 4253 RVA: 0x0002E2A9 File Offset: 0x0002C4A9
		public static string MakeRelative(string fromPath, string toPath)
		{
			return UrlPath.MakeRelative(fromPath, toPath);
		}
	}
}
