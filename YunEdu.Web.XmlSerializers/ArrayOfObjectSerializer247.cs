using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000FC RID: 252
	public sealed class ArrayOfObjectSerializer247 : XmlSerializer1
	{
		// Token: 0x06000469 RID: 1129 RVA: 0x00017B01 File Offset: 0x00015D01
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetDataSetResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00017B13 File Offset: 0x00015D13
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read128_GetDataSetResponseOutHeaders();
		}
	}
}
