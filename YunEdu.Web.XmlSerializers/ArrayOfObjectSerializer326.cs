using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200014B RID: 331
	public sealed class ArrayOfObjectSerializer326 : XmlSerializer1
	{
		// Token: 0x06000556 RID: 1366 RVA: 0x000187F4 File Offset: 0x000169F4
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("CheckIdCardInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x00018806 File Offset: 0x00016A06
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write168_CheckIdCardInHeaders((object[])objectToSerialize);
		}
	}
}
