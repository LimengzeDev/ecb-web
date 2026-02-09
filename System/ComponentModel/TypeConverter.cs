using System;
using System.Collections;
using System.ComponentModel.Design.Serialization;
using System.Configuration;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x020005B0 RID: 1456
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class TypeConverter
	{
		// Token: 0x17000D2F RID: 3375
		// (get) Token: 0x0600362C RID: 13868 RVA: 0x000EBE4C File Offset: 0x000EA04C
		private static bool UseCompatibleTypeConversion
		{
			get
			{
				if (TypeConverter.firstLoadAppSetting)
				{
					object obj = TypeConverter.loadAppSettingLock;
					lock (obj)
					{
						if (TypeConverter.firstLoadAppSetting)
						{
							string text = ConfigurationManager.AppSettings["UseCompatibleTypeConverterBehavior"];
							try
							{
								if (!string.IsNullOrEmpty(text))
								{
									TypeConverter.useCompatibleTypeConversion = bool.Parse(text.Trim());
								}
							}
							catch
							{
								TypeConverter.useCompatibleTypeConversion = false;
							}
							TypeConverter.firstLoadAppSetting = false;
						}
					}
				}
				return TypeConverter.useCompatibleTypeConversion;
			}
		}

		// Token: 0x0600362D RID: 13869 RVA: 0x000EBEEC File Offset: 0x000EA0EC
		public bool CanConvertFrom(Type sourceType)
		{
			return this.CanConvertFrom(null, sourceType);
		}

		// Token: 0x0600362E RID: 13870 RVA: 0x000EBEF6 File Offset: 0x000EA0F6
		public virtual bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(InstanceDescriptor);
		}

		// Token: 0x0600362F RID: 13871 RVA: 0x000EBF0D File Offset: 0x000EA10D
		public bool CanConvertTo(Type destinationType)
		{
			return this.CanConvertTo(null, destinationType);
		}

		// Token: 0x06003630 RID: 13872 RVA: 0x000EBF17 File Offset: 0x000EA117
		public virtual bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string);
		}

		// Token: 0x06003631 RID: 13873 RVA: 0x000EBF29 File Offset: 0x000EA129
		public object ConvertFrom(object value)
		{
			return this.ConvertFrom(null, CultureInfo.CurrentCulture, value);
		}

		// Token: 0x06003632 RID: 13874 RVA: 0x000EBF38 File Offset: 0x000EA138
		public virtual object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			InstanceDescriptor instanceDescriptor = value as InstanceDescriptor;
			if (instanceDescriptor != null)
			{
				return instanceDescriptor.Invoke();
			}
			throw this.GetConvertFromException(value);
		}

		// Token: 0x06003633 RID: 13875 RVA: 0x000EBF5D File Offset: 0x000EA15D
		public object ConvertFromInvariantString(string text)
		{
			return this.ConvertFromString(null, CultureInfo.InvariantCulture, text);
		}

		// Token: 0x06003634 RID: 13876 RVA: 0x000EBF6C File Offset: 0x000EA16C
		public object ConvertFromInvariantString(ITypeDescriptorContext context, string text)
		{
			return this.ConvertFromString(context, CultureInfo.InvariantCulture, text);
		}

		// Token: 0x06003635 RID: 13877 RVA: 0x000EBF7B File Offset: 0x000EA17B
		public object ConvertFromString(string text)
		{
			return this.ConvertFrom(null, null, text);
		}

		// Token: 0x06003636 RID: 13878 RVA: 0x000EBF86 File Offset: 0x000EA186
		public object ConvertFromString(ITypeDescriptorContext context, string text)
		{
			return this.ConvertFrom(context, CultureInfo.CurrentCulture, text);
		}

		// Token: 0x06003637 RID: 13879 RVA: 0x000EBF95 File Offset: 0x000EA195
		public object ConvertFromString(ITypeDescriptorContext context, CultureInfo culture, string text)
		{
			return this.ConvertFrom(context, culture, text);
		}

		// Token: 0x06003638 RID: 13880 RVA: 0x000EBFA0 File Offset: 0x000EA1A0
		public object ConvertTo(object value, Type destinationType)
		{
			return this.ConvertTo(null, null, value, destinationType);
		}

		// Token: 0x06003639 RID: 13881 RVA: 0x000EBFAC File Offset: 0x000EA1AC
		public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (!(destinationType == typeof(string)))
			{
				throw this.GetConvertToException(value, destinationType);
			}
			if (value == null)
			{
				return string.Empty;
			}
			if (culture != null && culture != CultureInfo.CurrentCulture)
			{
				IFormattable formattable = value as IFormattable;
				if (formattable != null)
				{
					return formattable.ToString(null, culture);
				}
			}
			return value.ToString();
		}

		// Token: 0x0600363A RID: 13882 RVA: 0x000EC018 File Offset: 0x000EA218
		public string ConvertToInvariantString(object value)
		{
			return this.ConvertToString(null, CultureInfo.InvariantCulture, value);
		}

		// Token: 0x0600363B RID: 13883 RVA: 0x000EC027 File Offset: 0x000EA227
		public string ConvertToInvariantString(ITypeDescriptorContext context, object value)
		{
			return this.ConvertToString(context, CultureInfo.InvariantCulture, value);
		}

		// Token: 0x0600363C RID: 13884 RVA: 0x000EC036 File Offset: 0x000EA236
		public string ConvertToString(object value)
		{
			return (string)this.ConvertTo(null, CultureInfo.CurrentCulture, value, typeof(string));
		}

		// Token: 0x0600363D RID: 13885 RVA: 0x000EC054 File Offset: 0x000EA254
		public string ConvertToString(ITypeDescriptorContext context, object value)
		{
			return (string)this.ConvertTo(context, CultureInfo.CurrentCulture, value, typeof(string));
		}

		// Token: 0x0600363E RID: 13886 RVA: 0x000EC072 File Offset: 0x000EA272
		public string ConvertToString(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			return (string)this.ConvertTo(context, culture, value, typeof(string));
		}

		// Token: 0x0600363F RID: 13887 RVA: 0x000EC08C File Offset: 0x000EA28C
		public object CreateInstance(IDictionary propertyValues)
		{
			return this.CreateInstance(null, propertyValues);
		}

		// Token: 0x06003640 RID: 13888 RVA: 0x000EC096 File Offset: 0x000EA296
		public virtual object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
		{
			return null;
		}

		// Token: 0x06003641 RID: 13889 RVA: 0x000EC09C File Offset: 0x000EA29C
		protected Exception GetConvertFromException(object value)
		{
			string text;
			if (value == null)
			{
				text = SR.GetString("ToStringNull");
			}
			else
			{
				text = value.GetType().FullName;
			}
			throw new NotSupportedException(SR.GetString("ConvertFromException", new object[]
			{
				base.GetType().Name,
				text
			}));
		}

		// Token: 0x06003642 RID: 13890 RVA: 0x000EC0EC File Offset: 0x000EA2EC
		protected Exception GetConvertToException(object value, Type destinationType)
		{
			string text;
			if (value == null)
			{
				text = SR.GetString("ToStringNull");
			}
			else
			{
				text = value.GetType().FullName;
			}
			throw new NotSupportedException(SR.GetString("ConvertToException", new object[]
			{
				base.GetType().Name,
				text,
				destinationType.FullName
			}));
		}

		// Token: 0x06003643 RID: 13891 RVA: 0x000EC145 File Offset: 0x000EA345
		public bool GetCreateInstanceSupported()
		{
			return this.GetCreateInstanceSupported(null);
		}

		// Token: 0x06003644 RID: 13892 RVA: 0x000EC14E File Offset: 0x000EA34E
		public virtual bool GetCreateInstanceSupported(ITypeDescriptorContext context)
		{
			return false;
		}

		// Token: 0x06003645 RID: 13893 RVA: 0x000EC151 File Offset: 0x000EA351
		public PropertyDescriptorCollection GetProperties(object value)
		{
			return this.GetProperties(null, value);
		}

		// Token: 0x06003646 RID: 13894 RVA: 0x000EC15B File Offset: 0x000EA35B
		public PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value)
		{
			return this.GetProperties(context, value, new Attribute[]
			{
				BrowsableAttribute.Yes
			});
		}

		// Token: 0x06003647 RID: 13895 RVA: 0x000EC173 File Offset: 0x000EA373
		public virtual PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
		{
			return null;
		}

		// Token: 0x06003648 RID: 13896 RVA: 0x000EC176 File Offset: 0x000EA376
		public bool GetPropertiesSupported()
		{
			return this.GetPropertiesSupported(null);
		}

		// Token: 0x06003649 RID: 13897 RVA: 0x000EC17F File Offset: 0x000EA37F
		public virtual bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			return false;
		}

		// Token: 0x0600364A RID: 13898 RVA: 0x000EC182 File Offset: 0x000EA382
		public ICollection GetStandardValues()
		{
			return this.GetStandardValues(null);
		}

		// Token: 0x0600364B RID: 13899 RVA: 0x000EC18B File Offset: 0x000EA38B
		public virtual TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			return null;
		}

		// Token: 0x0600364C RID: 13900 RVA: 0x000EC18E File Offset: 0x000EA38E
		public bool GetStandardValuesExclusive()
		{
			return this.GetStandardValuesExclusive(null);
		}

		// Token: 0x0600364D RID: 13901 RVA: 0x000EC197 File Offset: 0x000EA397
		public virtual bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return false;
		}

		// Token: 0x0600364E RID: 13902 RVA: 0x000EC19A File Offset: 0x000EA39A
		public bool GetStandardValuesSupported()
		{
			return this.GetStandardValuesSupported(null);
		}

		// Token: 0x0600364F RID: 13903 RVA: 0x000EC1A3 File Offset: 0x000EA3A3
		public virtual bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return false;
		}

		// Token: 0x06003650 RID: 13904 RVA: 0x000EC1A6 File Offset: 0x000EA3A6
		public bool IsValid(object value)
		{
			return this.IsValid(null, value);
		}

		// Token: 0x06003651 RID: 13905 RVA: 0x000EC1B0 File Offset: 0x000EA3B0
		public virtual bool IsValid(ITypeDescriptorContext context, object value)
		{
			if (TypeConverter.UseCompatibleTypeConversion)
			{
				return true;
			}
			bool result = true;
			try
			{
				if (value == null || this.CanConvertFrom(context, value.GetType()))
				{
					this.ConvertFrom(context, CultureInfo.InvariantCulture, value);
				}
				else
				{
					result = false;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06003652 RID: 13906 RVA: 0x000EC204 File Offset: 0x000EA404
		protected PropertyDescriptorCollection SortProperties(PropertyDescriptorCollection props, string[] names)
		{
			props.Sort(names);
			return props;
		}

		// Token: 0x04002A81 RID: 10881
		private const string s_UseCompatibleTypeConverterBehavior = "UseCompatibleTypeConverterBehavior";

		// Token: 0x04002A82 RID: 10882
		private static volatile bool useCompatibleTypeConversion = false;

		// Token: 0x04002A83 RID: 10883
		private static volatile bool firstLoadAppSetting = true;

		// Token: 0x04002A84 RID: 10884
		private static object loadAppSettingLock = new object();

		// Token: 0x0200089A RID: 2202
		protected abstract class SimplePropertyDescriptor : PropertyDescriptor
		{
			// Token: 0x06004599 RID: 17817 RVA: 0x00122E46 File Offset: 0x00121046
			protected SimplePropertyDescriptor(Type componentType, string name, Type propertyType) : this(componentType, name, propertyType, new Attribute[0])
			{
			}

			// Token: 0x0600459A RID: 17818 RVA: 0x00122E57 File Offset: 0x00121057
			protected SimplePropertyDescriptor(Type componentType, string name, Type propertyType, Attribute[] attributes) : base(name, attributes)
			{
				this.componentType = componentType;
				this.propertyType = propertyType;
			}

			// Token: 0x17000FBE RID: 4030
			// (get) Token: 0x0600459B RID: 17819 RVA: 0x00122E70 File Offset: 0x00121070
			public override Type ComponentType
			{
				get
				{
					return this.componentType;
				}
			}

			// Token: 0x17000FBF RID: 4031
			// (get) Token: 0x0600459C RID: 17820 RVA: 0x00122E78 File Offset: 0x00121078
			public override bool IsReadOnly
			{
				get
				{
					return this.Attributes.Contains(ReadOnlyAttribute.Yes);
				}
			}

			// Token: 0x17000FC0 RID: 4032
			// (get) Token: 0x0600459D RID: 17821 RVA: 0x00122E8A File Offset: 0x0012108A
			public override Type PropertyType
			{
				get
				{
					return this.propertyType;
				}
			}

			// Token: 0x0600459E RID: 17822 RVA: 0x00122E94 File Offset: 0x00121094
			public override bool CanResetValue(object component)
			{
				DefaultValueAttribute defaultValueAttribute = (DefaultValueAttribute)this.Attributes[typeof(DefaultValueAttribute)];
				return defaultValueAttribute != null && defaultValueAttribute.Value.Equals(this.GetValue(component));
			}

			// Token: 0x0600459F RID: 17823 RVA: 0x00122ED4 File Offset: 0x001210D4
			public override void ResetValue(object component)
			{
				DefaultValueAttribute defaultValueAttribute = (DefaultValueAttribute)this.Attributes[typeof(DefaultValueAttribute)];
				if (defaultValueAttribute != null)
				{
					this.SetValue(component, defaultValueAttribute.Value);
				}
			}

			// Token: 0x060045A0 RID: 17824 RVA: 0x00122F0C File Offset: 0x0012110C
			public override bool ShouldSerializeValue(object component)
			{
				return false;
			}

			// Token: 0x040037D0 RID: 14288
			private Type componentType;

			// Token: 0x040037D1 RID: 14289
			private Type propertyType;
		}

		// Token: 0x0200089B RID: 2203
		public class StandardValuesCollection : ICollection, IEnumerable
		{
			// Token: 0x060045A1 RID: 17825 RVA: 0x00122F10 File Offset: 0x00121110
			public StandardValuesCollection(ICollection values)
			{
				if (values == null)
				{
					values = new object[0];
				}
				Array array = values as Array;
				if (array != null)
				{
					this.valueArray = array;
				}
				this.values = values;
			}

			// Token: 0x17000FC1 RID: 4033
			// (get) Token: 0x060045A2 RID: 17826 RVA: 0x00122F46 File Offset: 0x00121146
			public int Count
			{
				get
				{
					if (this.valueArray != null)
					{
						return this.valueArray.Length;
					}
					return this.values.Count;
				}
			}

			// Token: 0x17000FC2 RID: 4034
			public object this[int index]
			{
				get
				{
					if (this.valueArray != null)
					{
						return this.valueArray.GetValue(index);
					}
					IList list = this.values as IList;
					if (list != null)
					{
						return list[index];
					}
					this.valueArray = new object[this.values.Count];
					this.values.CopyTo(this.valueArray, 0);
					return this.valueArray.GetValue(index);
				}
			}

			// Token: 0x060045A4 RID: 17828 RVA: 0x00122FD5 File Offset: 0x001211D5
			public void CopyTo(Array array, int index)
			{
				this.values.CopyTo(array, index);
			}

			// Token: 0x060045A5 RID: 17829 RVA: 0x00122FE4 File Offset: 0x001211E4
			public IEnumerator GetEnumerator()
			{
				return this.values.GetEnumerator();
			}

			// Token: 0x17000FC3 RID: 4035
			// (get) Token: 0x060045A6 RID: 17830 RVA: 0x00122FF1 File Offset: 0x001211F1
			int ICollection.Count
			{
				get
				{
					return this.Count;
				}
			}

			// Token: 0x17000FC4 RID: 4036
			// (get) Token: 0x060045A7 RID: 17831 RVA: 0x00122FF9 File Offset: 0x001211F9
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000FC5 RID: 4037
			// (get) Token: 0x060045A8 RID: 17832 RVA: 0x00122FFC File Offset: 0x001211FC
			object ICollection.SyncRoot
			{
				get
				{
					return null;
				}
			}

			// Token: 0x060045A9 RID: 17833 RVA: 0x00122FFF File Offset: 0x001211FF
			void ICollection.CopyTo(Array array, int index)
			{
				this.CopyTo(array, index);
			}

			// Token: 0x060045AA RID: 17834 RVA: 0x00123009 File Offset: 0x00121209
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x040037D2 RID: 14290
			private ICollection values;

			// Token: 0x040037D3 RID: 14291
			private Array valueArray;
		}
	}
}
