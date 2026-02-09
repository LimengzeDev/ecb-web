using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000E7 RID: 231
	public sealed class ArrayOfObjectSerializer226 : XmlSerializer1
	{
		// Token: 0x0600042A RID: 1066 RVA: 0x0001778C File Offset: 0x0001598C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetSubjectCountInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0001779E File Offset: 0x0001599E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write118_GetSubjectCountInHeaders((object[])objectToSerialize);
		}
	}
}
