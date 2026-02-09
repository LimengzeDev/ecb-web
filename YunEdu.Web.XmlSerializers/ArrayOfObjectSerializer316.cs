using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000141 RID: 321
	public sealed class ArrayOfObjectSerializer316 : XmlSerializer1
	{
		// Token: 0x06000538 RID: 1336 RVA: 0x00018650 File Offset: 0x00016850
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetEliteTeaCount", "http://www.jxteacher.com/");
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00018662 File Offset: 0x00016862
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write163_GetEliteTeaCount((object[])objectToSerialize);
		}
	}
}
