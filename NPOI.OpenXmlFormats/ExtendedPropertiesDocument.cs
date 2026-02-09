using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000193 RID: 403
	public class ExtendedPropertiesDocument
	{
		// Token: 0x06000FA8 RID: 4008 RVA: 0x0002229E File Offset: 0x0002049E
		public ExtendedPropertiesDocument()
		{
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x000222A6 File Offset: 0x000204A6
		public ExtendedPropertiesDocument(CT_ExtendedProperties prop)
		{
			this._props = prop;
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x000222B5 File Offset: 0x000204B5
		public CT_ExtendedProperties GetProperties()
		{
			return this._props;
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x000222BD File Offset: 0x000204BD
		public CT_ExtendedProperties AddNewProperties()
		{
			this._props = new CT_ExtendedProperties();
			return this._props;
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x000222D0 File Offset: 0x000204D0
		public ExtendedPropertiesDocument Copy()
		{
			return new ExtendedPropertiesDocument
			{
				_props = this._props.Copy()
			};
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x000222F8 File Offset: 0x000204F8
		public static ExtendedPropertiesDocument Parse(Stream stream)
		{
			CT_ExtendedProperties prop = (CT_ExtendedProperties)ExtendedPropertiesDocument.serializer.Deserialize(stream);
			return new ExtendedPropertiesDocument(prop);
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x0002231C File Offset: 0x0002051C
		public void Save(Stream stream)
		{
			ExtendedPropertiesDocument.serializer.Serialize(stream, this._props, ExtendedPropertiesDocument.namespaces);
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x00022334 File Offset: 0x00020534
		public override string ToString()
		{
			string result;
			using (StringWriter stringWriter = new StringWriter())
			{
				ExtendedPropertiesDocument.serializer.Serialize(stringWriter, this._props);
				result = stringWriter.ToString();
			}
			return result;
		}

		// Token: 0x040008AC RID: 2220
		internal static XmlSerializer serializer = new XmlSerializer(typeof(CT_ExtendedProperties));

		// Token: 0x040008AD RID: 2221
		internal static XmlSerializerNamespaces namespaces = new XmlSerializerNamespaces(new XmlQualifiedName[]
		{
			new XmlQualifiedName("", "http://schemas.openxmlformats.org/officeDocument/2006/extended-properties"),
			new XmlQualifiedName("vt", "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")
		});

		// Token: 0x040008AE RID: 2222
		private CT_ExtendedProperties _props;
	}
}
