using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000109 RID: 265
	public sealed class ArrayOfObjectSerializer260 : XmlSerializer1
	{
		// Token: 0x06000490 RID: 1168 RVA: 0x00017D20 File Offset: 0x00015F20
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("DelUserInfoAndAddToHistory", "http://www.jxteacher.com/");
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00017D32 File Offset: 0x00015F32
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write135_DelUserInfoAndAddToHistory((object[])objectToSerialize);
		}
	}
}
