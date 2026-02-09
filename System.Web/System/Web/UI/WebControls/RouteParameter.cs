using System;
using System.ComponentModel;
using System.Data;
using System.Web.Routing;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004BD RID: 1213
	[DefaultProperty("RouteKey")]
	public class RouteParameter : Parameter
	{
		// Token: 0x06003C8A RID: 15498 RVA: 0x00090BF8 File Offset: 0x0008EDF8
		public RouteParameter()
		{
		}

		// Token: 0x06003C8B RID: 15499 RVA: 0x000C433D File Offset: 0x000C253D
		public RouteParameter(string name, string routeKey) : base(name)
		{
			this.RouteKey = routeKey;
		}

		// Token: 0x06003C8C RID: 15500 RVA: 0x000C434D File Offset: 0x000C254D
		public RouteParameter(string name, DbType dbType, string routeKey) : base(name, dbType)
		{
			this.RouteKey = routeKey;
		}

		// Token: 0x06003C8D RID: 15501 RVA: 0x000C435E File Offset: 0x000C255E
		public RouteParameter(string name, TypeCode type, string routeKey) : base(name, type)
		{
			this.RouteKey = routeKey;
		}

		// Token: 0x06003C8E RID: 15502 RVA: 0x000C436F File Offset: 0x000C256F
		protected RouteParameter(RouteParameter original) : base(original)
		{
			this.RouteKey = original.RouteKey;
		}

		// Token: 0x170011AF RID: 4527
		// (get) Token: 0x06003C8F RID: 15503 RVA: 0x000C4384 File Offset: 0x000C2584
		// (set) Token: 0x06003C90 RID: 15504 RVA: 0x000C43B1 File Offset: 0x000C25B1
		[DefaultValue("")]
		[WebCategory("Parameter")]
		[WebSysDescription("RouteParameter_RouteKey")]
		public string RouteKey
		{
			get
			{
				object obj = base.ViewState["RouteKey"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				if (this.RouteKey != value)
				{
					base.ViewState["RouteKey"] = value;
					base.OnParameterChanged();
				}
			}
		}

		// Token: 0x06003C91 RID: 15505 RVA: 0x000C43D8 File Offset: 0x000C25D8
		protected override Parameter Clone()
		{
			return new RouteParameter(this);
		}

		// Token: 0x06003C92 RID: 15506 RVA: 0x000C43E0 File Offset: 0x000C25E0
		protected internal override object Evaluate(HttpContext context, Control control)
		{
			if (context == null || context.Request == null || control == null)
			{
				return null;
			}
			RouteData routeData = control.Page.RouteData;
			if (routeData == null)
			{
				return null;
			}
			return routeData.Values[this.RouteKey];
		}
	}
}
