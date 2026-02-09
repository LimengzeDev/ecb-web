using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000554 RID: 1364
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_DbPr
	{
		// Token: 0x0600362F RID: 13871 RVA: 0x00085F86 File Offset: 0x00084186
		public CT_DbPr()
		{
			this.commandTypeField = 2U;
		}

		// Token: 0x170013FE RID: 5118
		// (get) Token: 0x06003630 RID: 13872 RVA: 0x00085F95 File Offset: 0x00084195
		// (set) Token: 0x06003631 RID: 13873 RVA: 0x00085F9D File Offset: 0x0008419D
		[XmlAttribute]
		public string connection
		{
			get
			{
				return this.connectionField;
			}
			set
			{
				this.connectionField = value;
			}
		}

		// Token: 0x170013FF RID: 5119
		// (get) Token: 0x06003632 RID: 13874 RVA: 0x00085FA6 File Offset: 0x000841A6
		// (set) Token: 0x06003633 RID: 13875 RVA: 0x00085FAE File Offset: 0x000841AE
		[XmlAttribute]
		public string command
		{
			get
			{
				return this.commandField;
			}
			set
			{
				this.commandField = value;
			}
		}

		// Token: 0x17001400 RID: 5120
		// (get) Token: 0x06003634 RID: 13876 RVA: 0x00085FB7 File Offset: 0x000841B7
		// (set) Token: 0x06003635 RID: 13877 RVA: 0x00085FBF File Offset: 0x000841BF
		[XmlAttribute]
		public string serverCommand
		{
			get
			{
				return this.serverCommandField;
			}
			set
			{
				this.serverCommandField = value;
			}
		}

		// Token: 0x17001401 RID: 5121
		// (get) Token: 0x06003636 RID: 13878 RVA: 0x00085FC8 File Offset: 0x000841C8
		// (set) Token: 0x06003637 RID: 13879 RVA: 0x00085FD0 File Offset: 0x000841D0
		[XmlAttribute]
		[DefaultValue(typeof(uint), "2")]
		public uint commandType
		{
			get
			{
				return this.commandTypeField;
			}
			set
			{
				this.commandTypeField = value;
			}
		}

		// Token: 0x04002279 RID: 8825
		private string connectionField;

		// Token: 0x0400227A RID: 8826
		private string commandField;

		// Token: 0x0400227B RID: 8827
		private string serverCommandField;

		// Token: 0x0400227C RID: 8828
		private uint commandTypeField;
	}
}
