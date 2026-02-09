using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x0200017E RID: 382
	public class CustomPropertiesDocument
	{
		// Token: 0x06000EB4 RID: 3764 RVA: 0x0002097F File Offset: 0x0001EB7F
		public CustomPropertiesDocument(CT_CustomProperties prop)
		{
			this._props = prop;
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x0002098E File Offset: 0x0001EB8E
		public CustomPropertiesDocument()
		{
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x00020996 File Offset: 0x0001EB96
		public CT_CustomProperties GetProperties()
		{
			return this._props;
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x0002099E File Offset: 0x0001EB9E
		public CT_CustomProperties AddNewProperties()
		{
			this._props = new CT_CustomProperties();
			return this._props;
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x000209B4 File Offset: 0x0001EBB4
		public CustomPropertiesDocument Copy()
		{
			return new CustomPropertiesDocument
			{
				_props = this._props.Copy()
			};
		}

		// Token: 0x06000EB9 RID: 3769 RVA: 0x000209DC File Offset: 0x0001EBDC
		public static CustomPropertiesDocument Parse(Stream stream)
		{
			CT_CustomProperties prop = (CT_CustomProperties)CustomPropertiesDocument.serializer.Deserialize(stream);
			return new CustomPropertiesDocument(prop);
		}

		// Token: 0x06000EBA RID: 3770 RVA: 0x00020A00 File Offset: 0x0001EC00
		public void Save(Stream stream)
		{
			CustomPropertiesDocument.serializer.Serialize(stream, this._props, CustomPropertiesDocument.namespaces);
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x00020A18 File Offset: 0x0001EC18
		public override string ToString()
		{
			string result;
			using (StringWriter stringWriter = new StringWriter())
			{
				CustomPropertiesDocument.serializer.Serialize(stringWriter, this._props);
				result = stringWriter.ToString();
			}
			return result;
		}

		// Token: 0x04000825 RID: 2085
		internal static XmlSerializer serializer = new XmlSerializer(typeof(CT_CustomProperties));

		// Token: 0x04000826 RID: 2086
		internal static XmlSerializerNamespaces namespaces = new XmlSerializerNamespaces(new XmlQualifiedName[]
		{
			new XmlQualifiedName("", "http://schemas.openxmlformats.org/spreadsheetml/2006/main"),
			new XmlQualifiedName("vt", "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")
		});

		// Token: 0x04000827 RID: 2087
		private CT_CustomProperties _props;
	}
}
