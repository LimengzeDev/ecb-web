using System;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace System.Web.Routing
{
	// Token: 0x0200014B RID: 331
	[TypeForwardedFrom("System.Web.Routing, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public class RouteData
	{
		// Token: 0x0600135B RID: 4955 RVA: 0x00038208 File Offset: 0x00036408
		public RouteData()
		{
		}

		// Token: 0x0600135C RID: 4956 RVA: 0x00038226 File Offset: 0x00036426
		public RouteData(RouteBase route, IRouteHandler routeHandler)
		{
			this.Route = route;
			this.RouteHandler = routeHandler;
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x0600135D RID: 4957 RVA: 0x00038252 File Offset: 0x00036452
		public RouteValueDictionary DataTokens
		{
			get
			{
				return this._dataTokens;
			}
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x0600135E RID: 4958 RVA: 0x0003825A File Offset: 0x0003645A
		// (set) Token: 0x0600135F RID: 4959 RVA: 0x00038262 File Offset: 0x00036462
		public RouteBase Route { get; set; }

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06001360 RID: 4960 RVA: 0x0003826B File Offset: 0x0003646B
		// (set) Token: 0x06001361 RID: 4961 RVA: 0x00038273 File Offset: 0x00036473
		public IRouteHandler RouteHandler
		{
			get
			{
				return this._routeHandler;
			}
			set
			{
				this._routeHandler = value;
			}
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06001362 RID: 4962 RVA: 0x0003827C File Offset: 0x0003647C
		public RouteValueDictionary Values
		{
			get
			{
				return this._values;
			}
		}

		// Token: 0x06001363 RID: 4963 RVA: 0x00038284 File Offset: 0x00036484
		public string GetRequiredString(string valueName)
		{
			object obj;
			if (this.Values.TryGetValue(valueName, out obj))
			{
				string text = obj as string;
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
			}
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SR.GetString("RouteData_RequiredValue"), new object[]
			{
				valueName
			}));
		}

		// Token: 0x040014D7 RID: 5335
		private IRouteHandler _routeHandler;

		// Token: 0x040014D8 RID: 5336
		private RouteValueDictionary _values = new RouteValueDictionary();

		// Token: 0x040014D9 RID: 5337
		private RouteValueDictionary _dataTokens = new RouteValueDictionary();
	}
}
