using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200007F RID: 127
	public sealed class ArrayOfObjectSerializer122 : XmlSerializer1
	{
		// Token: 0x060002F2 RID: 754 RVA: 0x0001667C File Offset: 0x0001487C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("reportInHeaders", "http://tempuri.org/");
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0001668E File Offset: 0x0001488E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write66_reportInHeaders((object[])objectToSerialize);
		}
	}
}
