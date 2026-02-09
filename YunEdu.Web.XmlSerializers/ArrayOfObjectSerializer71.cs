using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200004C RID: 76
	public sealed class ArrayOfObjectSerializer71 : XmlSerializer1
	{
		// Token: 0x06000259 RID: 601 RVA: 0x00015E21 File Offset: 0x00014021
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("TestCodeResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00015E33 File Offset: 0x00014033
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read40_TestCodeResponseOutHeaders();
		}
	}
}
