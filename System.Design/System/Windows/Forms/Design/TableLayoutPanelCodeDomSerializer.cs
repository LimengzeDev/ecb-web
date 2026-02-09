using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200033F RID: 831
	internal class TableLayoutPanelCodeDomSerializer : CodeDomSerializer
	{
		// Token: 0x060020B0 RID: 8368 RVA: 0x000C68C4 File Offset: 0x000C4AC4
		public override object Deserialize(IDesignerSerializationManager manager, object codeObject)
		{
			return this.GetBaseSerializer(manager).Deserialize(manager, codeObject);
		}

		// Token: 0x060020B1 RID: 8369 RVA: 0x000C68D4 File Offset: 0x000C4AD4
		private CodeDomSerializer GetBaseSerializer(IDesignerSerializationManager manager)
		{
			return (CodeDomSerializer)manager.GetSerializer(typeof(TableLayoutPanel).BaseType, typeof(CodeDomSerializer));
		}

		// Token: 0x060020B2 RID: 8370 RVA: 0x000C68FC File Offset: 0x000C4AFC
		public override object Serialize(IDesignerSerializationManager manager, object value)
		{
			object result = this.GetBaseSerializer(manager).Serialize(manager, value);
			TableLayoutPanel tableLayoutPanel = value as TableLayoutPanel;
			if (tableLayoutPanel != null)
			{
				InheritanceAttribute inheritanceAttribute = (InheritanceAttribute)TypeDescriptor.GetAttributes(tableLayoutPanel)[typeof(InheritanceAttribute)];
				if (inheritanceAttribute == null || inheritanceAttribute.InheritanceLevel != InheritanceLevel.InheritedReadOnly)
				{
					IDesignerHost host = (IDesignerHost)manager.GetService(typeof(IDesignerHost));
					if (this.IsLocalizable(host))
					{
						PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(tableLayoutPanel)[TableLayoutPanelCodeDomSerializer.LayoutSettingsPropName];
						object obj = (propertyDescriptor != null) ? propertyDescriptor.GetValue(tableLayoutPanel) : null;
						if (obj != null)
						{
							string resourceName = manager.GetName(tableLayoutPanel) + "." + TableLayoutPanelCodeDomSerializer.LayoutSettingsPropName;
							base.SerializeResourceInvariant(manager, resourceName, obj);
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060020B3 RID: 8371 RVA: 0x000C69B8 File Offset: 0x000C4BB8
		private bool IsLocalizable(IDesignerHost host)
		{
			if (host != null)
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(host.RootComponent)["Localizable"];
				if (propertyDescriptor != null && propertyDescriptor.PropertyType == typeof(bool))
				{
					return (bool)propertyDescriptor.GetValue(host.RootComponent);
				}
			}
			return false;
		}

		// Token: 0x040018FB RID: 6395
		private static readonly string LayoutSettingsPropName = "LayoutSettings";
	}
}
