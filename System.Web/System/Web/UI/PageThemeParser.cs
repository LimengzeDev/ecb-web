using System;
using System.Collections;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x020002E0 RID: 736
	internal class PageThemeParser : BaseTemplateParser
	{
		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x0600224B RID: 8779 RVA: 0x00070105 File Offset: 0x0006E305
		internal VirtualPath VirtualDirPath
		{
			get
			{
				return this._virtualDirPath;
			}
		}

		// Token: 0x0600224C RID: 8780 RVA: 0x0007010D File Offset: 0x0006E30D
		internal PageThemeParser(VirtualPath virtualDirPath, IList skinFileList, IList cssFileList)
		{
			this._virtualDirPath = virtualDirPath;
			this._skinFileList = skinFileList;
			this._cssFileList = cssFileList;
		}

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x0600224D RID: 8781 RVA: 0x0007012A File Offset: 0x0006E32A
		internal ICollection CssFileList
		{
			get
			{
				return this._cssFileList;
			}
		}

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x0600224E RID: 8782 RVA: 0x00070132 File Offset: 0x0006E332
		internal override Type DefaultBaseType
		{
			get
			{
				return typeof(PageTheme);
			}
		}

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x0600224F RID: 8783 RVA: 0x0007013E File Offset: 0x0006E33E
		internal override string DefaultDirectiveName
		{
			get
			{
				return "skin";
			}
		}

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x06002250 RID: 8784 RVA: 0x0000782E File Offset: 0x00005A2E
		internal override bool IsCodeAllowed
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x06002251 RID: 8785 RVA: 0x00070145 File Offset: 0x0006E345
		// (set) Token: 0x06002252 RID: 8786 RVA: 0x0007014D File Offset: 0x0006E34D
		internal ControlBuilder CurrentSkinBuilder
		{
			get
			{
				return this._currentSkinBuilder;
			}
			set
			{
				this._currentSkinBuilder = value;
			}
		}

		// Token: 0x06002253 RID: 8787 RVA: 0x00070156 File Offset: 0x0006E356
		internal override RootBuilder CreateDefaultFileLevelBuilder()
		{
			return new FileLevelPageThemeBuilder();
		}

		// Token: 0x06002254 RID: 8788 RVA: 0x00070160 File Offset: 0x0006E360
		internal override void ParseInternal()
		{
			if (this._skinFileList != null)
			{
				foreach (object obj in this._skinFileList)
				{
					string virtualPath = (string)obj;
					base.ParseFile(null, virtualPath);
				}
			}
			base.AddSourceDependency(this._virtualDirPath);
		}

		// Token: 0x06002255 RID: 8789 RVA: 0x000701D0 File Offset: 0x0006E3D0
		internal override void ProcessDirective(string directiveName, IDictionary directive)
		{
			if (directiveName == null || directiveName.Length == 0 || StringUtil.EqualsIgnoreCase(directiveName, this.DefaultDirectiveName))
			{
				if (this._mainDirectiveProcessed)
				{
					base.ProcessError(SR.GetString("Only_one_directive_allowed", new object[]
					{
						this.DefaultDirectiveName
					}));
					return;
				}
				this.ProcessMainDirective(directive);
				this._mainDirectiveProcessed = true;
				return;
			}
			else
			{
				if (StringUtil.EqualsIgnoreCase(directiveName, "register"))
				{
					base.ProcessDirective(directiveName, directive);
					return;
				}
				base.ProcessError(SR.GetString("Unknown_directive", new object[]
				{
					directiveName
				}));
				return;
			}
		}

		// Token: 0x06002256 RID: 8790 RVA: 0x00070260 File Offset: 0x0006E460
		internal override bool ProcessMainDirectiveAttribute(string deviceName, string name, string value, IDictionary parseData)
		{
			if (name == "classname" || name == "compilationmode" || name == "inherits")
			{
				base.ProcessError(SR.GetString("Attr_not_supported_in_directive", new object[]
				{
					name,
					this.DefaultDirectiveName
				}));
				return false;
			}
			return base.ProcessMainDirectiveAttribute(deviceName, name, value, parseData);
		}

		// Token: 0x04001C2F RID: 7215
		internal const string defaultDirectiveName = "skin";

		// Token: 0x04001C30 RID: 7216
		private bool _mainDirectiveProcessed;

		// Token: 0x04001C31 RID: 7217
		private IList _skinFileList;

		// Token: 0x04001C32 RID: 7218
		private IList _cssFileList;

		// Token: 0x04001C33 RID: 7219
		private ControlBuilder _currentSkinBuilder;

		// Token: 0x04001C34 RID: 7220
		private VirtualPath _virtualDirPath;
	}
}
