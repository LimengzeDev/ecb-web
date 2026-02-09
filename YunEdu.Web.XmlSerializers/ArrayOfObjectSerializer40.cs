using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200002D RID: 45
	public sealed class ArrayOfObjectSerializer40 : XmlSerializer1
	{
		// Token: 0x060001FC RID: 508 RVA: 0x00015908 File Offset: 0x00013B08
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("MongateCsSpSendSmsNew", "http://tempuri.org/");
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0001591A File Offset: 0x00013B1A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write25_MongateCsSpSendSmsNew((object[])objectToSerialize);
		}
	}
}
