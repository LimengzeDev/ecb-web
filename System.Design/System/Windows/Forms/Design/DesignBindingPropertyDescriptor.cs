using System;
using System.ComponentModel;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002CF RID: 719
	internal class DesignBindingPropertyDescriptor : PropertyDescriptor
	{
		// Token: 0x06001C82 RID: 7298 RVA: 0x000AC178 File Offset: 0x000AA378
		internal DesignBindingPropertyDescriptor(PropertyDescriptor property, Attribute[] attrs, bool readOnly) : base(property.Name, attrs)
		{
			this.property = property;
			this.readOnly = readOnly;
			if (base.AttributeArray != null && base.AttributeArray.Length != 0)
			{
				Attribute[] array = new Attribute[this.AttributeArray.Length + 2];
				this.AttributeArray.CopyTo(array, 0);
				array[this.AttributeArray.Length - 1] = NotifyParentPropertyAttribute.Yes;
				array[this.AttributeArray.Length] = RefreshPropertiesAttribute.Repaint;
				base.AttributeArray = array;
				return;
			}
			base.AttributeArray = new Attribute[]
			{
				NotifyParentPropertyAttribute.Yes,
				RefreshPropertiesAttribute.Repaint
			};
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06001C83 RID: 7299 RVA: 0x0008BF2B File Offset: 0x0008A12B
		public override Type ComponentType
		{
			get
			{
				return typeof(ControlBindingsCollection);
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06001C84 RID: 7300 RVA: 0x000AC212 File Offset: 0x000AA412
		public override TypeConverter Converter
		{
			get
			{
				return DesignBindingPropertyDescriptor.designBindingConverter;
			}
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x06001C85 RID: 7301 RVA: 0x000AC219 File Offset: 0x000AA419
		public override bool IsReadOnly
		{
			get
			{
				return this.readOnly;
			}
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06001C86 RID: 7302 RVA: 0x000AC221 File Offset: 0x000AA421
		public override Type PropertyType
		{
			get
			{
				return typeof(DesignBinding);
			}
		}

		// Token: 0x06001C87 RID: 7303 RVA: 0x000AC22D File Offset: 0x000AA42D
		public override bool CanResetValue(object component)
		{
			return !DesignBindingPropertyDescriptor.GetBinding((ControlBindingsCollection)component, this.property).IsNull;
		}

		// Token: 0x06001C88 RID: 7304 RVA: 0x000AC248 File Offset: 0x000AA448
		public override object GetValue(object component)
		{
			return DesignBindingPropertyDescriptor.GetBinding((ControlBindingsCollection)component, this.property);
		}

		// Token: 0x06001C89 RID: 7305 RVA: 0x000AC25B File Offset: 0x000AA45B
		public override void ResetValue(object component)
		{
			DesignBindingPropertyDescriptor.SetBinding((ControlBindingsCollection)component, this.property, DesignBinding.Null);
		}

		// Token: 0x06001C8A RID: 7306 RVA: 0x000AC273 File Offset: 0x000AA473
		public override void SetValue(object component, object value)
		{
			DesignBindingPropertyDescriptor.SetBinding((ControlBindingsCollection)component, this.property, (DesignBinding)value);
			this.OnValueChanged(component, EventArgs.Empty);
		}

		// Token: 0x06001C8B RID: 7307 RVA: 0x00004443 File Offset: 0x00002643
		public override bool ShouldSerializeValue(object component)
		{
			return false;
		}

		// Token: 0x06001C8C RID: 7308 RVA: 0x000AC298 File Offset: 0x000AA498
		private static void SetBinding(ControlBindingsCollection bindings, PropertyDescriptor property, DesignBinding designBinding)
		{
			if (designBinding == null)
			{
				return;
			}
			Binding binding = bindings[property.Name];
			if (binding != null)
			{
				bindings.Remove(binding);
			}
			if (!designBinding.IsNull)
			{
				bindings.Add(property.Name, designBinding.DataSource, designBinding.DataMember);
			}
		}

		// Token: 0x06001C8D RID: 7309 RVA: 0x000AC2E4 File Offset: 0x000AA4E4
		private static DesignBinding GetBinding(ControlBindingsCollection bindings, PropertyDescriptor property)
		{
			Binding binding = bindings[property.Name];
			if (binding == null)
			{
				return DesignBinding.Null;
			}
			return new DesignBinding(binding.DataSource, binding.BindingMemberInfo.BindingMember);
		}

		// Token: 0x040016EF RID: 5871
		private static TypeConverter designBindingConverter = new DesignBindingConverter();

		// Token: 0x040016F0 RID: 5872
		private PropertyDescriptor property;

		// Token: 0x040016F1 RID: 5873
		private bool readOnly;
	}
}
