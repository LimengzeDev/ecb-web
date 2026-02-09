using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000077 RID: 119
	public sealed class ArrayOfObjectSerializer114 : XmlSerializer1
	{
		// Token: 0x060002DA RID: 730 RVA: 0x0001652C File Offset: 0x0001472C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("moInHeaders", "http://tempuri.org/");
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0001653E File Offset: 0x0001473E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write62_moInHeaders((object[])objectToSerialize);
		}
	}
}
