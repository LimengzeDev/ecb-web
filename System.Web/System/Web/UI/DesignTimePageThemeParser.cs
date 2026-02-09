using System;
using System.Text;

namespace System.Web.UI
{
	// Token: 0x020002E1 RID: 737
	internal class DesignTimePageThemeParser : PageThemeParser
	{
		// Token: 0x06002257 RID: 8791 RVA: 0x000702C4 File Offset: 0x0006E4C4
		internal DesignTimePageThemeParser(string virtualDirPath) : base(null, null, null)
		{
			this._themePhysicalPath = virtualDirPath;
		}

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x06002258 RID: 8792 RVA: 0x000702D6 File Offset: 0x0006E4D6
		internal string ThemePhysicalPath
		{
			get
			{
				return this._themePhysicalPath;
			}
		}

		// Token: 0x06002259 RID: 8793 RVA: 0x000702DE File Offset: 0x0006E4DE
		internal override void ParseInternal()
		{
			if (base.Text != null)
			{
				base.ParseString(base.Text, base.CurrentVirtualPath, Encoding.UTF8);
			}
		}

		// Token: 0x04001C35 RID: 7221
		private string _themePhysicalPath;
	}
}
