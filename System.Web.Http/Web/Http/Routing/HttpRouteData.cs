using System;
using System.Collections.Generic;

namespace System.Web.Http.Routing
{
	// Token: 0x02000076 RID: 118
	public class HttpRouteData : IHttpRouteData
	{
		// Token: 0x06000288 RID: 648 RVA: 0x0000B000 File Offset: 0x00009200
		public HttpRouteData(IHttpRoute route) : this(route, new HttpRouteValueDictionary())
		{
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000B00E File Offset: 0x0000920E
		public HttpRouteData(IHttpRoute route, HttpRouteValueDictionary values)
		{
			if (route == null)
			{
				throw Error.ArgumentNull("route");
			}
			if (values == null)
			{
				throw Error.ArgumentNull("values");
			}
			this._route = route;
			this._values = values;
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600028A RID: 650 RVA: 0x0000B040 File Offset: 0x00009240
		public IHttpRoute Route
		{
			get
			{
				return this._route;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600028B RID: 651 RVA: 0x0000B048 File Offset: 0x00009248
		public IDictionary<string, object> Values
		{
			get
			{
				return this._values;
			}
		}

		// Token: 0x040000B4 RID: 180
		private IHttpRoute _route;

		// Token: 0x040000B5 RID: 181
		private IDictionary<string, object> _values;
	}
}
