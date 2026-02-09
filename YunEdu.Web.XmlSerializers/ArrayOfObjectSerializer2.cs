using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000007 RID: 7
	public sealed class ArrayOfObjectSerializer2 : XmlSerializer1
	{
		// Token: 0x0600018A RID: 394 RVA: 0x000152CC File Offset: 0x000134CC
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("gxmtInHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600018B RID: 395 RVA: 0x000152DE File Offset: 0x000134DE
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write6_gxmtInHeaders((object[])objectToSerialize);
		}
	}
}
