using System;
using System.CodeDom.Compiler;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace YunEdu.Web.Properties
{
	// Token: 0x0200021D RID: 541
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "16.7.0.0")]
	[CompilerGenerated]
	internal sealed partial class Settings : ApplicationSettingsBase
	{
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000FDF RID: 4063 RVA: 0x0014D55B File Offset: 0x0014B75B
		public static Settings Default
		{
			get
			{
				return Settings.defaultInstance;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000FE0 RID: 4064 RVA: 0x0014D562 File Offset: 0x0014B762
		[DebuggerNonUserCode]
		[SpecialSetting(SpecialSetting.WebServiceUrl)]
		[DefaultSettingValue("http://data.jxteacher.com/webservice/ws_Calculation.asmx")]
		[ApplicationScopedSetting]
		public string TIMS_Web_com_jxteacher_data_ws_Calculation
		{
			get
			{
				return (string)this["TIMS_Web_com_jxteacher_data_ws_Calculation"];
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000FE1 RID: 4065 RVA: 0x0014D574 File Offset: 0x0014B774
		[DefaultSettingValue("http://localhost:6649/webservice/ws_Calculation.asmx")]
		[SpecialSetting(SpecialSetting.WebServiceUrl)]
		[ApplicationScopedSetting]
		[DebuggerNonUserCode]
		public string TIMS_Web_localhost_ws_Calculation
		{
			get
			{
				return (string)this["TIMS_Web_localhost_ws_Calculation"];
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000FE2 RID: 4066 RVA: 0x0014D586 File Offset: 0x0014B786
		[DefaultSettingValue("http://www.jxteacher.com/Webservice/Cms_Site_Users.asmx")]
		[ApplicationScopedSetting]
		[DebuggerNonUserCode]
		[SpecialSetting(SpecialSetting.WebServiceUrl)]
		public string TIMS_Web_com_jxteacher_www_Cms_Site_Users
		{
			get
			{
				return (string)this["TIMS_Web_com_jxteacher_www_Cms_Site_Users"];
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000FE3 RID: 4067 RVA: 0x0014D598 File Offset: 0x0014B798
		[DefaultSettingValue("http://sdk.entinfo.cn:8060/webservice.asmx")]
		[SpecialSetting(SpecialSetting.WebServiceUrl)]
		[ApplicationScopedSetting]
		[DebuggerNonUserCode]
		public string YunEdu_Web_cn_entinfo_sdk_WebService
		{
			get
			{
				return (string)this["YunEdu_Web_cn_entinfo_sdk_WebService"];
			}
		}

		// Token: 0x04001FC2 RID: 8130
		private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());
	}
}
