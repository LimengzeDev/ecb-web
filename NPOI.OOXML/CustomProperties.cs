using System;
using NPOI.OpenXmlFormats;

namespace NPOI
{
	// Token: 0x02000008 RID: 8
	public class CustomProperties
	{
		// Token: 0x06000068 RID: 104 RVA: 0x00002F80 File Offset: 0x00001180
		internal CustomProperties(CustomPropertiesDocument props)
		{
			this.props = props;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00002F8F File Offset: 0x0000118F
		public CT_CustomProperties GetUnderlyingProperties()
		{
			return this.props.GetProperties();
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00002F9C File Offset: 0x0000119C
		private CT_Property Add(string name)
		{
			if (this.Contains(name))
			{
				throw new ArgumentException("A property with this name already exists in the custom properties");
			}
			CT_Property ct_Property = this.props.GetProperties().AddNewProperty();
			int pid = this.NextPid();
			ct_Property.pid = pid;
			ct_Property.fmtid = CustomProperties.FORMAT_ID;
			ct_Property.name = name;
			return ct_Property;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00002FF0 File Offset: 0x000011F0
		public void AddProperty(string name, string value)
		{
			CT_Property ct_Property = this.Add(name);
			ct_Property.ItemElementName = ItemChoiceType.lpwstr;
			ct_Property.Item = value;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003014 File Offset: 0x00001214
		public void AddProperty(string name, double value)
		{
			CT_Property ct_Property = this.Add(name);
			ct_Property.ItemElementName = ItemChoiceType.r8;
			ct_Property.Item = value;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003040 File Offset: 0x00001240
		public void AddProperty(string name, int value)
		{
			CT_Property ct_Property = this.Add(name);
			ct_Property.ItemElementName = ItemChoiceType.i4;
			ct_Property.Item = value;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x0000306C File Offset: 0x0000126C
		public void AddProperty(string name, bool value)
		{
			CT_Property ct_Property = this.Add(name);
			ct_Property.ItemElementName = ItemChoiceType.@bool;
			ct_Property.Item = value;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003094 File Offset: 0x00001294
		protected int NextPid()
		{
			int num = 1;
			foreach (CT_Property ct_Property in this.props.GetProperties().GetPropertyList())
			{
				if (ct_Property.pid > num)
				{
					num = ct_Property.pid;
				}
			}
			return num + 1;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003100 File Offset: 0x00001300
		public bool Contains(string name)
		{
			foreach (CT_Property ct_Property in this.props.GetProperties().GetPropertyList())
			{
				if (ct_Property.name.Equals(name))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x0000316C File Offset: 0x0000136C
		public CT_Property GetProperty(string name)
		{
			foreach (CT_Property ct_Property in this.props.GetProperties().GetPropertyList())
			{
				if (ct_Property.name.Equals(name))
				{
					return ct_Property;
				}
			}
			return null;
		}

		// Token: 0x0400000F RID: 15
		public static string FORMAT_ID = "{D5CDD505-2E9C-101B-9397-08002B2CF9AE}";

		// Token: 0x04000010 RID: 16
		public CustomPropertiesDocument props;
	}
}
