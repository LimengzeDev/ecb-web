using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000091 RID: 145
	public sealed class ArrayOfObjectSerializer140 : XmlSerializer1
	{
		// Token: 0x06000328 RID: 808 RVA: 0x00016970 File Offset: 0x00014B70
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("SendSMS", "http://tempuri.org/");
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00016982 File Offset: 0x00014B82
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write75_SendSMS((object[])objectToSerialize);
		}
	}
}
