using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace System
{
	// Token: 0x02000047 RID: 71
	public class UriTypeConverter : TypeConverter
	{
		// Token: 0x060003E2 RID: 994 RVA: 0x0001BE03 File Offset: 0x0001A003
		public UriTypeConverter() : this(UriKind.RelativeOrAbsolute)
		{
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0001BE0C File Offset: 0x0001A00C
		internal UriTypeConverter(UriKind uriKind)
		{
			this.m_UriKind = uriKind;
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x0001BE1C File Offset: 0x0001A01C
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			if (sourceType == null)
			{
				throw new ArgumentNullException("sourceType");
			}
			return sourceType == typeof(string) || typeof(Uri).IsAssignableFrom(sourceType) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x0001BE70 File Offset: 0x0001A070
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || destinationType == typeof(string) || destinationType == typeof(Uri) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x0001BEC4 File Offset: 0x0001A0C4
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = value as string;
			if (text != null)
			{
				return new Uri(text, this.m_UriKind);
			}
			Uri uri = value as Uri;
			if (uri != null)
			{
				return new Uri(uri.OriginalString, (this.m_UriKind == UriKind.RelativeOrAbsolute) ? (uri.IsAbsoluteUri ? UriKind.Absolute : UriKind.Relative) : this.m_UriKind);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0001BF2C File Offset: 0x0001A12C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			Uri uri = value as Uri;
			if (uri != null && destinationType == typeof(InstanceDescriptor))
			{
				ConstructorInfo constructor = typeof(Uri).GetConstructor(BindingFlags.Instance | BindingFlags.Public, null, new Type[]
				{
					typeof(string),
					typeof(UriKind)
				}, null);
				return new InstanceDescriptor(constructor, new object[]
				{
					uri.OriginalString,
					(this.m_UriKind == UriKind.RelativeOrAbsolute) ? (uri.IsAbsoluteUri ? UriKind.Absolute : UriKind.Relative) : this.m_UriKind
				});
			}
			if (uri != null && destinationType == typeof(string))
			{
				return uri.OriginalString;
			}
			if (uri != null && destinationType == typeof(Uri))
			{
				return new Uri(uri.OriginalString, (this.m_UriKind == UriKind.RelativeOrAbsolute) ? (uri.IsAbsoluteUri ? UriKind.Absolute : UriKind.Relative) : this.m_UriKind);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0001C040 File Offset: 0x0001A240
		public override bool IsValid(ITypeDescriptorContext context, object value)
		{
			string text = value as string;
			if (text != null)
			{
				Uri uri;
				return Uri.TryCreate(text, this.m_UriKind, out uri);
			}
			return value is Uri;
		}

		// Token: 0x04000476 RID: 1142
		private UriKind m_UriKind;
	}
}
