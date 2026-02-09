using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x0200034C RID: 844
	public sealed class WebRequestModulesSection : ConfigurationSection
	{
		// Token: 0x06001E3E RID: 7742 RVA: 0x0008D7D7 File Offset: 0x0008B9D7
		public WebRequestModulesSection()
		{
			this.properties.Add(this.webRequestModules);
		}

		// Token: 0x06001E3F RID: 7743 RVA: 0x0008D814 File Offset: 0x0008BA14
		protected override void PostDeserialize()
		{
			if (base.EvaluationContext.IsMachineLevel)
			{
				return;
			}
			try
			{
				ExceptionHelper.WebPermissionUnrestricted.Demand();
			}
			catch (Exception inner)
			{
				throw new ConfigurationErrorsException(SR.GetString("net_config_section_permission", new object[]
				{
					"webRequestModules"
				}), inner);
			}
		}

		// Token: 0x06001E40 RID: 7744 RVA: 0x0008D86C File Offset: 0x0008BA6C
		protected override void InitializeDefault()
		{
			this.WebRequestModules.Add(new WebRequestModuleElement("https:", typeof(HttpRequestCreator)));
			this.WebRequestModules.Add(new WebRequestModuleElement("http:", typeof(HttpRequestCreator)));
			this.WebRequestModules.Add(new WebRequestModuleElement("file:", typeof(FileWebRequestCreator)));
			this.WebRequestModules.Add(new WebRequestModuleElement("ftp:", typeof(FtpWebRequestCreator)));
		}

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x06001E41 RID: 7745 RVA: 0x0008D8F5 File Offset: 0x0008BAF5
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x06001E42 RID: 7746 RVA: 0x0008D8FD File Offset: 0x0008BAFD
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public WebRequestModuleElementCollection WebRequestModules
		{
			get
			{
				return (WebRequestModuleElementCollection)base[this.webRequestModules];
			}
		}

		// Token: 0x04001C9F RID: 7327
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001CA0 RID: 7328
		private readonly ConfigurationProperty webRequestModules = new ConfigurationProperty(null, typeof(WebRequestModuleElementCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
