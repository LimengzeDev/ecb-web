using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000CC RID: 204
	public sealed class ArrayOfObjectSerializer199 : XmlSerializer1
	{
		// Token: 0x060003D9 RID: 985 RVA: 0x00017321 File Offset: 0x00015521
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("RECSMS_UTF8ResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x060003DA RID: 986 RVA: 0x00017333 File Offset: 0x00015533
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read104_RECSMS_UTF8ResponseOutHeaders();
		}
	}
}
