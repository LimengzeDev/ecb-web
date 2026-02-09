using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200001B RID: 27
	public sealed class ArrayOfObjectSerializer22 : XmlSerializer1
	{
		// Token: 0x060001C6 RID: 454 RVA: 0x00015614 File Offset: 0x00013814
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdMmsSend_uexInHeaders", "http://tempuri.org/");
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00015626 File Offset: 0x00013826
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write16_mdMmsSend_uexInHeaders((object[])objectToSerialize);
		}
	}
}
