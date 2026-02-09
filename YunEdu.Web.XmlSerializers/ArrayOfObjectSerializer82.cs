using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000057 RID: 87
	public sealed class ArrayOfObjectSerializer82 : XmlSerializer1
	{
		// Token: 0x0600027A RID: 634 RVA: 0x00015FEC File Offset: 0x000141EC
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("SetGaoDuanInHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00015FFE File Offset: 0x000141FE
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write46_SetGaoDuanInHeaders((object[])objectToSerialize);
		}
	}
}
