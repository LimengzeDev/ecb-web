using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Web.UI.Design
{
	// Token: 0x02000033 RID: 51
	public abstract class DesignerObject : IServiceProvider
	{
		// Token: 0x060001AB RID: 427 RVA: 0x0000CC27 File Offset: 0x0000AE27
		protected DesignerObject(ControlDesigner designer, string name)
		{
			if (designer == null)
			{
				throw new ArgumentNullException("designer");
			}
			if (name == null || name.Length == 0)
			{
				throw new ArgumentNullException("name");
			}
			this._designer = designer;
			this._name = name;
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001AC RID: 428 RVA: 0x0000CC61 File Offset: 0x0000AE61
		public ControlDesigner Designer
		{
			get
			{
				return this._designer;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001AD RID: 429 RVA: 0x0000CC69 File Offset: 0x0000AE69
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001AE RID: 430 RVA: 0x0000CC71 File Offset: 0x0000AE71
		public IDictionary Properties
		{
			get
			{
				if (this._properties == null)
				{
					this._properties = new HybridDictionary();
				}
				return this._properties;
			}
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000CC8C File Offset: 0x0000AE8C
		protected object GetService(Type serviceType)
		{
			IServiceProvider site = this._designer.Component.Site;
			if (site != null)
			{
				return site.GetService(serviceType);
			}
			return null;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000CCB6 File Offset: 0x0000AEB6
		object IServiceProvider.GetService(Type serviceType)
		{
			return this.GetService(serviceType);
		}

		// Token: 0x04000120 RID: 288
		private ControlDesigner _designer;

		// Token: 0x04000121 RID: 289
		private string _name;

		// Token: 0x04000122 RID: 290
		private IDictionary _properties;
	}
}
