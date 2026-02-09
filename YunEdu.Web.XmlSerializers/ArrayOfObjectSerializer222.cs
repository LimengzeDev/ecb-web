using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000E3 RID: 227
	public sealed class ArrayOfObjectSerializer222 : XmlSerializer1
	{
		// Token: 0x0600041E RID: 1054 RVA: 0x000176E4 File Offset: 0x000158E4
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAgeCountInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x000176F6 File Offset: 0x000158F6
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write116_GetAgeCountInHeaders((object[])objectToSerialize);
		}
	}
}
