using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x02000282 RID: 642
	public class ImageKeyConverter : StringConverter
	{
		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x06002672 RID: 9842 RVA: 0x0000E244 File Offset: 0x0000C444
		protected virtual bool IncludeNoneAsStandardValue
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x06002673 RID: 9843 RVA: 0x000B5D83 File Offset: 0x000B3F83
		// (set) Token: 0x06002674 RID: 9844 RVA: 0x000B5D8B File Offset: 0x000B3F8B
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

		// Token: 0x06002675 RID: 9845 RVA: 0x000B5D94 File Offset: 0x000B3F94
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06002676 RID: 9846 RVA: 0x000B5DB2 File Offset: 0x000B3FB2
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value is string)
			{
				return (string)value;
			}
			if (value == null)
			{
				return "";
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06002677 RID: 9847 RVA: 0x000B5DD8 File Offset: 0x000B3FD8
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType == typeof(string) && value != null && value is string && ((string)value).Length == 0)
			{
				return SR.GetString("toStringNone");
			}
			if (destinationType == typeof(string) && value == null)
			{
				return SR.GetString("toStringNone");
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x06002678 RID: 9848 RVA: 0x000B5E5C File Offset: 0x000B405C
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
							array[count] = "";
						}
						else
						{
							array = new object[count];
						}
						StringCollection keys = imageList.Images.Keys;
						for (int i = 0; i < keys.Count; i++)
						{
							if (keys[i] != null && keys[i].Length != 0)
							{
								array[i] = keys[i];
							}
						}
						return new TypeConverter.StandardValuesCollection(array);
					}
				}
			}
			if (this.IncludeNoneAsStandardValue)
			{
				return new TypeConverter.StandardValuesCollection(new object[]
				{
					""
				});
			}
			return new TypeConverter.StandardValuesCollection(new object[0]);
		}

		// Token: 0x06002679 RID: 9849 RVA: 0x0000E244 File Offset: 0x0000C444
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x0600267A RID: 9850 RVA: 0x0000E244 File Offset: 0x0000C444
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x04001036 RID: 4150
		private string parentImageListProperty = "Parent";
	}
}
