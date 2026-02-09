using System;
using System.Collections;
using System.ComponentModel.Design;

namespace System.Web.UI
{
	// Token: 0x020002FD RID: 765
	public sealed class ThemeProvider
	{
		// Token: 0x06002357 RID: 9047 RVA: 0x000734EC File Offset: 0x000716EC
		public ThemeProvider(IDesignerHost host, string name, string themeDefinition, string[] cssFiles, string themePath)
		{
			this._themeName = name;
			this._themePath = themePath;
			this._cssFiles = cssFiles;
			this._host = host;
			ControlBuilder controlBuilder = DesignTimeTemplateParser.ParseTheme(host, themeDefinition, themePath);
			this._contentHashCode = themeDefinition.GetHashCode();
			ArrayList subBuilders = controlBuilder.SubBuilders;
			this._skinBuilders = new Hashtable();
			for (int i = 0; i < subBuilders.Count; i++)
			{
				ControlBuilder controlBuilder2 = subBuilders[i] as ControlBuilder;
				if (controlBuilder2 != null)
				{
					IDictionary dictionary = this._skinBuilders[controlBuilder2.ControlType] as IDictionary;
					if (dictionary == null)
					{
						dictionary = new SortedList(StringComparer.OrdinalIgnoreCase);
						this._skinBuilders[controlBuilder2.ControlType] = dictionary;
					}
					Control control = controlBuilder2.BuildObject() as Control;
					if (control != null)
					{
						dictionary[control.SkinID] = controlBuilder2;
					}
				}
			}
		}

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x06002358 RID: 9048 RVA: 0x000735C1 File Offset: 0x000717C1
		public int ContentHashCode
		{
			get
			{
				return this._contentHashCode;
			}
		}

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x06002359 RID: 9049 RVA: 0x000735C9 File Offset: 0x000717C9
		public ICollection CssFiles
		{
			get
			{
				return this._cssFiles;
			}
		}

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x0600235A RID: 9050 RVA: 0x000735D1 File Offset: 0x000717D1
		public IDesignerHost DesignerHost
		{
			get
			{
				return this._host;
			}
		}

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x0600235B RID: 9051 RVA: 0x000735D9 File Offset: 0x000717D9
		public string ThemeName
		{
			get
			{
				return this._themeName;
			}
		}

		// Token: 0x0600235C RID: 9052 RVA: 0x000735E4 File Offset: 0x000717E4
		public ICollection GetSkinsForControl(Type type)
		{
			IDictionary dictionary = this._skinBuilders[type] as IDictionary;
			if (dictionary == null)
			{
				return new ArrayList();
			}
			return dictionary.Keys;
		}

		// Token: 0x0600235D RID: 9053 RVA: 0x00073614 File Offset: 0x00071814
		public SkinBuilder GetSkinBuilder(Control control)
		{
			IDictionary dictionary = this._skinBuilders[control.GetType()] as IDictionary;
			if (dictionary == null)
			{
				return null;
			}
			ControlBuilder controlBuilder = dictionary[control.SkinID] as ControlBuilder;
			if (controlBuilder == null)
			{
				return null;
			}
			return new SkinBuilder(this, control, controlBuilder, this._themePath);
		}

		// Token: 0x0600235E RID: 9054 RVA: 0x00073664 File Offset: 0x00071864
		public IDictionary GetSkinControlBuildersForControlType(Type type)
		{
			return this._skinBuilders[type] as IDictionary;
		}

		// Token: 0x04001CB5 RID: 7349
		private IDictionary _skinBuilders;

		// Token: 0x04001CB6 RID: 7350
		private string[] _cssFiles;

		// Token: 0x04001CB7 RID: 7351
		private string _themeName;

		// Token: 0x04001CB8 RID: 7352
		private string _themePath;

		// Token: 0x04001CB9 RID: 7353
		private int _contentHashCode;

		// Token: 0x04001CBA RID: 7354
		private IDesignerHost _host;
	}
}
