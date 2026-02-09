using System;
using System.Net.Http.Formatting;
using System.Web.Http.ModelBinding;

namespace System.Web.Http.Controllers
{
	// Token: 0x02000015 RID: 21
	public sealed class HttpControllerSettings
	{
		// Token: 0x06000080 RID: 128 RVA: 0x0000459A File Offset: 0x0000279A
		public HttpControllerSettings(HttpConfiguration configuration)
		{
			if (configuration == null)
			{
				throw Error.ArgumentNull("configuration");
			}
			this._configuration = configuration;
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000081 RID: 129 RVA: 0x000045B7 File Offset: 0x000027B7
		public MediaTypeFormatterCollection Formatters
		{
			get
			{
				if (this._formatters == null)
				{
					this._formatters = new MediaTypeFormatterCollection(this._configuration.Formatters);
				}
				return this._formatters;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000082 RID: 130 RVA: 0x000045E0 File Offset: 0x000027E0
		public ParameterBindingRulesCollection ParameterBindingRules
		{
			get
			{
				if (this._parameterBindingRules == null)
				{
					this._parameterBindingRules = new ParameterBindingRulesCollection();
					foreach (Func<HttpParameterDescriptor, HttpParameterBinding> item in this._configuration.ParameterBindingRules)
					{
						this._parameterBindingRules.Add(item);
					}
				}
				return this._parameterBindingRules;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00004650 File Offset: 0x00002850
		public ServicesContainer Services
		{
			get
			{
				if (this._services == null)
				{
					this._services = new ControllerServices(this._configuration.Services);
				}
				return this._services;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00004676 File Offset: 0x00002876
		internal bool IsFormatterCollectionInitialized
		{
			get
			{
				return this._formatters != null;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00004684 File Offset: 0x00002884
		internal bool IsParameterBindingRuleCollectionInitialized
		{
			get
			{
				return this._parameterBindingRules != null;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00004692 File Offset: 0x00002892
		internal bool IsServiceCollectionInitialized
		{
			get
			{
				return this._services != null;
			}
		}

		// Token: 0x04000017 RID: 23
		private MediaTypeFormatterCollection _formatters;

		// Token: 0x04000018 RID: 24
		private ParameterBindingRulesCollection _parameterBindingRules;

		// Token: 0x04000019 RID: 25
		private ServicesContainer _services;

		// Token: 0x0400001A RID: 26
		private HttpConfiguration _configuration;
	}
}
