using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200015A RID: 346
	public sealed class ArrayOfObjectSerializer341 : XmlSerializer1
	{
		// Token: 0x06000583 RID: 1411 RVA: 0x00018A6D File Offset: 0x00016C6D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserInfomationResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00018A7F File Offset: 0x00016C7F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read175_GetUserInfomationResponse();
		}
	}
}
