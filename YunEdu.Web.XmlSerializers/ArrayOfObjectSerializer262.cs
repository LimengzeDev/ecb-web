using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200010B RID: 267
	public sealed class ArrayOfObjectSerializer262 : XmlSerializer1
	{
		// Token: 0x06000496 RID: 1174 RVA: 0x00017D74 File Offset: 0x00015F74
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("DelUserInfoAndAddToHistoryInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00017D86 File Offset: 0x00015F86
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write136_Item((object[])objectToSerialize);
		}
	}
}
