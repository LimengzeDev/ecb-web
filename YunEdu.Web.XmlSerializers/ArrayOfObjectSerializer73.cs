using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200004E RID: 78
	public sealed class ArrayOfObjectSerializer73 : XmlSerializer1
	{
		// Token: 0x0600025F RID: 607 RVA: 0x00015E75 File Offset: 0x00014075
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAllInfoResponse", "http://tempuri.org/");
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00015E87 File Offset: 0x00014087
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read41_GetAllInfoResponse();
		}
	}
}
