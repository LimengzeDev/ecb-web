using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200006F RID: 111
	public sealed class ArrayOfObjectSerializer106 : XmlSerializer1
	{
		// Token: 0x060002C2 RID: 706 RVA: 0x000163DC File Offset: 0x000145DC
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdSmsSend_AESInHeaders", "http://tempuri.org/");
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x000163EE File Offset: 0x000145EE
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write58_mdSmsSend_AESInHeaders((object[])objectToSerialize);
		}
	}
}
