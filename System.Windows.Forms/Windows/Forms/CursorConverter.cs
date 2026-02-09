using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.IO;
using System.Reflection;

namespace System.Windows.Forms
{
	// Token: 0x02000167 RID: 359
	public class CursorConverter : TypeConverter
	{
		// Token: 0x060010B6 RID: 4278 RVA: 0x0003B59B File Offset: 0x0003979B
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || sourceType == typeof(byte[]) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x060010B7 RID: 4279 RVA: 0x0003B5CB File Offset: 0x000397CB
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || destinationType == typeof(byte[]) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x060010B8 RID: 4280 RVA: 0x0003B5FC File Offset: 0x000397FC
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value is string)
			{
				string b = ((string)value).Trim();
				foreach (PropertyInfo propertyInfo in this.GetProperties())
				{
					if (string.Equals(propertyInfo.Name, b, StringComparison.OrdinalIgnoreCase))
					{
						object[] index = null;
						return propertyInfo.GetValue(null, index);
					}
				}
			}
			if (value is byte[])
			{
				MemoryStream stream = new MemoryStream((byte[])value);
				return new Cursor(stream);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x060010B9 RID: 4281 RVA: 0x0003B678 File Offset: 0x00039878
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType == typeof(string) && value != null)
			{
				PropertyInfo[] properties = this.GetProperties();
				int num = -1;
				for (int i = 0; i < properties.Length; i++)
				{
					PropertyInfo propertyInfo = properties[i];
					object[] index = null;
					Cursor cursor = (Cursor)propertyInfo.GetValue(null, index);
					if (cursor == (Cursor)value)
					{
						if (cursor == value)
						{
							return propertyInfo.Name;
						}
						num = i;
					}
				}
				if (num != -1)
				{
					return properties[num].Name;
				}
				throw new FormatException(SR.GetString("CursorCannotCovertToString"));
			}
			else
			{
				if (destinationType == typeof(InstanceDescriptor) && value is Cursor)
				{
					PropertyInfo[] properties2 = this.GetProperties();
					foreach (PropertyInfo propertyInfo2 in properties2)
					{
						if (propertyInfo2.GetValue(null, null) == value)
						{
							return new InstanceDescriptor(propertyInfo2, null);
						}
					}
				}
				if (!(destinationType == typeof(byte[])))
				{
					return base.ConvertTo(context, culture, value, destinationType);
				}
				if (value != null)
				{
					MemoryStream memoryStream = new MemoryStream();
					Cursor cursor2 = (Cursor)value;
					cursor2.SavePicture(memoryStream);
					memoryStream.Close();
					return memoryStream.ToArray();
				}
				return new byte[0];
			}
		}

		// Token: 0x060010BA RID: 4282 RVA: 0x0003B7BD File Offset: 0x000399BD
		private PropertyInfo[] GetProperties()
		{
			return typeof(Cursors).GetProperties(BindingFlags.Static | BindingFlags.Public);
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x0003B7D0 File Offset: 0x000399D0
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			if (this.values == null)
			{
				ArrayList arrayList = new ArrayList();
				foreach (PropertyInfo propertyInfo in this.GetProperties())
				{
					object[] index = null;
					arrayList.Add(propertyInfo.GetValue(null, index));
				}
				this.values = new TypeConverter.StandardValuesCollection(arrayList.ToArray());
			}
			return this.values;
		}

		// Token: 0x060010BC RID: 4284 RVA: 0x0000E244 File Offset: 0x0000C444
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x040008A1 RID: 2209
		private TypeConverter.StandardValuesCollection values;
	}
}
