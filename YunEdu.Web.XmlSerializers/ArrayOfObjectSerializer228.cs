using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000E9 RID: 233
	public sealed class ArrayOfObjectSerializer228 : XmlSerializer1
	{
		// Token: 0x06000430 RID: 1072 RVA: 0x000177E0 File Offset: 0x000159E0
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetEliteTeaCount", "http://www.jxteacher.com/");
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x000177F2 File Offset: 0x000159F2
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write119_GetEliteTeaCount((object[])objectToSerialize);
		}
	}
}
