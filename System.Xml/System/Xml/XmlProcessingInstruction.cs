using System;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x0200011C RID: 284
	public class XmlProcessingInstruction : XmlLinkedNode
	{
		// Token: 0x0600141A RID: 5146 RVA: 0x00053E29 File Offset: 0x00052029
		protected internal XmlProcessingInstruction(string target, string data, XmlDocument doc) : base(doc)
		{
			this.target = target;
			this.data = data;
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x0600141B RID: 5147 RVA: 0x00053E40 File Offset: 0x00052040
		public override string Name
		{
			get
			{
				if (this.target != null)
				{
					return this.target;
				}
				return string.Empty;
			}
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x0600141C RID: 5148 RVA: 0x00053E56 File Offset: 0x00052056
		public override string LocalName
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x0600141D RID: 5149 RVA: 0x00053E5E File Offset: 0x0005205E
		// (set) Token: 0x0600141E RID: 5150 RVA: 0x00053E66 File Offset: 0x00052066
		public override string Value
		{
			get
			{
				return this.data;
			}
			set
			{
				this.Data = value;
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x0600141F RID: 5151 RVA: 0x00053E6F File Offset: 0x0005206F
		public string Target
		{
			get
			{
				return this.target;
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06001420 RID: 5152 RVA: 0x00053E77 File Offset: 0x00052077
		// (set) Token: 0x06001421 RID: 5153 RVA: 0x00053E80 File Offset: 0x00052080
		public string Data
		{
			get
			{
				return this.data;
			}
			set
			{
				XmlNode parentNode = this.ParentNode;
				XmlNodeChangedEventArgs eventArgs = this.GetEventArgs(this, parentNode, parentNode, this.data, value, XmlNodeChangedAction.Change);
				if (eventArgs != null)
				{
					this.BeforeEvent(eventArgs);
				}
				this.data = value;
				if (eventArgs != null)
				{
					this.AfterEvent(eventArgs);
				}
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06001422 RID: 5154 RVA: 0x00053EC1 File Offset: 0x000520C1
		// (set) Token: 0x06001423 RID: 5155 RVA: 0x00053EC9 File Offset: 0x000520C9
		public override string InnerText
		{
			get
			{
				return this.data;
			}
			set
			{
				this.Data = value;
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06001424 RID: 5156 RVA: 0x00053ED2 File Offset: 0x000520D2
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.ProcessingInstruction;
			}
		}

		// Token: 0x06001425 RID: 5157 RVA: 0x00053ED5 File Offset: 0x000520D5
		public override XmlNode CloneNode(bool deep)
		{
			return this.OwnerDocument.CreateProcessingInstruction(this.target, this.data);
		}

		// Token: 0x06001426 RID: 5158 RVA: 0x00053EEE File Offset: 0x000520EE
		public override void WriteTo(XmlWriter w)
		{
			w.WriteProcessingInstruction(this.target, this.data);
		}

		// Token: 0x06001427 RID: 5159 RVA: 0x00053F02 File Offset: 0x00052102
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06001428 RID: 5160 RVA: 0x00053F04 File Offset: 0x00052104
		internal override string XPLocalName
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06001429 RID: 5161 RVA: 0x00053F0C File Offset: 0x0005210C
		internal override XPathNodeType XPNodeType
		{
			get
			{
				return XPathNodeType.ProcessingInstruction;
			}
		}

		// Token: 0x04000586 RID: 1414
		private string target;

		// Token: 0x04000587 RID: 1415
		private string data;
	}
}
