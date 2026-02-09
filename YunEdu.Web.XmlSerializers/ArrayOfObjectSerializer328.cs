using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200014D RID: 333
	public sealed class ArrayOfObjectSerializer328 : XmlSerializer1
	{
		// Token: 0x0600055C RID: 1372 RVA: 0x00018848 File Offset: 0x00016A48
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetStatistics", "http://www.jxteacher.com/");
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x0001885A File Offset: 0x00016A5A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write169_GetStatistics((object[])objectToSerialize);
		}
	}
}
