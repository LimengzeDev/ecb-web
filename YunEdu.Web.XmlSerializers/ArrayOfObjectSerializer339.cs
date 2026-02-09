using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000158 RID: 344
	public sealed class ArrayOfObjectSerializer339 : XmlSerializer1
	{
		// Token: 0x0600057D RID: 1405 RVA: 0x00018A19 File Offset: 0x00016C19
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserTransferResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x00018A2B File Offset: 0x00016C2B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read174_Item();
		}
	}
}
