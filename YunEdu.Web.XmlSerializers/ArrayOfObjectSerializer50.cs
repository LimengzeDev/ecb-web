using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000037 RID: 55
	public sealed class ArrayOfObjectSerializer50 : XmlSerializer1
	{
		// Token: 0x0600021A RID: 538 RVA: 0x00015AAC File Offset: 0x00013CAC
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("MongateCsGetStatusReportExExInHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00015ABE File Offset: 0x00013CBE
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write30_Item((object[])objectToSerialize);
		}
	}
}
