using System;
using System.CodeDom.Compiler;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace OA.Common.Properties
{
	// Token: 0x0200002F RID: 47
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "12.0.0.0")]
	[CompilerGenerated]
	internal sealed partial class Settings : ApplicationSettingsBase
	{
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00007CA4 File Offset: 0x00005EA4
		public static Settings Default
		{
			get
			{
				return Settings.defaultInstance;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00007CAB File Offset: 0x00005EAB
		[ApplicationScopedSetting]
		[SpecialSetting(SpecialSetting.ConnectionString)]
		[DefaultSettingValue("Data Source=.;Initial Catalog=test;Integrated Security=True")]
		[DebuggerNonUserCode]
		public string testConnectionString
		{
			get
			{
				return (string)this["testConnectionString"];
			}
		}

		// Token: 0x040000DB RID: 219
		private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());
	}
}
