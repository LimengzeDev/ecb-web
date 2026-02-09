using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x02000281 RID: 641
	public class ImageIndexConverter : Int32Converter
	{
		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x06002669 RID: 9833 RVA: 0x0000E244 File Offset: 0x0000C444
		protected virtual bool IncludeNoneAsStandardValue
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x0600266A RID: 9834 RVA: 0x000B5B67 File Offset: 0x000B3D67
		// (set) Token: 0x0600266B RID: 9835 RVA: 0x000B5B6F File Offset: 0x000B3D6F
		internal string ParentImageListProperty
		{
			get
			{
				return this.parentImageListProperty;
			}
			set
			{
				this.parentImageListProperty = value;
			}
		}

		// Token: 0x0600266C RID: 9836 RVA: 0x000B5B78 File Offset: 0x000B3D78
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = value as string;
			if (text != null && string.Compare(text, SR.GetString("toStringNone"), true, culture) == 0)
			{
				return -1;
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x0600266D RID: 9837 RVA: 0x000B5BB4 File Offset: 0x000B3DB4
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType == typeof(string) && value is int && (int)value == -1)
			{
				return SR.GetString("toStringNone");
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x0600266E RID: 9838 RVA: 0x000B5C10 File Offset: 0x000B3E10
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
						PropertyDescriptor propertyDescriptor3 = properties[this.ParentImageListProperty];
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
						int count = imageList.Images.Count;
						object[] array;
						if (this.IncludeNoneAsStandardValue)
						{
							array = new object[count + 1];
							array[count] = -1;
						}
						else
						{
							array = new object[count];
						}
						for (int i = 0; i < count; i++)
						{
							array[i] = i;
						}
						return new TypeConverter.StandardValuesCollection(array);
					}
				}
			}
			if (this.IncludeNoneAsStandardValue)
			{
				return new TypeConverter.StandardValuesCollection(new object[]
				{
					-1
				});
			}
			return new TypeConverter.StandardValuesCollection(new object[0]);
		}

		// Token: 0x0600266F RID: 9839 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return false;
		}

		// Token: 0x06002670 RID: 9840 RVA: 0x0000E244 File Offset: 0x0000C444
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x04001035 RID: 4149
		private string parentImageListProperty = "Parent";
	}
}
