using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000009 RID: 9
	public sealed class ArrayOfObjectSerializer4 : XmlSerializer1
	{
		// Token: 0x06000190 RID: 400 RVA: 0x00015320 File Offset: 0x00013520
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("fileMT", "http://tempuri.org/");
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00015332 File Offset: 0x00013532
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write7_fileMT((object[])objectToSerialize);
		}
	}
}
