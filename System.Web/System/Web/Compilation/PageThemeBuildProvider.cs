using System;
using System.Collections;
using System.Collections.Specialized;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x02000851 RID: 2129
	internal class PageThemeBuildProvider : BaseTemplateBuildProvider
	{
		// Token: 0x06006503 RID: 25859 RVA: 0x00162C0A File Offset: 0x00160E0A
		internal PageThemeBuildProvider(VirtualPath virtualDirPath)
		{
			this._virtualDirPath = virtualDirPath;
			base.SetVirtualPath(virtualDirPath);
		}

		// Token: 0x17001C69 RID: 7273
		// (get) Token: 0x06006504 RID: 25860 RVA: 0x00162C20 File Offset: 0x00160E20
		internal virtual string AssemblyNamePrefix
		{
			get
			{
				return "App_Theme_";
			}
		}

		// Token: 0x06006505 RID: 25861 RVA: 0x00162C27 File Offset: 0x00160E27
		internal void AddSkinFile(VirtualPath virtualPath)
		{
			if (this._skinFileList == null)
			{
				this._skinFileList = new StringCollection();
			}
			this._skinFileList.Add(virtualPath.VirtualPathString);
		}

		// Token: 0x06006506 RID: 25862 RVA: 0x00162C4E File Offset: 0x00160E4E
		internal void AddCssFile(VirtualPath virtualPath)
		{
			if (this._cssFileList == null)
			{
				this._cssFileList = new ArrayList();
			}
			this._cssFileList.Add(virtualPath.AppRelativeVirtualPathString);
		}

		// Token: 0x06006507 RID: 25863 RVA: 0x00162C75 File Offset: 0x00160E75
		protected override TemplateParser CreateParser()
		{
			if (this._cssFileList != null)
			{
				this._cssFileList.Sort();
			}
			return new PageThemeParser(this._virtualDirPath, this._skinFileList, this._cssFileList);
		}

		// Token: 0x06006508 RID: 25864 RVA: 0x00162CA1 File Offset: 0x00160EA1
		internal override BaseCodeDomTreeGenerator CreateCodeDomTreeGenerator(TemplateParser parser)
		{
			return new PageThemeCodeDomTreeGenerator((PageThemeParser)parser);
		}

		// Token: 0x04003415 RID: 13333
		private VirtualPath _virtualDirPath;

		// Token: 0x04003416 RID: 13334
		private IList _skinFileList;

		// Token: 0x04003417 RID: 13335
		private ArrayList _cssFileList;
	}
}
