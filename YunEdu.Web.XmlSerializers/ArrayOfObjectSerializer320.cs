using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000145 RID: 325
	public sealed class ArrayOfObjectSerializer320 : XmlSerializer1
	{
		// Token: 0x06000544 RID: 1348 RVA: 0x000186F8 File Offset: 0x000168F8
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("CheckTeacher", "http://www.jxteacher.com/");
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x0001870A File Offset: 0x0001690A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write165_CheckTeacher((object[])objectToSerialize);
		}
	}
}
