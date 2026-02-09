using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000059 RID: 89
	public sealed class ArrayOfObjectSerializer84 : XmlSerializer1
	{
		// Token: 0x06000280 RID: 640 RVA: 0x00016040 File Offset: 0x00014240
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetGaoDuan", "http://tempuri.org/");
		}

		// Token: 0x06000281 RID: 641 RVA: 0x00016052 File Offset: 0x00014252
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write47_GetGaoDuan((object[])objectToSerialize);
		}
	}
}
