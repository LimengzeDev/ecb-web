using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000E5 RID: 229
	public sealed class ArrayOfObjectSerializer224 : XmlSerializer1
	{
		// Token: 0x06000424 RID: 1060 RVA: 0x00017738 File Offset: 0x00015938
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetSubjectCount", "http://www.jxteacher.com/");
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0001774A File Offset: 0x0001594A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write117_GetSubjectCount((object[])objectToSerialize);
		}
	}
}
