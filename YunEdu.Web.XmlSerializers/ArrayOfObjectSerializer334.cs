using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000153 RID: 339
	public sealed class ArrayOfObjectSerializer334 : XmlSerializer1
	{
		// Token: 0x0600056E RID: 1390 RVA: 0x00018944 File Offset: 0x00016B44
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetDataSetInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x00018956 File Offset: 0x00016B56
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write172_GetDataSetInHeaders((object[])objectToSerialize);
		}
	}
}
