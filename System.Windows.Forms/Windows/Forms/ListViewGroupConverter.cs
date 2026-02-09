using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace System.Windows.Forms
{
	// Token: 0x020002C7 RID: 711
	internal class ListViewGroupConverter : TypeConverter
	{
		// Token: 0x06002ABF RID: 10943 RVA: 0x000C90F3 File Offset: 0x000C72F3
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return (sourceType == typeof(string) && context != null && context.Instance is ListViewItem) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06002AC0 RID: 10944 RVA: 0x000C9124 File Offset: 0x000C7324
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || (destinationType == typeof(string) && context != null && context.Instance is ListViewItem) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06002AC1 RID: 10945 RVA: 0x000C9174 File Offset: 0x000C7374
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value is string)
			{
				string b = ((string)value).Trim();
				if (context != null && context.Instance != null)
				{
					ListViewItem listViewItem = context.Instance as ListViewItem;
					if (listViewItem != null && listViewItem.ListView != null)
					{
						foreach (object obj in listViewItem.ListView.Groups)
						{
							ListViewGroup listViewGroup = (ListViewGroup)obj;
							if (listViewGroup.Header == b)
							{
								return listViewGroup;
							}
						}
					}
				}
			}
			if (value == null || value.Equals(SR.GetString("toStringNone")))
			{
				return null;
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06002AC2 RID: 10946 RVA: 0x000C923C File Offset: 0x000C743C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType == typeof(InstanceDescriptor) && value is ListViewGroup)
			{
				ListViewGroup listViewGroup = (ListViewGroup)value;
				ConstructorInfo constructor = typeof(ListViewGroup).GetConstructor(new Type[]
				{
					typeof(string),
					typeof(HorizontalAlignment)
				});
				if (constructor != null)
				{
					return new InstanceDescriptor(constructor, new object[]
					{
						listViewGroup.Header,
						listViewGroup.HeaderAlignment
					}, false);
				}
			}
			if (destinationType == typeof(string) && value == null)
			{
				return SR.GetString("toStringNone");
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x06002AC3 RID: 10947 RVA: 0x000C930C File Offset: 0x000C750C
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				ListViewItem listViewItem = context.Instance as ListViewItem;
				if (listViewItem != null && listViewItem.ListView != null)
				{
					ArrayList arrayList = new ArrayList();
					foreach (object obj in listViewItem.ListView.Groups)
					{
						ListViewGroup value = (ListViewGroup)obj;
						arrayList.Add(value);
					}
					arrayList.Add(null);
					return new TypeConverter.StandardValuesCollection(arrayList);
				}
			}
			return null;
		}

		// Token: 0x06002AC4 RID: 10948 RVA: 0x0000E244 File Offset: 0x0000C444
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x06002AC5 RID: 10949 RVA: 0x0000E244 File Offset: 0x0000C444
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}
	}
}
