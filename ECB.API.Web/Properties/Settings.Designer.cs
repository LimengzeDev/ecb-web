using System;
using System.CodeDom.Compiler;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace ECB.API.Web.Properties
{
	// Token: 0x0200008F RID: 143
	[CompilerGenerated]
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "12.0.0.0")]
	internal sealed partial class Settings : ApplicationSettingsBase
	{
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x00089EFC File Offset: 0x000880FC
		public static Settings Default
		{
			get
			{
				return Settings.defaultInstance;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x00089F14 File Offset: 0x00088114
		[ApplicationScopedSetting]
		[DebuggerNonUserCode]
		[DefaultSettingValue("http://sdk.entinfo.cn:8060/webservice.asmx")]
		[SpecialSetting(SpecialSetting.WebServiceUrl)]
		public string ECB_API_Web_cn_entinfo_sdk_WebService
		{
			get
			{
				return (string)this["ECB_API_Web_cn_entinfo_sdk_WebService"];
			}
		}

		// Token: 0x040002E7 RID: 743
		private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());
	}
}
