using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x02000411 RID: 1041
	public class TreeViewImageIndexConverter : ImageIndexConverter
	{
		// Token: 0x170011DA RID: 4570
		// (get) Token: 0x0600475D RID: 18269 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		protected override bool IncludeNoneAsStandardValue
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600475E RID: 18270 RVA: 0x00130C04 File Offset: 0x0012EE04
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = value as string;
			if (text != null)
			{
				if (string.Compare(text, SR.GetString("toStringDefault"), true, culture) == 0)
				{
					return -1;
				}
				if (string.Compare(text, SR.GetString("toStringNone"), true, culture) == 0)
				{
					return -2;
				}
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x0600475F RID: 18271 RVA: 0x00130C5C File Offset: 0x0012EE5C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType == typeof(string) && value is int)
			{
				int num = (int)value;
				if (num == -1)
				{
					return SR.GetString("toStringDefault");
				}
				if (num == -2)
				{
					return SR.GetString("toStringNone");
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x06004760 RID: 18272 RVA: 0x00130CCC File Offset: 0x0012EECC
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				object obj = context.Instance;
				PropertyDescriptor propertyDescriptor = ImageListUtils.GetImageListProperty(context.PropertyDescriptor, ref obj);
				while (obj != null && propertyDescriptor == null)
				{
					PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(obj);
					foreach (object obj2 in properties)
					{
						PropertyDescriptor propertyDescriptor2 = (PropertyDescriptor)obj2;
						if (typeof(ImageList).IsAssignableFrom(propertyDescriptor2.PropertyType))
						{
							propertyDescriptor = propertyDescriptor2;
							break;
						}
					}
					if (propertyDescriptor == null)
					{
						PropertyDescriptor propertyDescriptor3 = properties[base.ParentImageListProperty];
						if (propertyDescriptor3 != null)
						{
							obj = propertyDescriptor3.GetValue(obj);
						}
						else
						{
							obj = null;
						}
					}
				}
				if (propertyDescriptor != null)
				{
					ImageList imageList = (ImageList)propertyDescriptor.GetValue(obj);
					if (imageList != null)
					{
						int num = imageList.Images.Count + 2;
						object[] array = new object[num];
						array[num - 2] = -1;
						array[num - 1] = -2;
						for (int i = 0; i < num - 2; i++)
						{
							array[i] = i;
						}
						return new TypeConverter.StandardValuesCollection(array);
					}
				}
			}
			return new TypeConverter.StandardValuesCollection(new object[]
			{
				-1,
				-2
			});
		}
	}
}
