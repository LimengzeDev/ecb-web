using System;
using System.Web.Util;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005B0 RID: 1456
	public sealed class WebPartUserCapability
	{
		// Token: 0x060049B3 RID: 18867 RVA: 0x000F4CDC File Offset: 0x000F2EDC
		public WebPartUserCapability(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("name");
			}
			this._name = name;
		}

		// Token: 0x170015A0 RID: 5536
		// (get) Token: 0x060049B4 RID: 18868 RVA: 0x000F4CFE File Offset: 0x000F2EFE
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x060049B5 RID: 18869 RVA: 0x000F4D08 File Offset: 0x000F2F08
		public override bool Equals(object o)
		{
			if (o == this)
			{
				return true;
			}
			WebPartUserCapability webPartUserCapability = o as WebPartUserCapability;
			return webPartUserCapability != null && webPartUserCapability.Name == this.Name;
		}

		// Token: 0x060049B6 RID: 18870 RVA: 0x000F4D38 File Offset: 0x000F2F38
		public override int GetHashCode()
		{
			return this._name.GetHashCode();
		}

		// Token: 0x040027B2 RID: 10162
		private string _name;
	}
}
