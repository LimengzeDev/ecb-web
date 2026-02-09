using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000019 RID: 25
	public sealed class ArrayOfObjectSerializer20 : XmlSerializer1
	{
		// Token: 0x060001C0 RID: 448 RVA: 0x000155C0 File Offset: 0x000137C0
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdMmsSend_uex", "http://tempuri.org/");
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x000155D2 File Offset: 0x000137D2
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write15_mdMmsSend_uex((object[])objectToSerialize);
		}
	}
}
