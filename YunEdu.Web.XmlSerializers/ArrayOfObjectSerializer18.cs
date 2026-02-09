using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000017 RID: 23
	public sealed class ArrayOfObjectSerializer18 : XmlSerializer1
	{
		// Token: 0x060001BA RID: 442 RVA: 0x0001556C File Offset: 0x0001376C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdMmsSend_exInHeaders", "http://tempuri.org/");
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0001557E File Offset: 0x0001377E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write14_mdMmsSend_exInHeaders((object[])objectToSerialize);
		}
	}
}
