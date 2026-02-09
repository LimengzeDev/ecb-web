using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000067 RID: 103
	public sealed class ArrayOfObjectSerializer98 : XmlSerializer1
	{
		// Token: 0x060002AA RID: 682 RVA: 0x0001628C File Offset: 0x0001448C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdSmsSend_uInHeaders", "http://tempuri.org/");
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0001629E File Offset: 0x0001449E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write54_mdSmsSend_uInHeaders((object[])objectToSerialize);
		}
	}
}
