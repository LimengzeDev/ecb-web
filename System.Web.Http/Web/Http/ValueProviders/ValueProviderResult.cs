using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Web.Http.Properties;

namespace System.Web.Http.ValueProviders
{
	// Token: 0x0200011A RID: 282
	[Serializable]
	public class ValueProviderResult
	{
		// Token: 0x060006DA RID: 1754 RVA: 0x0001928E File Offset: 0x0001748E
		protected ValueProviderResult()
		{
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x00019296 File Offset: 0x00017496
		public ValueProviderResult(object rawValue, string attemptedValue, CultureInfo culture)
		{
			this.RawValue = rawValue;
			this.AttemptedValue = attemptedValue;
			this.Culture = culture;
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060006DC RID: 1756 RVA: 0x000192B3 File Offset: 0x000174B3
		// (set) Token: 0x060006DD RID: 1757 RVA: 0x000192BB File Offset: 0x000174BB
		public string AttemptedValue { get; protected set; }

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060006DE RID: 1758 RVA: 0x000192C4 File Offset: 0x000174C4
		// (set) Token: 0x060006DF RID: 1759 RVA: 0x000192DF File Offset: 0x000174DF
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

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060006E0 RID: 1760 RVA: 0x000192E8 File Offset: 0x000174E8
		// (set) Token: 0x060006E1 RID: 1761 RVA: 0x000192F0 File Offset: 0x000174F0
		public object RawValue { get; protected set; }

		// Token: 0x060006E2 RID: 1762 RVA: 0x000192FC File Offset: 0x000174FC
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
					result = (flag ? converter.ConvertFrom(null, culture, value) : converter.ConvertTo(null, culture, value, destinationType));
				}
				catch (Exception innerException)
				{
					throw Error.InvalidOperation(innerException, SRResources.ValueProviderResult_ConversionThrew, new object[]
					{
						value.GetType(),
						destinationType
					});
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
			throw Error.InvalidOperation(SRResources.ValueProviderResult_NoConverterExists, new object[]
			{
				value.GetType(),
				destinationType
			});
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00019410 File Offset: 0x00017610
		public object ConvertTo(Type type)
		{
			return this.ConvertTo(type, null);
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x0001941C File Offset: 0x0001761C
		public virtual object ConvertTo(Type type, CultureInfo culture)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			CultureInfo culture2 = culture ?? this.Culture;
			return ValueProviderResult.UnwrapPossibleArrayType(culture2, this.RawValue, type);
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00019458 File Offset: 0x00017658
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

		// Token: 0x0400020D RID: 525
		private static readonly CultureInfo _staticCulture = CultureInfo.InvariantCulture;

		// Token: 0x0400020E RID: 526
		private CultureInfo _instanceCulture;
	}
}
