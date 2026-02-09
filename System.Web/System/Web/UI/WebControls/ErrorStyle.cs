using System;
using System.ComponentModel;
using System.Drawing;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003F2 RID: 1010
	internal sealed class ErrorStyle : Style, ICustomTypeDescriptor
	{
		// Token: 0x060030BA RID: 12474 RVA: 0x0009EB3F File Offset: 0x0009CD3F
		public ErrorStyle()
		{
			base.ForeColor = Color.Red;
		}

		// Token: 0x060030BB RID: 12475 RVA: 0x0009EB52 File Offset: 0x0009CD52
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return TypeDescriptor.GetAttributes(this, true);
		}

		// Token: 0x060030BC RID: 12476 RVA: 0x0009EB5B File Offset: 0x0009CD5B
		string ICustomTypeDescriptor.GetClassName()
		{
			return TypeDescriptor.GetClassName(this, true);
		}

		// Token: 0x060030BD RID: 12477 RVA: 0x0009EB64 File Offset: 0x0009CD64
		string ICustomTypeDescriptor.GetComponentName()
		{
			return TypeDescriptor.GetComponentName(this, true);
		}

		// Token: 0x060030BE RID: 12478 RVA: 0x0009EB6D File Offset: 0x0009CD6D
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return TypeDescriptor.GetConverter(this, true);
		}

		// Token: 0x060030BF RID: 12479 RVA: 0x0009EB76 File Offset: 0x0009CD76
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return TypeDescriptor.GetDefaultEvent(this, true);
		}

		// Token: 0x060030C0 RID: 12480 RVA: 0x0009EB7F File Offset: 0x0009CD7F
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return TypeDescriptor.GetDefaultProperty(this, true);
		}

		// Token: 0x060030C1 RID: 12481 RVA: 0x0009EB88 File Offset: 0x0009CD88
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return TypeDescriptor.GetEditor(this, editorBaseType, true);
		}

		// Token: 0x060030C2 RID: 12482 RVA: 0x0009EB92 File Offset: 0x0009CD92
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return TypeDescriptor.GetEvents(this, true);
		}

		// Token: 0x060030C3 RID: 12483 RVA: 0x0009EB9B File Offset: 0x0009CD9B
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
		{
			return TypeDescriptor.GetEvents(this, attributes, true);
		}

		// Token: 0x060030C4 RID: 12484 RVA: 0x0009EBA5 File Offset: 0x0009CDA5
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return ((ICustomTypeDescriptor)this).GetProperties(null);
		}

		// Token: 0x060030C5 RID: 12485 RVA: 0x0009EBB0 File Offset: 0x0009CDB0
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(base.GetType(), attributes);
			PropertyDescriptor[] array = new PropertyDescriptor[properties.Count];
			PropertyDescriptor propertyDescriptor = properties["ForeColor"];
			for (int i = 0; i < properties.Count; i++)
			{
				PropertyDescriptor propertyDescriptor2 = properties[i];
				if (propertyDescriptor2 == propertyDescriptor)
				{
					array[i] = TypeDescriptor.CreateProperty(base.GetType(), propertyDescriptor2, new Attribute[]
					{
						new DefaultValueAttribute(typeof(Color), "Red")
					});
				}
				else
				{
					array[i] = propertyDescriptor2;
				}
			}
			return new PropertyDescriptorCollection(array, true);
		}

		// Token: 0x060030C6 RID: 12486 RVA: 0x00004441 File Offset: 0x00002641
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			return this;
		}
	}
}
