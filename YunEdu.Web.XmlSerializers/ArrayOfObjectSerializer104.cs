using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200006D RID: 109
	public sealed class ArrayOfObjectSerializer104 : XmlSerializer1
	{
		// Token: 0x060002BC RID: 700 RVA: 0x00016388 File Offset: 0x00014588
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdSmsSend_AES", "http://tempuri.org/");
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0001639A File Offset: 0x0001459A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write57_mdSmsSend_AES((object[])objectToSerialize);
		}
	}
}
