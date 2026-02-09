using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200000D RID: 13
	public sealed class ArrayOfObjectSerializer8 : XmlSerializer1
	{
		// Token: 0x0600019C RID: 412 RVA: 0x000153C8 File Offset: 0x000135C8
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mmsFileMT", "http://tempuri.org/");
		}

		// Token: 0x0600019D RID: 413 RVA: 0x000153DA File Offset: 0x000135DA
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write9_mmsFileMT((object[])objectToSerialize);
		}
	}
}
