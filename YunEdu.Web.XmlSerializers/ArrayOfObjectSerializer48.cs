using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000035 RID: 53
	public sealed class ArrayOfObjectSerializer48 : XmlSerializer1
	{
		// Token: 0x06000214 RID: 532 RVA: 0x00015A58 File Offset: 0x00013C58
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("MongateCsGetStatusReportExEx", "http://tempuri.org/");
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00015A6A File Offset: 0x00013C6A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write29_MongateCsGetStatusReportExEx((object[])objectToSerialize);
		}
	}
}
