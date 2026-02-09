using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.ModelBinding
{
	// Token: 0x0200066F RID: 1647
	[Serializable]
	public class ValueProviderResult
	{
		// Token: 0x06005063 RID: 20579 RVA: 0x000031C1 File Offset: 0x000013C1
		protected ValueProviderResult()
		{
		}

		// Token: 0x06005064 RID: 20580 RVA: 0x00115543 File Offset: 0x00113743
		public ValueProviderResult(object rawValue, string attemptedValue, CultureInfo culture)
		{
			this.RawValue = rawValue;
			this.AttemptedValue = attemptedValue;
			this.Culture = culture;
		}

		// Token: 0x17001727 RID: 5927
		// (get) Token: 0x06005065 RID: 20581 RVA: 0x00115560 File Offset: 0x00113760
		// (set) Token: 0x06005066 RID: 20582 RVA: 0x00115568 File Offset: 0x00113768
		public string AttemptedValue { get; protected set; }

		// Token: 0x17001728 RID: 5928
		// (get) Token: 0x06005067 RID: 20583 RVA: 0x00115571 File Offset: 0x00113771
		// (set) Token: 0x06005068 RID: 20584 RVA: 0x0011558C File Offset: 0x0011378C
		public CultureInfo Culture
		{
			get
			{
				if (this._instanceCulture == null)
				{
					this._instanceCulture = ValueProviderResult._staticCulture;
				}
				return this._instanceCulture;
			}
			protected set
			{
				this._instanceCulture = value;
			}
		}

		// Token: 0x17001729 RID: 5929
		// (get) Token: 0x06005069 RID: 20585 RVA: 0x00115595 File Offset: 0x00113795
		// (set) Token: 0x0600506A RID: 20586 RVA: 0x0011559D File Offset: 0x0011379D
		public object RawValue { get; protected set; }

		// Token: 0x0600506B RID: 20587 RVA: 0x001155A8 File Offset: 0x001137A8
		private static object ConvertSimpleType(CultureInfo culture, object value, Type destinationType)
		{
			if (value == null || destinationType.IsInstanceOfType(value))
			{
				return value;
			}
			string text = value as string;
			if (text != null && text.Trim().Length == 0)
			{
				return null;
			}
			TypeConverter converter = TypeDescriptor.GetConverter(destinationType);
			bool flag = converter.CanConvertFrom(value.GetType());
			if (!flag)
			{
				converter = TypeDescriptor.GetConverter(value.GetType());
			}
			if (flag || converter.CanConvertTo(destinationType))
			{
				object result;
				try
				{
					object obj = flag ? converter.ConvertFrom(null, culture, value) : converter.ConvertTo(null, culture, value, destinationType);
					result = obj;
				}
				catch (Exception innerException)
				{
					string message = string.Format(CultureInfo.CurrentCulture, SR.GetString("ValueProviderResult_ConversionThrew"), new object[]
					{
						value.GetType().FullName,
						destinationType.FullName
					});
					throw new InvalidOperationException(message, innerException);
				}
				return result;
			}
			if (destinationType.IsEnum && value is int)
			{
				return Enum.ToObject(destinationType, (int)value);
			}
			Type underlyingType = Nullable.GetUnderlyingType(destinationType);
			if (underlyingType != null)
			{
				return ValueProviderResult.ConvertSimpleType(culture, value, underlyingType);
			}
			string message2 = string.Format(CultureInfo.CurrentCulture, SR.GetString("ValueProviderResult_NoConverterExists"), new object[]
			{
				value.GetType().FullName,
				destinationType.FullName
			});
			throw new InvalidOperationException(message2);
		}

		// Token: 0x0600506C RID: 20588 RVA: 0x001156F0 File Offset: 0x001138F0
		public object ConvertTo(Type type)
		{
			return this.ConvertTo(type, null);
		}

		// Token: 0x0600506D RID: 20589 RVA: 0x001156FC File Offset: 0x001138FC
		public virtual object ConvertTo(Type type, CultureInfo culture)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			CultureInfo culture2 = culture ?? this.Culture;
			return ValueProviderResult.UnwrapPossibleArrayType(culture2, this.RawValue, type);
		}

		// Token: 0x0600506E RID: 20590 RVA: 0x00115738 File Offset: 0x00113938
		private static object UnwrapPossibleArrayType(CultureInfo culture, object value, Type destinationType)
		{
			if (value == null || destinationType.IsInstanceOfType(value))
			{
				return value;
			}
			Array array = value as Array;
			if (destinationType.IsArray)
			{
				Type elementType = destinationType.GetElementType();
				if (array != null)
				{
					IList list = Array.CreateInstance(elementType, array.Length);
					for (int i = 0; i < array.Length; i++)
					{
						list[i] = ValueProviderResult.ConvertSimpleType(culture, array.GetValue(i), elementType);
					}
					return list;
				}
				object value2 = ValueProviderResult.ConvertSimpleType(culture, value, elementType);
				IList list2 = Array.CreateInstance(elementType, 1);
				list2[0] = value2;
				return list2;
			}
			else
			{
				if (array == null)
				{
					return ValueProviderResult.ConvertSimpleType(culture, value, destinationType);
				}
				if (array.Length > 0)
				{
					value = array.GetValue(0);
					return ValueProviderResult.ConvertSimpleType(culture, value, destinationType);
				}
				return null;
			}
		}

		// Token: 0x04002ABC RID: 10940
		private static readonly CultureInfo _staticCulture = CultureInfo.InvariantCulture;

		// Token: 0x04002ABD RID: 10941
		private CultureInfo _instanceCulture;
	}
}
