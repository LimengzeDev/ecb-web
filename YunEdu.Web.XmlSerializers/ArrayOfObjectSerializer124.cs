using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000081 RID: 129
	public sealed class ArrayOfObjectSerializer124 : XmlSerializer1
	{
		// Token: 0x060002F8 RID: 760 RVA: 0x000166D0 File Offset: 0x000148D0
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("report2", "http://tempuri.org/");
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x000166E2 File Offset: 0x000148E2
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write67_report2((object[])objectToSerialize);
		}
	}
}
