using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000EB RID: 235
	public sealed class ArrayOfObjectSerializer230 : XmlSerializer1
	{
		// Token: 0x06000436 RID: 1078 RVA: 0x00017834 File Offset: 0x00015A34
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetEliteTeaCountInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00017846 File Offset: 0x00015A46
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write120_GetEliteTeaCountInHeaders((object[])objectToSerialize);
		}
	}
}
