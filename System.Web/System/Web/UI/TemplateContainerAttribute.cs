using System;
using System.ComponentModel;

namespace System.Web.UI
{
	// Token: 0x0200030A RID: 778
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class TemplateContainerAttribute : Attribute
	{
		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x060023F8 RID: 9208 RVA: 0x000758AD File Offset: 0x00073AAD
		public BindingDirection BindingDirection
		{
			get
			{
				return this._bindingDirection;
			}
		}

		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x060023F9 RID: 9209 RVA: 0x000758B5 File Offset: 0x00073AB5
		public Type ContainerType
		{
			get
			{
				return this._containerType;
			}
		}

		// Token: 0x060023FA RID: 9210 RVA: 0x000758BD File Offset: 0x00073ABD
		public TemplateContainerAttribute(Type containerType) : this(containerType, BindingDirection.OneWay)
		{
		}

		// Token: 0x060023FB RID: 9211 RVA: 0x000758C7 File Offset: 0x00073AC7
		public TemplateContainerAttribute(Type containerType, BindingDirection bindingDirection)
		{
			this._containerType = containerType;
			this._bindingDirection = bindingDirection;
		}

		// Token: 0x04001CDC RID: 7388
		private Type _containerType;

		// Token: 0x04001CDD RID: 7389
		private BindingDirection _bindingDirection;
	}
}
