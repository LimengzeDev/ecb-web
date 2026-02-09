using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000100 RID: 256
	public sealed class ArrayOfObjectSerializer251 : XmlSerializer1
	{
		// Token: 0x06000475 RID: 1141 RVA: 0x00017BA9 File Offset: 0x00015DA9
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserTransferResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00017BBB File Offset: 0x00015DBB
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read130_Item();
		}
	}
}
