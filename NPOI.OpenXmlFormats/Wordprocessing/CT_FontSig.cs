using System;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002E7 RID: 743
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_FontSig
	{
		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x06001FF4 RID: 8180 RVA: 0x0004FDD2 File Offset: 0x0004DFD2
		// (set) Token: 0x06001FF5 RID: 8181 RVA: 0x0004FDDA File Offset: 0x0004DFDA
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] usb0
		{
			get
			{
				return this.usb0Field;
			}
			set
			{
				this.usb0Field = value;
			}
		}

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x06001FF6 RID: 8182 RVA: 0x0004FDE3 File Offset: 0x0004DFE3
		// (set) Token: 0x06001FF7 RID: 8183 RVA: 0x0004FDEB File Offset: 0x0004DFEB
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] usb1
		{
			get
			{
				return this.usb1Field;
			}
			set
			{
				this.usb1Field = value;
			}
		}

		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x06001FF8 RID: 8184 RVA: 0x0004FDF4 File Offset: 0x0004DFF4
		// (set) Token: 0x06001FF9 RID: 8185 RVA: 0x0004FDFC File Offset: 0x0004DFFC
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] usb2
		{
			get
			{
				return this.usb2Field;
			}
			set
			{
				this.usb2Field = value;
			}
		}

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x06001FFA RID: 8186 RVA: 0x0004FE05 File Offset: 0x0004E005
		// (set) Token: 0x06001FFB RID: 8187 RVA: 0x0004FE0D File Offset: 0x0004E00D
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] usb3
		{
			get
			{
				return this.usb3Field;
			}
			set
			{
				this.usb3Field = value;
			}
		}

		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x06001FFC RID: 8188 RVA: 0x0004FE16 File Offset: 0x0004E016
		// (set) Token: 0x06001FFD RID: 8189 RVA: 0x0004FE1E File Offset: 0x0004E01E
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] csb0
		{
			get
			{
				return this.csb0Field;
			}
			set
			{
				this.csb0Field = value;
			}
		}

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x06001FFE RID: 8190 RVA: 0x0004FE27 File Offset: 0x0004E027
		// (set) Token: 0x06001FFF RID: 8191 RVA: 0x0004FE2F File Offset: 0x0004E02F
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] csb1
		{
			get
			{
				return this.csb1Field;
			}
			set
			{
				this.csb1Field = value;
			}
		}

		// Token: 0x04001157 RID: 4439
		private byte[] usb0Field;

		// Token: 0x04001158 RID: 4440
		private byte[] usb1Field;

		// Token: 0x04001159 RID: 4441
		private byte[] usb2Field;

		// Token: 0x0400115A RID: 4442
		private byte[] usb3Field;

		// Token: 0x0400115B RID: 4443
		private byte[] csb0Field;

		// Token: 0x0400115C RID: 4444
		private byte[] csb1Field;
	}
}
