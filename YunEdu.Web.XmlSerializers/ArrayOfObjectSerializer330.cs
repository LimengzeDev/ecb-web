using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200014F RID: 335
	public sealed class ArrayOfObjectSerializer330 : XmlSerializer1
	{
		// Token: 0x06000562 RID: 1378 RVA: 0x0001889C File Offset: 0x00016A9C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetStatisticsInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x000188AE File Offset: 0x00016AAE
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write170_GetStatisticsInHeaders((object[])objectToSerialize);
		}
	}
}
