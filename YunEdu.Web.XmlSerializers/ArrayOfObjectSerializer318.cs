using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000143 RID: 323
	public sealed class ArrayOfObjectSerializer318 : XmlSerializer1
	{
		// Token: 0x0600053E RID: 1342 RVA: 0x000186A4 File Offset: 0x000168A4
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetEliteTeaCountInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x000186B6 File Offset: 0x000168B6
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write164_GetEliteTeaCountInHeaders((object[])objectToSerialize);
		}
	}
}
