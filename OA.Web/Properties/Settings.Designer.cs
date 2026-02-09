using System;
using System.CodeDom.Compiler;
using System.Configuration;
using System.Runtime.CompilerServices;

namespace OA.Web.Properties
{
	// Token: 0x02000112 RID: 274
	[CompilerGenerated]
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "12.0.0.0")]
	internal sealed partial class Settings : ApplicationSettingsBase
	{
		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x0007992F File Offset: 0x00077B2F
		public static Settings Default
		{
			get
			{
				return Settings.defaultInstance;
			}
		}

		// Token: 0x04000B98 RID: 2968
		private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());
	}
}
