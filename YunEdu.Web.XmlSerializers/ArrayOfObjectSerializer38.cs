using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200002B RID: 43
	public sealed class ArrayOfObjectSerializer38 : XmlSerializer1
	{
		// Token: 0x060001F6 RID: 502 RVA: 0x000158B4 File Offset: 0x00013AB4
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdMmsReceiveInHeaders", "http://tempuri.org/");
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x000158C6 File Offset: 0x00013AC6
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write24_mdMmsReceiveInHeaders((object[])objectToSerialize);
		}
	}
}
