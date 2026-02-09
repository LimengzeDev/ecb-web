using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000163 RID: 355
	public sealed class ArrayOfObjectSerializer350 : XmlSerializer1
	{
		// Token: 0x0600059E RID: 1438 RVA: 0x00018BE4 File Offset: 0x00016DE4
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("DelUserInfoAndAddToHistoryInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x00018BF6 File Offset: 0x00016DF6
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write180_Item((object[])objectToSerialize);
		}
	}
}
