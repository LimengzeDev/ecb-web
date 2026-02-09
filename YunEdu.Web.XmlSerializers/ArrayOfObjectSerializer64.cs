using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000045 RID: 69
	public sealed class ArrayOfObjectSerializer64 : XmlSerializer1
	{
		// Token: 0x06000244 RID: 580 RVA: 0x00015CF8 File Offset: 0x00013EF8
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("SMSTest", "http://tempuri.org/");
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00015D0A File Offset: 0x00013F0A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write37_SMSTest((object[])objectToSerialize);
		}
	}
}
