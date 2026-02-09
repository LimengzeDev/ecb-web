using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000147 RID: 327
	public sealed class ArrayOfObjectSerializer322 : XmlSerializer1
	{
		// Token: 0x0600054A RID: 1354 RVA: 0x0001874C File Offset: 0x0001694C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("CheckTeacherInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0001875E File Offset: 0x0001695E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write166_CheckTeacherInHeaders((object[])objectToSerialize);
		}
	}
}
