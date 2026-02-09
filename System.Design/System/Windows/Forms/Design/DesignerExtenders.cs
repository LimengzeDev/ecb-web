using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002D5 RID: 725
	internal class DesignerExtenders
	{
		// Token: 0x06001CCB RID: 7371 RVA: 0x000AD9F8 File Offset: 0x000ABBF8
		public DesignerExtenders(IExtenderProviderService ex)
		{
			this.extenderService = ex;
			if (this.providers == null)
			{
				this.providers = new IExtenderProvider[]
				{
					new DesignerExtenders.NameExtenderProvider(),
					new DesignerExtenders.NameInheritedExtenderProvider()
				};
			}
			for (int i = 0; i < this.providers.Length; i++)
			{
				ex.AddExtenderProvider(this.providers[i]);
			}
		}

		// Token: 0x06001CCC RID: 7372 RVA: 0x000ADA58 File Offset: 0x000ABC58
		public void Dispose()
		{
			if (this.extenderService != null && this.providers != null)
			{
				for (int i = 0; i < this.providers.Length; i++)
				{
					this.extenderService.RemoveExtenderProvider(this.providers[i]);
				}
				this.providers = null;
				this.extenderService = null;
			}
		}

		// Token: 0x04001712 RID: 5906
		private IExtenderProvider[] providers;

		// Token: 0x04001713 RID: 5907
		private IExtenderProviderService extenderService;

		// Token: 0x0200056B RID: 1387
		[ProvideProperty("Name", typeof(IComponent))]
		private class NameExtenderProvider : IExtenderProvider
		{
			// Token: 0x060031BB RID: 12731 RVA: 0x0000362F File Offset: 0x0000182F
			internal NameExtenderProvider()
			{
			}

			// Token: 0x060031BC RID: 12732 RVA: 0x0010E010 File Offset: 0x0010C210
			protected IComponent GetBaseComponent(object o)
			{
				if (this.baseComponent == null)
				{
					ISite site = ((IComponent)o).Site;
					if (site != null)
					{
						IDesignerHost designerHost = (IDesignerHost)site.GetService(typeof(IDesignerHost));
						if (designerHost != null)
						{
							this.baseComponent = designerHost.RootComponent;
						}
					}
				}
				return this.baseComponent;
			}

			// Token: 0x060031BD RID: 12733 RVA: 0x0010E060 File Offset: 0x0010C260
			public virtual bool CanExtend(object o)
			{
				IComponent component = this.GetBaseComponent(o);
				return component == o || TypeDescriptor.GetAttributes(o)[typeof(InheritanceAttribute)].Equals(InheritanceAttribute.NotInherited);
			}

			// Token: 0x060031BE RID: 12734 RVA: 0x0010E0A0 File Offset: 0x0010C2A0
			[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
			[ParenthesizePropertyName(true)]
			[MergableProperty(false)]
			[SRDescription("DesignerPropName")]
			[Category("Design")]
			public virtual string GetName(IComponent comp)
			{
				ISite site = comp.Site;
				if (site != null)
				{
					return site.Name;
				}
				return null;
			}

			// Token: 0x060031BF RID: 12735 RVA: 0x0010E0C0 File Offset: 0x0010C2C0
			public void SetName(IComponent comp, string newName)
			{
				ISite site = comp.Site;
				if (site != null)
				{
					site.Name = newName;
				}
			}

			// Token: 0x04002139 RID: 8505
			private IComponent baseComponent;
		}

		// Token: 0x0200056C RID: 1388
		private class NameInheritedExtenderProvider : DesignerExtenders.NameExtenderProvider
		{
			// Token: 0x060031C0 RID: 12736 RVA: 0x0010E0DE File Offset: 0x0010C2DE
			internal NameInheritedExtenderProvider()
			{
			}

			// Token: 0x060031C1 RID: 12737 RVA: 0x0010E0E8 File Offset: 0x0010C2E8
			public override bool CanExtend(object o)
			{
				IComponent baseComponent = base.GetBaseComponent(o);
				return baseComponent != o && !TypeDescriptor.GetAttributes(o)[typeof(InheritanceAttribute)].Equals(InheritanceAttribute.NotInherited);
			}

			// Token: 0x060031C2 RID: 12738 RVA: 0x0010E127 File Offset: 0x0010C327
			[ReadOnly(true)]
			public override string GetName(IComponent comp)
			{
				return base.GetName(comp);
			}
		}
	}
}
