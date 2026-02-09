using System;
using System.ComponentModel;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000367 RID: 871
	internal class PropertyGridSite : ISite, IServiceProvider
	{
		// Token: 0x060023CF RID: 9167 RVA: 0x000DFE06 File Offset: 0x000DE006
		public PropertyGridSite(IServiceProvider sp, IComponent comp)
		{
			this.sp = sp;
			this.comp = comp;
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x060023D0 RID: 9168 RVA: 0x000DFE1C File Offset: 0x000DE01C
		public IComponent Component
		{
			get
			{
				return this.comp;
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x060023D1 RID: 9169 RVA: 0x00003598 File Offset: 0x00001798
		public IContainer Container
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x060023D2 RID: 9170 RVA: 0x00004443 File Offset: 0x00002643
		public bool DesignMode
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x060023D3 RID: 9171 RVA: 0x00003598 File Offset: 0x00001798
		// (set) Token: 0x060023D4 RID: 9172 RVA: 0x00003937 File Offset: 0x00001B37
		public string Name
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x060023D5 RID: 9173 RVA: 0x000DFE24 File Offset: 0x000DE024
		public object GetService(Type t)
		{
			if (!this.inGetService && this.sp != null)
			{
				try
				{
					this.inGetService = true;
					return this.sp.GetService(t);
				}
				finally
				{
					this.inGetService = false;
				}
			}
			return null;
		}

		// Token: 0x04001A3B RID: 6715
		private IServiceProvider sp;

		// Token: 0x04001A3C RID: 6716
		private IComponent comp;

		// Token: 0x04001A3D RID: 6717
		private bool inGetService;
	}
}
