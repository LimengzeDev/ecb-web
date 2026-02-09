using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000113 RID: 275
	public sealed class ArrayOfObjectSerializer270 : XmlSerializer1
	{
		// Token: 0x060004AE RID: 1198 RVA: 0x00017EC4 File Offset: 0x000160C4
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetDataInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00017ED6 File Offset: 0x000160D6
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write140_GetDataInHeaders((object[])objectToSerialize);
		}
	}
}
