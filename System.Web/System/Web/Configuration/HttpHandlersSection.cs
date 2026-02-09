using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x020006FA RID: 1786
	public sealed class HttpHandlersSection : ConfigurationSection
	{
		// Token: 0x06005648 RID: 22088 RVA: 0x0012E2B4 File Offset: 0x0012C4B4
		static HttpHandlersSection()
		{
			HttpHandlersSection._properties = new ConfigurationPropertyCollection();
			HttpHandlersSection._properties.Add(HttpHandlersSection._propHandlers);
		}

		// Token: 0x170018E6 RID: 6374
		// (get) Token: 0x0600564A RID: 22090 RVA: 0x0012E2E6 File Offset: 0x0012C4E6
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return HttpHandlersSection._properties;
			}
		}

		// Token: 0x170018E7 RID: 6375
		// (get) Token: 0x0600564B RID: 22091 RVA: 0x0012E2ED File Offset: 0x0012C4ED
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public HttpHandlerActionCollection Handlers
		{
			get
			{
				return (HttpHandlerActionCollection)base[HttpHandlersSection._propHandlers];
			}
		}

		// Token: 0x0600564C RID: 22092 RVA: 0x0012E300 File Offset: 0x0012C500
		internal bool ValidateHandlers()
		{
			if (!this._validated)
			{
				lock (this)
				{
					if (!this._validated)
					{
						foreach (object obj in this.Handlers)
						{
							HttpHandlerAction httpHandlerAction = (HttpHandlerAction)obj;
							httpHandlerAction.InitValidateInternal();
						}
						this._validated = true;
					}
				}
			}
			return this._validated;
		}

		// Token: 0x0600564D RID: 22093 RVA: 0x0012E39C File Offset: 0x0012C59C
		internal HttpHandlerAction FindMapping(string verb, VirtualPath path)
		{
			this.ValidateHandlers();
			for (int i = 0; i < this.Handlers.Count; i++)
			{
				HttpHandlerAction httpHandlerAction = this.Handlers[i];
				if (httpHandlerAction.IsMatch(verb, path))
				{
					return httpHandlerAction;
				}
			}
			return null;
		}

		// Token: 0x04002DCF RID: 11727
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002DD0 RID: 11728
		private static readonly ConfigurationProperty _propHandlers = new ConfigurationProperty(null, typeof(HttpHandlerActionCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);

		// Token: 0x04002DD1 RID: 11729
		private bool _validated;
	}
}
