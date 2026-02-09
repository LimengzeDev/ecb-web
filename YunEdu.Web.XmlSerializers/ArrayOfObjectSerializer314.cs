using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200013F RID: 319
	public sealed class ArrayOfObjectSerializer314 : XmlSerializer1
	{
		// Token: 0x06000532 RID: 1330 RVA: 0x000185FC File Offset: 0x000167FC
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetSubjectCountInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0001860E File Offset: 0x0001680E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write162_GetSubjectCountInHeaders((object[])objectToSerialize);
		}
	}
}
