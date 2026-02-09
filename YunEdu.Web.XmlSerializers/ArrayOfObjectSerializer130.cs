using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000087 RID: 135
	public sealed class ArrayOfObjectSerializer130 : XmlSerializer1
	{
		// Token: 0x0600030A RID: 778 RVA: 0x000167CC File Offset: 0x000149CC
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("report2DESInHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600030B RID: 779 RVA: 0x000167DE File Offset: 0x000149DE
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write70_report2DESInHeaders((object[])objectToSerialize);
		}
	}
}
