using System;
using System.Collections;
using System.IO;
using System.Web.Caching;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x020007EA RID: 2026
	public abstract class VirtualPathProvider : MarshalByRefObject
	{
		// Token: 0x060060BD RID: 24765 RVA: 0x00002AA3 File Offset: 0x00000CA3
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x060060BE RID: 24766 RVA: 0x0014DDC7 File Offset: 0x0014BFC7
		internal virtual void Initialize(VirtualPathProvider previous)
		{
			this._previous = previous;
			this.Initialize();
		}

		// Token: 0x060060BF RID: 24767 RVA: 0x00003A85 File Offset: 0x00001C85
		protected virtual void Initialize()
		{
		}

		// Token: 0x17001B87 RID: 7047
		// (get) Token: 0x060060C0 RID: 24768 RVA: 0x0014DDD6 File Offset: 0x0014BFD6
		protected internal VirtualPathProvider Previous
		{
			get
			{
				return this._previous;
			}
		}

		// Token: 0x060060C1 RID: 24769 RVA: 0x0014DDDE File Offset: 0x0014BFDE
		public virtual string GetFileHash(string virtualPath, IEnumerable virtualPathDependencies)
		{
			if (this._previous == null)
			{
				return null;
			}
			return this._previous.GetFileHash(virtualPath, virtualPathDependencies);
		}

		// Token: 0x060060C2 RID: 24770 RVA: 0x0014DDF7 File Offset: 0x0014BFF7
		internal string GetFileHash(VirtualPath virtualPath, IEnumerable virtualPathDependencies)
		{
			return this.GetFileHash(virtualPath.VirtualPathString, virtualPathDependencies);
		}

		// Token: 0x060060C3 RID: 24771 RVA: 0x0014DE06 File Offset: 0x0014C006
		public virtual CacheDependency GetCacheDependency(string virtualPath, IEnumerable virtualPathDependencies, DateTime utcStart)
		{
			if (this._previous == null)
			{
				return null;
			}
			return this._previous.GetCacheDependency(virtualPath, virtualPathDependencies, utcStart);
		}

		// Token: 0x060060C4 RID: 24772 RVA: 0x0014DE20 File Offset: 0x0014C020
		internal CacheDependency GetCacheDependency(VirtualPath virtualPath, IEnumerable virtualPathDependencies, DateTime utcStart)
		{
			return this.GetCacheDependency(virtualPath.VirtualPathString, virtualPathDependencies, utcStart);
		}

		// Token: 0x060060C5 RID: 24773 RVA: 0x0014DE30 File Offset: 0x0014C030
		public virtual bool FileExists(string virtualPath)
		{
			return this._previous != null && this._previous.FileExists(virtualPath);
		}

		// Token: 0x060060C6 RID: 24774 RVA: 0x0014DE48 File Offset: 0x0014C048
		internal bool FileExists(VirtualPath virtualPath)
		{
			return this.FileExists(virtualPath.VirtualPathString);
		}

		// Token: 0x060060C7 RID: 24775 RVA: 0x0014DE56 File Offset: 0x0014C056
		public virtual bool DirectoryExists(string virtualDir)
		{
			return this._previous != null && this._previous.DirectoryExists(virtualDir);
		}

		// Token: 0x060060C8 RID: 24776 RVA: 0x0014DE6E File Offset: 0x0014C06E
		internal bool DirectoryExists(VirtualPath virtualDir)
		{
			return this.DirectoryExists(virtualDir.VirtualPathString);
		}

		// Token: 0x060060C9 RID: 24777 RVA: 0x0014DE7C File Offset: 0x0014C07C
		public virtual VirtualFile GetFile(string virtualPath)
		{
			if (this._previous == null)
			{
				return null;
			}
			return this._previous.GetFile(virtualPath);
		}

		// Token: 0x060060CA RID: 24778 RVA: 0x0014DE94 File Offset: 0x0014C094
		internal VirtualFile GetFile(VirtualPath virtualPath)
		{
			return this.GetFileWithCheck(virtualPath.VirtualPathString);
		}

		// Token: 0x060060CB RID: 24779 RVA: 0x0014DEA4 File Offset: 0x0014C0A4
		internal VirtualFile GetFileWithCheck(string virtualPath)
		{
			VirtualFile file = this.GetFile(virtualPath);
			if (file == null)
			{
				return null;
			}
			if (!StringUtil.EqualsIgnoreCase(virtualPath, file.VirtualPath))
			{
				throw new HttpException(SR.GetString("Bad_VirtualPath_in_VirtualFileBase", new object[]
				{
					"VirtualFile",
					file.VirtualPath,
					virtualPath
				}));
			}
			return file;
		}

		// Token: 0x060060CC RID: 24780 RVA: 0x0014DEF8 File Offset: 0x0014C0F8
		public virtual VirtualDirectory GetDirectory(string virtualDir)
		{
			if (this._previous == null)
			{
				return null;
			}
			return this._previous.GetDirectory(virtualDir);
		}

		// Token: 0x060060CD RID: 24781 RVA: 0x0014DF10 File Offset: 0x0014C110
		internal VirtualDirectory GetDirectory(VirtualPath virtualDir)
		{
			return this.GetDirectoryWithCheck(virtualDir.VirtualPathString);
		}

		// Token: 0x060060CE RID: 24782 RVA: 0x0014DF20 File Offset: 0x0014C120
		internal VirtualDirectory GetDirectoryWithCheck(string virtualPath)
		{
			VirtualDirectory directory = this.GetDirectory(virtualPath);
			if (directory == null)
			{
				return null;
			}
			if (!StringUtil.EqualsIgnoreCase(virtualPath, directory.VirtualPath))
			{
				throw new HttpException(SR.GetString("Bad_VirtualPath_in_VirtualFileBase", new object[]
				{
					"VirtualDirectory",
					directory.VirtualPath,
					virtualPath
				}));
			}
			return directory;
		}

		// Token: 0x060060CF RID: 24783 RVA: 0x00002AA3 File Offset: 0x00000CA3
		public virtual string GetCacheKey(string virtualPath)
		{
			return null;
		}

		// Token: 0x060060D0 RID: 24784 RVA: 0x0014DF74 File Offset: 0x0014C174
		internal string GetCacheKey(VirtualPath virtualPath)
		{
			return this.GetCacheKey(virtualPath.VirtualPathString);
		}

		// Token: 0x060060D1 RID: 24785 RVA: 0x0014DF84 File Offset: 0x0014C184
		public virtual string CombineVirtualPaths(string basePath, string relativePath)
		{
			string basepath = null;
			if (!string.IsNullOrEmpty(basePath))
			{
				basepath = UrlPath.GetDirectory(basePath);
			}
			return UrlPath.Combine(basepath, relativePath);
		}

		// Token: 0x060060D2 RID: 24786 RVA: 0x0014DFAC File Offset: 0x0014C1AC
		internal VirtualPath CombineVirtualPaths(VirtualPath basePath, VirtualPath relativePath)
		{
			string virtualPath = this.CombineVirtualPaths(basePath.VirtualPathString, relativePath.VirtualPathString);
			return VirtualPath.Create(virtualPath);
		}

		// Token: 0x060060D3 RID: 24787 RVA: 0x0014DFD4 File Offset: 0x0014C1D4
		public static Stream OpenFile(string virtualPath)
		{
			VirtualPathProvider virtualPathProvider = HostingEnvironment.VirtualPathProvider;
			VirtualFile fileWithCheck = virtualPathProvider.GetFileWithCheck(virtualPath);
			return fileWithCheck.Open();
		}

		// Token: 0x060060D4 RID: 24788 RVA: 0x0014DFF5 File Offset: 0x0014C1F5
		internal static Stream OpenFile(VirtualPath virtualPath)
		{
			return VirtualPathProvider.OpenFile(virtualPath.VirtualPathString);
		}

		// Token: 0x060060D5 RID: 24789 RVA: 0x0014E004 File Offset: 0x0014C204
		internal static CacheDependency GetCacheDependency(VirtualPath virtualPath)
		{
			VirtualPathProvider virtualPathProvider = HostingEnvironment.VirtualPathProvider;
			return virtualPathProvider.GetCacheDependency(virtualPath, new SingleObjectCollection(virtualPath.VirtualPathString), DateTime.MaxValue);
		}

		// Token: 0x060060D6 RID: 24790 RVA: 0x0014E030 File Offset: 0x0014C230
		internal static VirtualPath CombineVirtualPathsInternal(VirtualPath basePath, VirtualPath relativePath)
		{
			VirtualPathProvider virtualPathProvider = HostingEnvironment.VirtualPathProvider;
			if (virtualPathProvider != null)
			{
				return virtualPathProvider.CombineVirtualPaths(basePath, relativePath);
			}
			return basePath.Parent.Combine(relativePath);
		}

		// Token: 0x060060D7 RID: 24791 RVA: 0x0014E05C File Offset: 0x0014C25C
		internal static bool DirectoryExistsNoThrow(string virtualDir)
		{
			bool result;
			try
			{
				result = HostingEnvironment.VirtualPathProvider.DirectoryExists(virtualDir);
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060060D8 RID: 24792 RVA: 0x0014E090 File Offset: 0x0014C290
		internal static bool DirectoryExistsNoThrow(VirtualPath virtualDir)
		{
			return VirtualPathProvider.DirectoryExistsNoThrow(virtualDir.VirtualPathString);
		}

		// Token: 0x04003265 RID: 12901
		private VirtualPathProvider _previous;
	}
}
