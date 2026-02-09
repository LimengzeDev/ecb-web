using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200050D RID: 1293
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class ArrayConverter : CollectionConverter
	{
		// Token: 0x0600310D RID: 12557 RVA: 0x000DE204 File Offset: 0x000DC404
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType == typeof(string) && value is Array)
			{
				return SR.GetString("ArrayConverterText", new object[]
				{
					value.GetType().Name
				});
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x0600310E RID: 12558 RVA: 0x000DE26C File Offset: 0x000DC46C
		public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
		{
			PropertyDescriptor[] array = null;
			if (value.GetType().IsArray)
			{
				Array array2 = (Array)value;
				int length = array2.GetLength(0);
				array = new PropertyDescriptor[length];
				Type type = value.GetType();
				Type elementType = type.GetElementType();
				for (int i = 0; i < length; i++)
				{
					array[i] = new ArrayConverter.ArrayPropertyDescriptor(type, elementType, i);
				}
			}
			return new PropertyDescriptorCollection(array);
		}

		// Token: 0x0600310F RID: 12559 RVA: 0x000DE2D1 File Offset: 0x000DC4D1
		public override bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x0200088A RID: 2186
		private class ArrayPropertyDescriptor : TypeConverter.SimplePropertyDescriptor
		{
			// Token: 0x0600455C RID: 17756 RVA: 0x00120DA0 File Offset: 0x0011EFA0
			public ArrayPropertyDescriptor(Type arrayType, Type elementType, int index) : base(arrayType, "[" + index + "]", elementType, null)
			{
				this.index = index;
			}

			// Token: 0x0600455D RID: 17757 RVA: 0x00120DC8 File Offset: 0x0011EFC8
			public override object GetValue(object instance)
			{
				if (instance is Array)
				{
					Array array = (Array)instance;
					if (array.GetLength(0) > this.index)
					{
						return array.GetValue(this.index);
					}
				}
				return null;
			}

			// Token: 0x0600455E RID: 17758 RVA: 0x00120E04 File Offset: 0x0011F004
			public override void SetValue(object instance, object value)
			{
				if (instance is Array)
				{
					Array array = (Array)instance;
					if (array.GetLength(0) > this.index)
					{
						array.SetValue(value, this.index);
					}
					this.OnValueChanged(instance, EventArgs.Empty);
				}
			}

			// Token: 0x040037A0 RID: 14240
			private int index;
		}
	}
}
