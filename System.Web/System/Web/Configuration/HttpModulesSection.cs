using System;
using System.Configuration;
using System.Web.Security;

namespace System.Web.Configuration
{
	// Token: 0x020006FD RID: 1789
	public sealed class HttpModulesSection : ConfigurationSection
	{
		// Token: 0x0600566C RID: 22124 RVA: 0x0012E78E File Offset: 0x0012C98E
		static HttpModulesSection()
		{
			HttpModulesSection._properties = new ConfigurationPropertyCollection();
			HttpModulesSection._properties.Add(HttpModulesSection._propHttpModules);
		}

		// Token: 0x170018F2 RID: 6386
		// (get) Token: 0x0600566E RID: 22126 RVA: 0x0012E7C0 File Offset: 0x0012C9C0
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return HttpModulesSection._properties;
			}
		}

		// Token: 0x170018F3 RID: 6387
		// (get) Token: 0x0600566F RID: 22127 RVA: 0x0012E7C7 File Offset: 0x0012C9C7
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public HttpModuleActionCollection Modules
		{
			get
			{
				return (HttpModuleActionCollection)base[HttpModulesSection._propHttpModules];
			}
		}

		// Token: 0x06005670 RID: 22128 RVA: 0x0012E7DC File Offset: 0x0012C9DC
		internal HttpModuleCollection CreateModules()
		{
			HttpModuleCollection httpModuleCollection = new HttpModuleCollection();
			foreach (object obj in this.Modules)
			{
				HttpModuleAction httpModuleAction = (HttpModuleAction)obj;
				httpModuleCollection.AddModule(httpModuleAction.Entry.ModuleName, httpModuleAction.Entry.Create());
			}
			httpModuleCollection.AddModule("DefaultAuthentication", DefaultAuthenticationModule.CreateDefaultAuthenticationModuleWithAssert());
			return httpModuleCollection;
		}

		// Token: 0x04002DD8 RID: 11736
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002DD9 RID: 11737
		private static readonly ConfigurationProperty _propHttpModules = new ConfigurationProperty(null, typeof(HttpModuleActionCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
