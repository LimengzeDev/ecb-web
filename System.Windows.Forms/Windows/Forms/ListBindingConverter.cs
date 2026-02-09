using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace System.Windows.Forms
{
	// Token: 0x020002BA RID: 698
	public class ListBindingConverter : TypeConverter
	{
		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x0600286B RID: 10347 RVA: 0x000BCAA0 File Offset: 0x000BACA0
		private static Type[] ConstructorParamaterTypes
		{
			get
			{
				if (ListBindingConverter.ctorTypes == null)
				{
					ListBindingConverter.ctorTypes = new Type[]
					{
						typeof(string),
						typeof(object),
						typeof(string),
						typeof(bool),
						typeof(DataSourceUpdateMode),
						typeof(object),
						typeof(string),
						typeof(IFormatProvider)
					};
				}
				return ListBindingConverter.ctorTypes;
			}
		}

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x0600286C RID: 10348 RVA: 0x000BCB2C File Offset: 0x000BAD2C
		private static string[] ConstructorParameterProperties
		{
			get
			{
				if (ListBindingConverter.ctorParamProps == null)
				{
					ListBindingConverter.ctorParamProps = new string[]
					{
						null,
						null,
						null,
						"FormattingEnabled",
						"DataSourceUpdateMode",
						"NullValue",
						"FormatString",
						"FormatInfo"
					};
				}
				return ListBindingConverter.ctorParamProps;
			}
		}

		// Token: 0x0600286D RID: 10349 RVA: 0x0001F9D0 File Offset: 0x0001DBD0
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x0600286E RID: 10350 RVA: 0x000BCB78 File Offset: 0x000BAD78
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType == typeof(InstanceDescriptor) && value is Binding)
			{
				Binding b = (Binding)value;
				return this.GetInstanceDescriptorFromValues(b);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x0600286F RID: 10351 RVA: 0x000BCBD0 File Offset: 0x000BADD0
		public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
		{
			object result;
			try
			{
				result = new Binding((string)propertyValues["PropertyName"], propertyValues["DataSource"], (string)propertyValues["DataMember"]);
			}
			catch (InvalidCastException innerException)
			{
				throw new ArgumentException(SR.GetString("PropertyValueInvalidEntry"), innerException);
			}
			catch (NullReferenceException innerException2)
			{
				throw new ArgumentException(SR.GetString("PropertyValueInvalidEntry"), innerException2);
			}
			return result;
		}

		// Token: 0x06002870 RID: 10352 RVA: 0x0000E244 File Offset: 0x0000C444
		public override bool GetCreateInstanceSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x06002871 RID: 10353 RVA: 0x000BCC54 File Offset: 0x000BAE54
		private InstanceDescriptor GetInstanceDescriptorFromValues(Binding b)
		{
			b.FormattingEnabled = true;
			bool isComplete = true;
			int num = ListBindingConverter.ConstructorParameterProperties.Length - 1;
			while (num >= 0 && ListBindingConverter.ConstructorParameterProperties[num] != null)
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(b)[ListBindingConverter.ConstructorParameterProperties[num]];
				if (propertyDescriptor != null && propertyDescriptor.ShouldSerializeValue(b))
				{
					break;
				}
				num--;
			}
			Type[] array = new Type[num + 1];
			Array.Copy(ListBindingConverter.ConstructorParamaterTypes, 0, array, 0, array.Length);
			ConstructorInfo constructor = typeof(Binding).GetConstructor(array);
			if (constructor == null)
			{
				isComplete = false;
				constructor = typeof(Binding).GetConstructor(new Type[]
				{
					typeof(string),
					typeof(object),
					typeof(string)
				});
			}
			object[] array2 = new object[array.Length];
			for (int i = 0; i < array2.Length; i++)
			{
				object obj;
				switch (i)
				{
				case 0:
					obj = b.PropertyName;
					break;
				case 1:
					obj = b.BindToObject.DataSource;
					break;
				case 2:
					obj = b.BindToObject.BindingMemberInfo.BindingMember;
					break;
				default:
					obj = TypeDescriptor.GetProperties(b)[ListBindingConverter.ConstructorParameterProperties[i]].GetValue(b);
					break;
				}
				array2[i] = obj;
			}
			return new InstanceDescriptor(constructor, array2, isComplete);
		}

		// Token: 0x0400119F RID: 4511
		private static Type[] ctorTypes;

		// Token: 0x040011A0 RID: 4512
		private static string[] ctorParamProps;
	}
}
