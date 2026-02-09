using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200011E RID: 286
	public sealed class ArrayOfObjectSerializer281 : XmlSerializer1
	{
		// Token: 0x060004CF RID: 1231 RVA: 0x00018095 File Offset: 0x00016295
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserColumnToStrResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x000180A7 File Offset: 0x000162A7
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read145_GetUserColumnToStrResponse();
		}
	}
}
