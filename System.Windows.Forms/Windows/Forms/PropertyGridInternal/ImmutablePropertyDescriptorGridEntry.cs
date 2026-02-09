using System;
using System.Collections;
using System.ComponentModel;
using System.Reflection;

namespace System.Windows.Forms.PropertyGridInternal
{
	// Token: 0x0200048C RID: 1164
	internal class ImmutablePropertyDescriptorGridEntry : PropertyDescriptorGridEntry
	{
		// Token: 0x06004E66 RID: 20070 RVA: 0x00141BD2 File Offset: 0x0013FDD2
		internal ImmutablePropertyDescriptorGridEntry(PropertyGrid ownerGrid, GridEntry peParent, PropertyDescriptor propInfo, bool hide) : base(ownerGrid, peParent, propInfo, hide)
		{
		}

		// Token: 0x1700136A RID: 4970
		// (get) Token: 0x06004E67 RID: 20071 RVA: 0x00141BDF File Offset: 0x0013FDDF
		internal override bool IsPropertyReadOnly
		{
			get
			{
				return this.ShouldRenderReadOnly;
			}
		}

		// Token: 0x1700136B RID: 4971
		// (get) Token: 0x06004E68 RID: 20072 RVA: 0x00141BE7 File Offset: 0x0013FDE7
		// (set) Token: 0x06004E69 RID: 20073 RVA: 0x00141BF0 File Offset: 0x0013FDF0
		public override object PropertyValue
		{
			get
			{
				return base.PropertyValue;
			}
			set
			{
				object valueOwner = this.GetValueOwner();
				GridEntry instanceParentGridEntry = this.InstanceParentGridEntry;
				TypeConverter typeConverter = instanceParentGridEntry.TypeConverter;
				PropertyDescriptorCollection properties = typeConverter.GetProperties(instanceParentGridEntry, valueOwner);
				IDictionary dictionary = new Hashtable(properties.Count);
				object obj = null;
				for (int i = 0; i < properties.Count; i++)
				{
					if (this.propertyInfo.Name != null && this.propertyInfo.Name.Equals(properties[i].Name))
					{
						dictionary[properties[i].Name] = value;
					}
					else
					{
						dictionary[properties[i].Name] = properties[i].GetValue(valueOwner);
					}
				}
				try
				{
					obj = typeConverter.CreateInstance(instanceParentGridEntry, dictionary);
				}
				catch (Exception ex)
				{
					if (string.IsNullOrEmpty(ex.Message))
					{
						throw new TargetInvocationException(SR.GetString("ExceptionCreatingObject", new object[]
						{
							this.InstanceParentGridEntry.PropertyType.FullName,
							ex.ToString()
						}), ex);
					}
					throw;
				}
				if (obj != null)
				{
					instanceParentGridEntry.PropertyValue = obj;
				}
			}
		}

		// Token: 0x06004E6A RID: 20074 RVA: 0x00141D18 File Offset: 0x0013FF18
		internal override bool NotifyValueGivenParent(object obj, int type)
		{
			return this.ParentGridEntry.NotifyValue(type);
		}

		// Token: 0x1700136C RID: 4972
		// (get) Token: 0x06004E6B RID: 20075 RVA: 0x00141D26 File Offset: 0x0013FF26
		public override bool ShouldRenderReadOnly
		{
			get
			{
				return this.InstanceParentGridEntry.ShouldRenderReadOnly;
			}
		}

		// Token: 0x1700136D RID: 4973
		// (get) Token: 0x06004E6C RID: 20076 RVA: 0x00141D34 File Offset: 0x0013FF34
		private GridEntry InstanceParentGridEntry
		{
			get
			{
				GridEntry parentGridEntry = this.ParentGridEntry;
				if (parentGridEntry is CategoryGridEntry)
				{
					parentGridEntry = parentGridEntry.ParentGridEntry;
				}
				return parentGridEntry;
			}
		}
	}
}
