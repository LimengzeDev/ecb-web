using System;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace YunEdu.Weixin.Entities
{
	// Token: 0x02000019 RID: 25
	public sealed class CData : IXmlSerializable
	{
		// Token: 0x06000086 RID: 134 RVA: 0x00005344 File Offset: 0x00003544
		public CData()
		{
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000534C File Offset: 0x0000354C
		public CData(string p_Value)
		{
			this.m_Value = p_Value;
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000088 RID: 136 RVA: 0x0000535B File Offset: 0x0000355B
		public string Value
		{
			get
			{
				return this.m_Value;
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00005363 File Offset: 0x00003563
		public void ReadXml(XmlReader reader)
		{
			this.m_Value = reader.ReadElementContentAsString();
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00005371 File Offset: 0x00003571
		public void WriteXml(XmlWriter writer)
		{
			writer.WriteCData(this.m_Value);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000537F File Offset: 0x0000357F
		public XmlSchema GetSchema()
		{
			return null;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00005382 File Offset: 0x00003582
		public override string ToString()
		{
			return this.m_Value;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000538A File Offset: 0x0000358A
		public static implicit operator string(CData element)
		{
			if (element != null)
			{
				return element.m_Value;
			}
			return null;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00005397 File Offset: 0x00003597
		public static implicit operator CData(string text)
		{
			return new CData(text);
		}

		// Token: 0x0400011C RID: 284
		private string m_Value;
	}
}
