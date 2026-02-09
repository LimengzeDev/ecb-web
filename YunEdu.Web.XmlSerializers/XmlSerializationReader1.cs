using System;
using System.Data;
using System.Xml;
using System.Xml.Serialization;
using YunEdu.Web.cn.entinfo.sdk;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000003 RID: 3
	public class XmlSerializationReader1 : XmlSerializationReader
	{
		// Token: 0x060000BF RID: 191 RVA: 0x00005B38 File Offset: 0x00003D38
		public object[] Read5_gxmtResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id1_gxmtResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id3_gxmtResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:gxmtResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:gxmtResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:gxmtResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00005CC8 File Offset: 0x00003EC8
		public object[] Read6_gxmtResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00005D5C File Offset: 0x00003F5C
		public object[] Read7_fileMTResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id4_fileMTResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id5_fileMTResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:fileMTResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:fileMTResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:fileMTResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00005EEC File Offset: 0x000040EC
		public object[] Read8_fileMTResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00005F80 File Offset: 0x00004180
		public object[] Read9_mmsFileMTResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id6_mmsFileMTResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id7_mmsFileMTResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:mmsFileMTResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:mmsFileMTResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:mmsFileMTResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00006110 File Offset: 0x00004310
		public object[] Read10_mmsFileMTResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x000061A4 File Offset: 0x000043A4
		public object[] Read11_mdMmsSendResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id8_mdMmsSendResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id9_mdMmsSendResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:mdMmsSendResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:mdMmsSendResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:mdMmsSendResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00006334 File Offset: 0x00004534
		public object[] Read12_mdMmsSendResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x000063C8 File Offset: 0x000045C8
		public object[] Read13_mdMmsSend_exResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id10_mdMmsSend_exResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id11_mdMmsSend_exResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:mdMmsSend_exResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:mdMmsSend_exResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:mdMmsSend_exResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00006558 File Offset: 0x00004758
		public object[] Read14_mdMmsSend_exResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x000065EC File Offset: 0x000047EC
		public object[] Read15_mdMmsSend_uexResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id12_mdMmsSend_uexResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id13_mdMmsSend_uexResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:mdMmsSend_uexResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:mdMmsSend_uexResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:mdMmsSend_uexResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000677C File Offset: 0x0000497C
		public object[] Read16_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00006810 File Offset: 0x00004A10
		public object[] Read17_mdMmsSendFResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id14_mdMmsSendFResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id15_mdMmsSendFResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:mdMmsSendFResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:mdMmsSendFResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:mdMmsSendFResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000069A0 File Offset: 0x00004BA0
		public object[] Read18_mdMmsSendFResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00006A34 File Offset: 0x00004C34
		public object[] Read19_mdAudioSendResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id16_mdAudioSendResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id17_mdAudioSendResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:mdAudioSendResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:mdAudioSendResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:mdAudioSendResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00006BC4 File Offset: 0x00004DC4
		public object[] Read20_mdAudioSendResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00006C58 File Offset: 0x00004E58
		public object[] Read21_mdFaxSendResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id18_mdFaxSendResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id19_mdFaxSendResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:mdFaxSendResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:mdFaxSendResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:mdFaxSendResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00006DE8 File Offset: 0x00004FE8
		public object[] Read22_mdFaxSendResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00006E7C File Offset: 0x0000507C
		public object[] Read23_mdMmsReceiveResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id20_mdMmsReceiveResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id21_mdMmsReceiveResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:mdMmsReceiveResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:mdMmsReceiveResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:mdMmsReceiveResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000700C File Offset: 0x0000520C
		public object[] Read24_mdMmsReceiveResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x000070A0 File Offset: 0x000052A0
		public object[] Read25_MongateCsSpSendSmsNewResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id22_MongateCsSpSendSmsNewResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id23_MongateCsSpSendSmsNewResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:MongateCsSpSendSmsNewResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:MongateCsSpSendSmsNewResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:MongateCsSpSendSmsNewResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00007230 File Offset: 0x00005430
		public object[] Read26_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x000072C4 File Offset: 0x000054C4
		public object[] Read27_MongateCsGetSmsExExResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id24_MongateCsGetSmsExExResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id25_MongateCsGetSmsExExResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								if (!base.ReadNull())
								{
									string[] array3 = null;
									int num3 = 0;
									if (base.Reader.IsEmptyElement)
									{
										base.Reader.Skip();
									}
									else
									{
										base.Reader.ReadStartElement();
										base.Reader.MoveToContent();
										int num4 = 0;
										int readerCount3 = base.ReaderCount;
										while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
										{
											if (base.Reader.NodeType == XmlNodeType.Element)
											{
												if (base.Reader.LocalName == this.id26_string && base.Reader.NamespaceURI == this.id2_httptempuriorg)
												{
													if (base.ReadNull())
													{
														array3 = (string[])base.EnsureArrayIndex(array3, num3, typeof(string));
														array3[num3++] = null;
													}
													else
													{
														array3 = (string[])base.EnsureArrayIndex(array3, num3, typeof(string));
														array3[num3++] = base.Reader.ReadElementString();
													}
												}
												else
												{
													base.UnknownNode(null, "http://tempuri.org/:string");
												}
											}
											else
											{
												base.UnknownNode(null, "http://tempuri.org/:string");
											}
											base.Reader.MoveToContent();
											base.CheckReaderCount(ref num4, ref readerCount3);
										}
										base.ReadEndElement();
									}
									array[0] = (string[])base.ShrinkArray(array3, num3, typeof(string), false);
								}
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:MongateCsGetSmsExExResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:MongateCsGetSmsExExResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:MongateCsGetSmsExExResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x000075B8 File Offset: 0x000057B8
		public object[] Read28_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000764C File Offset: 0x0000584C
		public object[] Read29_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id27_Item, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id28_Item && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								if (!base.ReadNull())
								{
									string[] array3 = null;
									int num3 = 0;
									if (base.Reader.IsEmptyElement)
									{
										base.Reader.Skip();
									}
									else
									{
										base.Reader.ReadStartElement();
										base.Reader.MoveToContent();
										int num4 = 0;
										int readerCount3 = base.ReaderCount;
										while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
										{
											if (base.Reader.NodeType == XmlNodeType.Element)
											{
												if (base.Reader.LocalName == this.id26_string && base.Reader.NamespaceURI == this.id2_httptempuriorg)
												{
													if (base.ReadNull())
													{
														array3 = (string[])base.EnsureArrayIndex(array3, num3, typeof(string));
														array3[num3++] = null;
													}
													else
													{
														array3 = (string[])base.EnsureArrayIndex(array3, num3, typeof(string));
														array3[num3++] = base.Reader.ReadElementString();
													}
												}
												else
												{
													base.UnknownNode(null, "http://tempuri.org/:string");
												}
											}
											else
											{
												base.UnknownNode(null, "http://tempuri.org/:string");
											}
											base.Reader.MoveToContent();
											base.CheckReaderCount(ref num4, ref readerCount3);
										}
										base.ReadEndElement();
									}
									array[0] = (string[])base.ShrinkArray(array3, num3, typeof(string), false);
								}
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:MongateCsGetStatusReportExExResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:MongateCsGetStatusReportExExResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:MongateCsGetStatusReportExExResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00007940 File Offset: 0x00005B40
		public object[] Read30_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x000079D4 File Offset: 0x00005BD4
		public object[] Read31_bianliangResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id29_bianliangResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id30_bianliangResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:bianliangResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:bianliangResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:bianliangResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00007B64 File Offset: 0x00005D64
		public object[] Read32_bianliangResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00007BF8 File Offset: 0x00005DF8
		public object[] Read33_RegisterResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id31_RegisterResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id32_RegisterResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:RegisterResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:RegisterResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:RegisterResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00007D88 File Offset: 0x00005F88
		public object[] Read34_RegisterResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00007E1C File Offset: 0x0000601C
		public object[] Read35_GetFlagResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id33_GetFlagResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id34_GetFlagResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:GetFlagResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:GetFlagResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:GetFlagResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00007FAC File Offset: 0x000061AC
		public object[] Read36_GetFlagResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00008040 File Offset: 0x00006240
		public object[] Read37_SMSTestResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id35_SMSTestResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id36_SMSTestResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:SMSTestResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:SMSTestResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:SMSTestResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000081D0 File Offset: 0x000063D0
		public object[] Read38_SMSTestResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00008264 File Offset: 0x00006464
		public object[] Read39_TestCodeResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id37_TestCodeResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id38_TestCodeResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:TestCodeResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:TestCodeResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:TestCodeResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x000083F4 File Offset: 0x000065F4
		public object[] Read40_TestCodeResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00008488 File Offset: 0x00006688
		public object[] Read41_GetAllInfoResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id39_GetAllInfoResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id40_GetAllInfoResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = this.Read2_RegistryInfo(false, true);
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:GetAllInfoResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:GetAllInfoResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:GetAllInfoResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00008618 File Offset: 0x00006818
		public object[] Read42_GetAllInfoResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x000086AC File Offset: 0x000068AC
		public object[] Read43_GetAllInfo2Response()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id41_GetAllInfo2Response, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id42_GetAllInfo2Result && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = this.Read3_RegistryInfo2(false, true);
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:GetAllInfo2Result");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:GetAllInfo2Result");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:GetAllInfo2Response");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0000883C File Offset: 0x00006A3C
		public object[] Read44_GetAllInfo2ResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x000088D0 File Offset: 0x00006AD0
		public object[] Read45_SetGaoDuanResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[]
			{
				0.0
			};
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id43_SetGaoDuanResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id44_SetGaoDuanResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = XmlConvert.ToDouble(base.Reader.ReadElementString());
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:SetGaoDuanResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:SetGaoDuanResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:SetGaoDuanResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00008A80 File Offset: 0x00006C80
		public object[] Read46_SetGaoDuanResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00008B14 File Offset: 0x00006D14
		public object[] Read47_GetGaoDuanResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id45_GetGaoDuanResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id46_GetGaoDuanResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:GetGaoDuanResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:GetGaoDuanResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:GetGaoDuanResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00008CA4 File Offset: 0x00006EA4
		public object[] Read48_GetGaoDuanResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00008D38 File Offset: 0x00006F38
		public object[] Read49_mtResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id47_mtResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id48_mtResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:mtResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:mtResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:mtResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00008EC8 File Offset: 0x000070C8
		public object[] Read50_mtResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00008F5C File Offset: 0x0000715C
		public object[] Read51_mdSmsSendResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id49_mdSmsSendResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id50_mdSmsSendResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:mdSmsSendResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:mdSmsSendResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:mdSmsSendResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x000090EC File Offset: 0x000072EC
		public object[] Read52_mdSmsSendResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00009180 File Offset: 0x00007380
		public object[] Read53_mdSmsSend_uResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id51_mdSmsSend_uResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id52_mdSmsSend_uResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:mdSmsSend_uResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:mdSmsSend_uResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:mdSmsSend_uResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00009310 File Offset: 0x00007510
		public object[] Read54_mdSmsSend_uResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x000093A4 File Offset: 0x000075A4
		public object[] Read55_mdSmsSend_DESResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id53_mdSmsSend_DESResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id54_mdSmsSend_DESResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:mdSmsSend_DESResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:mdSmsSend_DESResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:mdSmsSend_DESResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00009534 File Offset: 0x00007734
		public object[] Read56_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x000095C8 File Offset: 0x000077C8
		public object[] Read57_mdSmsSend_AESResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id55_mdSmsSend_AESResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id56_mdSmsSend_AESResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:mdSmsSend_AESResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:mdSmsSend_AESResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:mdSmsSend_AESResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00009758 File Offset: 0x00007958
		public object[] Read58_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x000097EC File Offset: 0x000079EC
		public object[] Read59_mdSmsSend_gResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id57_mdSmsSend_gResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id58_mdSmsSend_gResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:mdSmsSend_gResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:mdSmsSend_gResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:mdSmsSend_gResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000997C File Offset: 0x00007B7C
		public object[] Read60_mdSmsSend_gResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00009A10 File Offset: 0x00007C10
		public object[] Read61_moResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id59_moResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id60_moResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:moResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:moResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:moResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00009BA0 File Offset: 0x00007DA0
		public object[] Read62_moResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00009C34 File Offset: 0x00007E34
		public object[] Read63_mo2Response()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id61_mo2Response, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id62_mo2Result && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:mo2Result");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:mo2Result");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:mo2Response");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00009DC4 File Offset: 0x00007FC4
		public object[] Read64_mo2ResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00009E58 File Offset: 0x00008058
		public object[] Read65_reportResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id63_reportResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id64_reportResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:reportResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:reportResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:reportResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00009FE8 File Offset: 0x000081E8
		public object[] Read66_reportResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000A07C File Offset: 0x0000827C
		public object[] Read67_report2Response()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id65_report2Response, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id66_report2Result && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:report2Result");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:report2Result");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:report2Response");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000A20C File Offset: 0x0000840C
		public object[] Read68_report2ResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000A2A0 File Offset: 0x000084A0
		public object[] Read69_report2DESResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id67_report2DESResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id68_report2DESResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:report2DESResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:report2DESResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:report2DESResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0000A430 File Offset: 0x00008630
		public object[] Read70_report2DESResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000A4C4 File Offset: 0x000086C4
		public object[] Read71_msgidResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id69_msgidResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id70_msgidResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:msgidResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:msgidResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:msgidResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000A654 File Offset: 0x00008854
		public object[] Read72_msgidResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0000A6E8 File Offset: 0x000088E8
		public object[] Read73_balanceResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id71_balanceResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id72_balanceResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:balanceResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:balanceResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:balanceResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000A878 File Offset: 0x00008A78
		public object[] Read74_balanceResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000A90C File Offset: 0x00008B0C
		public object[] Read75_SendSMSResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id73_SendSMSResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id74_SendSMSResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:SendSMSResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:SendSMSResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:SendSMSResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000AA9C File Offset: 0x00008C9C
		public object[] Read76_SendSMSResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0000AB30 File Offset: 0x00008D30
		public object[] Read77_SendSMS_RResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id75_SendSMS_RResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id76_SendSMS_RResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:SendSMS_RResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:SendSMS_RResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:SendSMS_RResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000ACC0 File Offset: 0x00008EC0
		public object[] Read78_SendSMS_RResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000AD54 File Offset: 0x00008F54
		public object[] Read79_SendSMSExResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id77_SendSMSExResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id78_SendSMSExResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:SendSMSExResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:SendSMSExResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:SendSMSExResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0000AEE4 File Offset: 0x000090E4
		public object[] Read80_SendSMSExResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000AF78 File Offset: 0x00009178
		public object[] Read81_SendSMSEx_RResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id79_SendSMSEx_RResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id80_SendSMSEx_RResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:SendSMSEx_RResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:SendSMSEx_RResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:SendSMSEx_RResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0000B108 File Offset: 0x00009308
		public object[] Read82_SendSMSEx_RResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000B19C File Offset: 0x0000939C
		public object[] Read83_UnRegisterResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id81_UnRegisterResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id82_UnRegisterResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:UnRegisterResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:UnRegisterResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:UnRegisterResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x0000B32C File Offset: 0x0000952C
		public object[] Read84_UnRegisterResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0000B3C0 File Offset: 0x000095C0
		public object[] Read85_ChargUpResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id83_ChargUpResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id84_ChargUpResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:ChargUpResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:ChargUpResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:ChargUpResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0000B550 File Offset: 0x00009750
		public object[] Read86_ChargUpResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0000B5E4 File Offset: 0x000097E4
		public object[] Read87_GetBalanceResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id85_GetBalanceResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id86_GetBalanceResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:GetBalanceResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:GetBalanceResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:GetBalanceResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0000B774 File Offset: 0x00009974
		public object[] Read88_GetBalanceResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x0000B808 File Offset: 0x00009A08
		public object[] Read89_GetStatusResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id87_GetStatusResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id88_GetStatusResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:GetStatusResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:GetStatusResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:GetStatusResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0000B998 File Offset: 0x00009B98
		public object[] Read90_GetStatusResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000BA2C File Offset: 0x00009C2C
		public object[] Read91_GetCodeResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id89_GetCodeResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id90_GetCodeResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:GetCodeResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:GetCodeResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:GetCodeResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0000BBBC File Offset: 0x00009DBC
		public object[] Read92_GetCodeResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0000BC50 File Offset: 0x00009E50
		public object[] Read93_UDPPwdResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id91_UDPPwdResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id92_UDPPwdResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:UDPPwdResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:UDPPwdResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:UDPPwdResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0000BDE0 File Offset: 0x00009FE0
		public object[] Read94_UDPPwdResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x0000BE74 File Offset: 0x0000A074
		public object[] Read95_UDPSIGNResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id93_UDPSIGNResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id94_UDPSIGNResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:UDPSIGNResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:UDPSIGNResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:UDPSIGNResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0000C004 File Offset: 0x0000A204
		public object[] Read96_UDPSIGNResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0000C098 File Offset: 0x0000A298
		public object[] Read97_UDPSIGNEXResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id95_UDPSIGNEXResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id96_UDPSIGNEXResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:UDPSIGNEXResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:UDPSIGNEXResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:UDPSIGNEXResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0000C228 File Offset: 0x0000A428
		public object[] Read98_UDPSIGNEXResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0000C2BC File Offset: 0x0000A4BC
		public object[] Read99_RECSMSResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id97_RECSMSResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id98_RECSMSResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								if (!base.ReadNull())
								{
									MOBody[] array3 = null;
									int num3 = 0;
									if (base.Reader.IsEmptyElement)
									{
										base.Reader.Skip();
									}
									else
									{
										base.Reader.ReadStartElement();
										base.Reader.MoveToContent();
										int num4 = 0;
										int readerCount3 = base.ReaderCount;
										while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
										{
											if (base.Reader.NodeType == XmlNodeType.Element)
											{
												if (base.Reader.LocalName == this.id99_MOBody && base.Reader.NamespaceURI == this.id2_httptempuriorg)
												{
													array3 = (MOBody[])base.EnsureArrayIndex(array3, num3, typeof(MOBody));
													array3[num3++] = this.Read4_MOBody(true, true);
												}
												else
												{
													base.UnknownNode(null, "http://tempuri.org/:MOBody");
												}
											}
											else
											{
												base.UnknownNode(null, "http://tempuri.org/:MOBody");
											}
											base.Reader.MoveToContent();
											base.CheckReaderCount(ref num4, ref readerCount3);
										}
										base.ReadEndElement();
									}
									array[0] = (MOBody[])base.ShrinkArray(array3, num3, typeof(MOBody), false);
								}
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:RECSMSResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:RECSMSResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:RECSMSResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x0000C578 File Offset: 0x0000A778
		public object[] Read100_RECSMSResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600011F RID: 287 RVA: 0x0000C60C File Offset: 0x0000A80C
		public object[] Read101_RECSMSExResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id100_RECSMSExResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id101_RECSMSExResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								if (!base.ReadNull())
								{
									MOBody[] array3 = null;
									int num3 = 0;
									if (base.Reader.IsEmptyElement)
									{
										base.Reader.Skip();
									}
									else
									{
										base.Reader.ReadStartElement();
										base.Reader.MoveToContent();
										int num4 = 0;
										int readerCount3 = base.ReaderCount;
										while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
										{
											if (base.Reader.NodeType == XmlNodeType.Element)
											{
												if (base.Reader.LocalName == this.id99_MOBody && base.Reader.NamespaceURI == this.id2_httptempuriorg)
												{
													array3 = (MOBody[])base.EnsureArrayIndex(array3, num3, typeof(MOBody));
													array3[num3++] = this.Read4_MOBody(true, true);
												}
												else
												{
													base.UnknownNode(null, "http://tempuri.org/:MOBody");
												}
											}
											else
											{
												base.UnknownNode(null, "http://tempuri.org/:MOBody");
											}
											base.Reader.MoveToContent();
											base.CheckReaderCount(ref num4, ref readerCount3);
										}
										base.ReadEndElement();
									}
									array[0] = (MOBody[])base.ShrinkArray(array3, num3, typeof(MOBody), false);
								}
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:RECSMSExResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:RECSMSExResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:RECSMSExResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000120 RID: 288 RVA: 0x0000C8C8 File Offset: 0x0000AAC8
		public object[] Read102_RECSMSExResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0000C95C File Offset: 0x0000AB5C
		public object[] Read103_RECSMS_UTF8Response()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id102_RECSMS_UTF8Response, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id103_RECSMS_UTF8Result && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								if (!base.ReadNull())
								{
									MOBody[] array3 = null;
									int num3 = 0;
									if (base.Reader.IsEmptyElement)
									{
										base.Reader.Skip();
									}
									else
									{
										base.Reader.ReadStartElement();
										base.Reader.MoveToContent();
										int num4 = 0;
										int readerCount3 = base.ReaderCount;
										while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
										{
											if (base.Reader.NodeType == XmlNodeType.Element)
											{
												if (base.Reader.LocalName == this.id99_MOBody && base.Reader.NamespaceURI == this.id2_httptempuriorg)
												{
													array3 = (MOBody[])base.EnsureArrayIndex(array3, num3, typeof(MOBody));
													array3[num3++] = this.Read4_MOBody(true, true);
												}
												else
												{
													base.UnknownNode(null, "http://tempuri.org/:MOBody");
												}
											}
											else
											{
												base.UnknownNode(null, "http://tempuri.org/:MOBody");
											}
											base.Reader.MoveToContent();
											base.CheckReaderCount(ref num4, ref readerCount3);
										}
										base.ReadEndElement();
									}
									array[0] = (MOBody[])base.ShrinkArray(array3, num3, typeof(MOBody), false);
								}
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:RECSMS_UTF8Result");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:RECSMS_UTF8Result");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:RECSMS_UTF8Response");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x0000CC18 File Offset: 0x0000AE18
		public object[] Read104_RECSMS_UTF8ResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x0000CCAC File Offset: 0x0000AEAC
		public object[] Read105_RECSMSEx_UTF8Response()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id104_RECSMSEx_UTF8Response, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id105_RECSMSEx_UTF8Result && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								if (!base.ReadNull())
								{
									MOBody[] array3 = null;
									int num3 = 0;
									if (base.Reader.IsEmptyElement)
									{
										base.Reader.Skip();
									}
									else
									{
										base.Reader.ReadStartElement();
										base.Reader.MoveToContent();
										int num4 = 0;
										int readerCount3 = base.ReaderCount;
										while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
										{
											if (base.Reader.NodeType == XmlNodeType.Element)
											{
												if (base.Reader.LocalName == this.id99_MOBody && base.Reader.NamespaceURI == this.id2_httptempuriorg)
												{
													array3 = (MOBody[])base.EnsureArrayIndex(array3, num3, typeof(MOBody));
													array3[num3++] = this.Read4_MOBody(true, true);
												}
												else
												{
													base.UnknownNode(null, "http://tempuri.org/:MOBody");
												}
											}
											else
											{
												base.UnknownNode(null, "http://tempuri.org/:MOBody");
											}
											base.Reader.MoveToContent();
											base.CheckReaderCount(ref num4, ref readerCount3);
										}
										base.ReadEndElement();
									}
									array[0] = (MOBody[])base.ShrinkArray(array3, num3, typeof(MOBody), false);
								}
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:RECSMSEx_UTF8Result");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:RECSMSEx_UTF8Result");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:RECSMSEx_UTF8Response");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0000CF68 File Offset: 0x0000B168
		public object[] Read106_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x0000CFFC File Offset: 0x0000B1FC
		public object[] Read107_GetUserCountResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id106_GetUserCountResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id108_GetUserCountResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetUserCountResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetUserCountResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetUserCountResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x0000D18C File Offset: 0x0000B38C
		public object[] Read108_GetUserCountResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0000D220 File Offset: 0x0000B420
		public object[] Read109_GetAuditCountResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id109_GetAuditCountResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id110_GetAuditCountResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetAuditCountResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetAuditCountResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetAuditCountResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0000D3B0 File Offset: 0x0000B5B0
		public object[] Read110_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x0000D444 File Offset: 0x0000B644
		public object[] Read111_GetAddInfomationCountResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id111_GetAddInfomationCountResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id112_GetAddInfomationCountResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetAddInfomationCountResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetAddInfomationCountResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetAddInfomationCountResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0000D5D4 File Offset: 0x0000B7D4
		public object[] Read112_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000D668 File Offset: 0x0000B868
		public object[] Read113_GetSexCountResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id113_GetSexCountResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id114_GetSexCountResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetSexCountResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetSexCountResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetSexCountResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000D7F8 File Offset: 0x0000B9F8
		public object[] Read114_GetSexCountResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0000D88C File Offset: 0x0000BA8C
		public object[] Read115_GetAgeCountResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id115_GetAgeCountResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id116_GetAgeCountResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetAgeCountResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetAgeCountResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetAgeCountResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0000DA1C File Offset: 0x0000BC1C
		public object[] Read116_GetAgeCountResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0000DAB0 File Offset: 0x0000BCB0
		public object[] Read117_GetSubjectCountResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id117_GetSubjectCountResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id118_GetSubjectCountResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetSubjectCountResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetSubjectCountResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetSubjectCountResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x0000DC40 File Offset: 0x0000BE40
		public object[] Read118_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0000DCD4 File Offset: 0x0000BED4
		public object[] Read119_GetEliteTeaCountResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id119_GetEliteTeaCountResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id120_GetEliteTeaCountResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetEliteTeaCountResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetEliteTeaCountResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetEliteTeaCountResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0000DE64 File Offset: 0x0000C064
		public object[] Read120_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0000DEF8 File Offset: 0x0000C0F8
		public object[] Read121_CheckTeacherResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[]
			{
				0
			};
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id121_CheckTeacherResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id122_CheckTeacherResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = XmlConvert.ToInt32(base.Reader.ReadElementString());
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:CheckTeacherResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:CheckTeacherResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:CheckTeacherResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0000E0A0 File Offset: 0x0000C2A0
		public object[] Read122_CheckTeacherResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000E134 File Offset: 0x0000C334
		public object[] Read123_CheckIdCardResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[]
			{
				false
			};
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id123_CheckIdCardResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id124_CheckIdCardResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = XmlConvert.ToBoolean(base.Reader.ReadElementString());
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:CheckIdCardResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:CheckIdCardResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:CheckIdCardResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000E2DC File Offset: 0x0000C4DC
		public object[] Read124_CheckIdCardResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0000E370 File Offset: 0x0000C570
		public object[] Read125_GetStatisticsResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id125_GetStatisticsResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id126_GetStatisticsResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = (DataSet)base.ReadSerializable(new DataSet());
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetStatisticsResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetStatisticsResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetStatisticsResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0000E508 File Offset: 0x0000C708
		public object[] Read126_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0000E59C File Offset: 0x0000C79C
		public object[] Read127_GetDataSetResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id127_GetDataSetResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id128_GetDataSetResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = (DataSet)base.ReadSerializable(new DataSet());
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetDataSetResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetDataSetResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetDataSetResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0000E734 File Offset: 0x0000C934
		public object[] Read128_GetDataSetResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0000E7C8 File Offset: 0x0000C9C8
		public object[] Read129_GetUserTransferResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id129_GetUserTransferResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id130_GetUserTransferResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetUserTransferResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetUserTransferResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetUserTransferResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0000E958 File Offset: 0x0000CB58
		public object[] Read130_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0000E9EC File Offset: 0x0000CBEC
		public object[] Read131_GetUserInfomationResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id131_GetUserInfomationResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id132_GetUserInfomationResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = (DataSet)base.ReadSerializable(new DataSet());
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetUserInfomationResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetUserInfomationResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetUserInfomationResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0000EB84 File Offset: 0x0000CD84
		public object[] Read132_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0000EC18 File Offset: 0x0000CE18
		public object[] Read133_GetTeacherInfomationResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id133_GetTeacherInfomationResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id134_GetTeacherInfomationResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = (DataSet)base.ReadSerializable(new DataSet());
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetTeacherInfomationResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetTeacherInfomationResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetTeacherInfomationResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000EDB0 File Offset: 0x0000CFB0
		public object[] Read134_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0000EE44 File Offset: 0x0000D044
		public object[] Read135_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id135_Item, this.id107_httpwwwjxteachercom))
				{
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							base.UnknownNode(array, "");
						}
						else
						{
							base.UnknownNode(array, "");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:DelUserInfoAndAddToHistoryResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0000EF8C File Offset: 0x0000D18C
		public object[] Read136_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0000F020 File Offset: 0x0000D220
		public object[] Read137_GetCountryCountyResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id136_GetCountryCountyResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id137_GetCountryCountyResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetCountryCountyResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetCountryCountyResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetCountryCountyResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x0000F1B0 File Offset: 0x0000D3B0
		public object[] Read138_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0000F244 File Offset: 0x0000D444
		public object[] Read139_GetDataResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id138_GetDataResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id139_GetDataResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = (DataSet)base.ReadSerializable(new DataSet());
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetDataResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetDataResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetDataResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000146 RID: 326 RVA: 0x0000F3DC File Offset: 0x0000D5DC
		public object[] Read140_GetDataResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000147 RID: 327 RVA: 0x0000F470 File Offset: 0x0000D670
		public object[] Read141_GetDataCountResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[]
			{
				0
			};
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id140_GetDataCountResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id141_GetDataCountResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = XmlConvert.ToInt32(base.Reader.ReadElementString());
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetDataCountResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetDataCountResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetDataCountResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000148 RID: 328 RVA: 0x0000F618 File Offset: 0x0000D818
		public object[] Read142_GetDataCountResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0000F6AC File Offset: 0x0000D8AC
		public object[] Read143_GetUserStatusResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id142_GetUserStatusResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id143_GetUserStatusResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetUserStatusResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetUserStatusResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetUserStatusResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0000F83C File Offset: 0x0000DA3C
		public object[] Read144_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0000F8D0 File Offset: 0x0000DAD0
		public object[] Read145_GetUserColumnToStrResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id144_GetUserColumnToStrResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id145_GetUserColumnToStrResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetUserColumnToStrResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetUserColumnToStrResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetUserColumnToStrResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000FA60 File Offset: 0x0000DC60
		public object[] Read146_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0000FAF4 File Offset: 0x0000DCF4
		public object[] Read147_GetSchoolCountResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id146_GetSchoolCountResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id147_GetSchoolCountResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetSchoolCountResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetSchoolCountResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetSchoolCountResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0000FC84 File Offset: 0x0000DE84
		public object[] Read148_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0000FD18 File Offset: 0x0000DF18
		public object[] Read149_CreateSiteUsersResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[]
			{
				0
			};
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id148_CreateSiteUsersResponse, this.id2_httptempuriorg))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id149_CreateSiteUsersResult && base.Reader.NamespaceURI == this.id2_httptempuriorg)
							{
								array[0] = XmlConvert.ToInt32(base.Reader.ReadElementString());
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://tempuri.org/:CreateSiteUsersResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://tempuri.org/:CreateSiteUsersResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://tempuri.org/:CreateSiteUsersResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000FEC0 File Offset: 0x0000E0C0
		public object[] Read150_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0000FF54 File Offset: 0x0000E154
		public object[] Read151_GetUserCountResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id106_GetUserCountResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id108_GetUserCountResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetUserCountResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetUserCountResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetUserCountResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000152 RID: 338 RVA: 0x000100E4 File Offset: 0x0000E2E4
		public object[] Read152_GetUserCountResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00010178 File Offset: 0x0000E378
		public object[] Read153_GetAuditCountResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id109_GetAuditCountResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id110_GetAuditCountResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetAuditCountResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetAuditCountResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetAuditCountResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00010308 File Offset: 0x0000E508
		public object[] Read154_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0001039C File Offset: 0x0000E59C
		public object[] Read155_GetAddInfomationCountResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id111_GetAddInfomationCountResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id112_GetAddInfomationCountResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetAddInfomationCountResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetAddInfomationCountResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetAddInfomationCountResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0001052C File Offset: 0x0000E72C
		public object[] Read156_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000157 RID: 343 RVA: 0x000105C0 File Offset: 0x0000E7C0
		public object[] Read157_GetSexCountResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id113_GetSexCountResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id114_GetSexCountResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetSexCountResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetSexCountResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetSexCountResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00010750 File Offset: 0x0000E950
		public object[] Read158_GetSexCountResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x000107E4 File Offset: 0x0000E9E4
		public object[] Read159_GetAgeCountResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id115_GetAgeCountResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id116_GetAgeCountResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetAgeCountResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetAgeCountResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetAgeCountResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00010974 File Offset: 0x0000EB74
		public object[] Read160_GetAgeCountResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00010A08 File Offset: 0x0000EC08
		public object[] Read161_GetSubjectCountResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id117_GetSubjectCountResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id118_GetSubjectCountResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetSubjectCountResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetSubjectCountResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetSubjectCountResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00010B98 File Offset: 0x0000ED98
		public object[] Read162_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00010C2C File Offset: 0x0000EE2C
		public object[] Read163_GetEliteTeaCountResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id119_GetEliteTeaCountResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id120_GetEliteTeaCountResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetEliteTeaCountResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetEliteTeaCountResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetEliteTeaCountResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00010DBC File Offset: 0x0000EFBC
		public object[] Read164_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00010E50 File Offset: 0x0000F050
		public object[] Read165_CheckTeacherResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[]
			{
				0
			};
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id121_CheckTeacherResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id122_CheckTeacherResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = XmlConvert.ToInt32(base.Reader.ReadElementString());
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:CheckTeacherResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:CheckTeacherResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:CheckTeacherResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00010FF8 File Offset: 0x0000F1F8
		public object[] Read166_CheckTeacherResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0001108C File Offset: 0x0000F28C
		public object[] Read167_CheckIdCardResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[]
			{
				false
			};
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id123_CheckIdCardResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id124_CheckIdCardResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = XmlConvert.ToBoolean(base.Reader.ReadElementString());
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:CheckIdCardResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:CheckIdCardResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:CheckIdCardResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00011234 File Offset: 0x0000F434
		public object[] Read168_CheckIdCardResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x000112C8 File Offset: 0x0000F4C8
		public object[] Read169_GetStatisticsResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id125_GetStatisticsResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id126_GetStatisticsResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = (DataSet)base.ReadSerializable(new DataSet());
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetStatisticsResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetStatisticsResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetStatisticsResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00011460 File Offset: 0x0000F660
		public object[] Read170_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x000114F4 File Offset: 0x0000F6F4
		public object[] Read171_GetDataSetResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id127_GetDataSetResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id128_GetDataSetResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = (DataSet)base.ReadSerializable(new DataSet());
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetDataSetResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetDataSetResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetDataSetResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0001168C File Offset: 0x0000F88C
		public object[] Read172_GetDataSetResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00011720 File Offset: 0x0000F920
		public object[] Read173_GetUserTransferResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id129_GetUserTransferResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id130_GetUserTransferResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetUserTransferResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetUserTransferResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetUserTransferResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x000118B0 File Offset: 0x0000FAB0
		public object[] Read174_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00011944 File Offset: 0x0000FB44
		public object[] Read175_GetUserInfomationResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id131_GetUserInfomationResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id132_GetUserInfomationResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = (DataSet)base.ReadSerializable(new DataSet());
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetUserInfomationResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetUserInfomationResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetUserInfomationResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00011ADC File Offset: 0x0000FCDC
		public object[] Read176_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00011B70 File Offset: 0x0000FD70
		public object[] Read177_GetTeacherInfomationResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id133_GetTeacherInfomationResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id134_GetTeacherInfomationResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = (DataSet)base.ReadSerializable(new DataSet());
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetTeacherInfomationResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetTeacherInfomationResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetTeacherInfomationResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00011D08 File Offset: 0x0000FF08
		public object[] Read178_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00011D9C File Offset: 0x0000FF9C
		public object[] Read179_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id135_Item, this.id107_httpwwwjxteachercom))
				{
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							base.UnknownNode(array, "");
						}
						else
						{
							base.UnknownNode(array, "");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:DelUserInfoAndAddToHistoryResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00011EE4 File Offset: 0x000100E4
		public object[] Read180_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00011F78 File Offset: 0x00010178
		public object[] Read181_GetCountryCountyResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id136_GetCountryCountyResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id137_GetCountryCountyResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetCountryCountyResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetCountryCountyResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetCountryCountyResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00012108 File Offset: 0x00010308
		public object[] Read182_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0001219C File Offset: 0x0001039C
		public object[] Read183_GetDataResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id138_GetDataResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id139_GetDataResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = (DataSet)base.ReadSerializable(new DataSet());
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetDataResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetDataResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetDataResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00012334 File Offset: 0x00010534
		public object[] Read184_GetDataResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x000123C8 File Offset: 0x000105C8
		public object[] Read185_GetDataCountResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[]
			{
				0
			};
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id140_GetDataCountResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id141_GetDataCountResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = XmlConvert.ToInt32(base.Reader.ReadElementString());
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetDataCountResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetDataCountResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetDataCountResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00012570 File Offset: 0x00010770
		public object[] Read186_GetDataCountResponseOutHeaders()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00012604 File Offset: 0x00010804
		public object[] Read187_GetUserStatusResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id142_GetUserStatusResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id143_GetUserStatusResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetUserStatusResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetUserStatusResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetUserStatusResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00012794 File Offset: 0x00010994
		public object[] Read188_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00012828 File Offset: 0x00010A28
		public object[] Read189_GetUserColumnToStrResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id144_GetUserColumnToStrResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id145_GetUserColumnToStrResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetUserColumnToStrResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetUserColumnToStrResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetUserColumnToStrResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x000129B8 File Offset: 0x00010BB8
		public object[] Read190_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00012A4C File Offset: 0x00010C4C
		public object[] Read191_GetSchoolCountResponse()
		{
			base.Reader.MoveToContent();
			object[] array = new object[1];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.IsStartElement(this.id146_GetSchoolCountResponse, this.id107_httpwwwjxteachercom))
				{
					bool[] array2 = new bool[1];
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
						base.Reader.MoveToContent();
						continue;
					}
					base.Reader.ReadStartElement();
					base.Reader.MoveToContent();
					int num2 = 0;
					int readerCount2 = base.ReaderCount;
					while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
					{
						if (base.Reader.NodeType == XmlNodeType.Element)
						{
							if (!array2[0] && base.Reader.LocalName == this.id147_GetSchoolCountResult && base.Reader.NamespaceURI == this.id107_httpwwwjxteachercom)
							{
								array[0] = base.Reader.ReadElementString();
								array2[0] = true;
							}
							else
							{
								base.UnknownNode(array, "http://www.jxteacher.com/:GetSchoolCountResult");
							}
						}
						else
						{
							base.UnknownNode(array, "http://www.jxteacher.com/:GetSchoolCountResult");
						}
						base.Reader.MoveToContent();
						base.CheckReaderCount(ref num2, ref readerCount2);
					}
					base.ReadEndElement();
				}
				else
				{
					base.UnknownNode(null, "http://www.jxteacher.com/:GetSchoolCountResponse");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00012BDC File Offset: 0x00010DDC
		public object[] Read192_Item()
		{
			base.Reader.MoveToContent();
			object[] array = new object[0];
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					base.UnknownNode(array, "");
				}
				else
				{
					base.UnknownNode(array, "");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			return array;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00012C70 File Offset: 0x00010E70
		private MOBody Read4_MOBody(bool isNullable, bool checkType)
		{
			XmlQualifiedName xmlQualifiedName = checkType ? base.GetXsiType() : null;
			bool flag = false;
			if (isNullable)
			{
				flag = base.ReadNull();
			}
			if (checkType && !(xmlQualifiedName == null) && (xmlQualifiedName.Name != this.id99_MOBody || xmlQualifiedName.Namespace != this.id2_httptempuriorg))
			{
				throw base.CreateUnknownTypeException(xmlQualifiedName);
			}
			if (flag)
			{
				return null;
			}
			MOBody mobody = new MOBody();
			bool[] array = new bool[6];
			while (base.Reader.MoveToNextAttribute())
			{
				if (!base.IsXmlnsAttribute(base.Reader.Name))
				{
					base.UnknownNode(mobody);
				}
			}
			base.Reader.MoveToElement();
			if (base.Reader.IsEmptyElement)
			{
				base.Reader.Skip();
				return mobody;
			}
			base.Reader.ReadStartElement();
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					if (!array[0] && base.Reader.LocalName == this.id150_total_num && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						mobody.total_num = base.Reader.ReadElementString();
						array[0] = true;
					}
					else if (!array[1] && base.Reader.LocalName == this.id151_this_num && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						mobody.this_num = base.Reader.ReadElementString();
						array[1] = true;
					}
					else if (!array[2] && base.Reader.LocalName == this.id152_recvtel && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						mobody.recvtel = base.Reader.ReadElementString();
						array[2] = true;
					}
					else if (!array[3] && base.Reader.LocalName == this.id153_sender && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						mobody.sender = base.Reader.ReadElementString();
						array[3] = true;
					}
					else if (!array[4] && base.Reader.LocalName == this.id154_content && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						mobody.content = base.Reader.ReadElementString();
						array[4] = true;
					}
					else if (!array[5] && base.Reader.LocalName == this.id155_recdate && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						mobody.recdate = base.Reader.ReadElementString();
						array[5] = true;
					}
					else
					{
						base.UnknownNode(mobody, "http://tempuri.org/:total_num, http://tempuri.org/:this_num, http://tempuri.org/:recvtel, http://tempuri.org/:sender, http://tempuri.org/:content, http://tempuri.org/:recdate");
					}
				}
				else
				{
					base.UnknownNode(mobody, "http://tempuri.org/:total_num, http://tempuri.org/:this_num, http://tempuri.org/:recvtel, http://tempuri.org/:sender, http://tempuri.org/:content, http://tempuri.org/:recdate");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			base.ReadEndElement();
			return mobody;
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00012F50 File Offset: 0x00011150
		private RegistryInfo2 Read3_RegistryInfo2(bool isNullable, bool checkType)
		{
			XmlQualifiedName xmlQualifiedName = checkType ? base.GetXsiType() : null;
			bool flag = false;
			if (isNullable)
			{
				flag = base.ReadNull();
			}
			if (checkType && !(xmlQualifiedName == null) && (xmlQualifiedName.Name != this.id156_RegistryInfo2 || xmlQualifiedName.Namespace != this.id2_httptempuriorg))
			{
				throw base.CreateUnknownTypeException(xmlQualifiedName);
			}
			if (flag)
			{
				return null;
			}
			RegistryInfo2 registryInfo = new RegistryInfo2();
			bool[] array = new bool[26];
			while (base.Reader.MoveToNextAttribute())
			{
				if (!base.IsXmlnsAttribute(base.Reader.Name))
				{
					base.UnknownNode(registryInfo);
				}
			}
			base.Reader.MoveToElement();
			if (base.Reader.IsEmptyElement)
			{
				base.Reader.Skip();
				return registryInfo;
			}
			base.Reader.ReadStartElement();
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					if (!array[0] && base.Reader.LocalName == this.id157_RESULT && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.RESULT = base.Reader.ReadElementString();
						array[0] = true;
					}
					else if (!array[1] && base.Reader.LocalName == this.id158_REGISTRYCODE && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.REGISTRYCODE = base.Reader.ReadElementString();
						array[1] = true;
					}
					else if (!array[2] && base.Reader.LocalName == this.id159_SERVICECODE && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.SERVICECODE = base.Reader.ReadElementString();
						array[2] = true;
					}
					else if (!array[3] && base.Reader.LocalName == this.id160_BALANCE && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.BALANCE = base.Reader.ReadElementString();
						array[3] = true;
					}
					else if (!array[4] && base.Reader.LocalName == this.id161_CREATEDATE && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.CREATEDATE = base.Reader.ReadElementString();
						array[4] = true;
					}
					else if (!array[5] && base.Reader.LocalName == this.id162_REGISTRYSTATEID && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.REGISTRYSTATEID = base.Reader.ReadElementString();
						array[5] = true;
					}
					else if (!array[6] && base.Reader.LocalName == this.id163_PRIORITY && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.PRIORITY = base.Reader.ReadElementString();
						array[6] = true;
					}
					else if (!array[7] && base.Reader.LocalName == this.id164_FIRSTREGISTRYDATE && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.FIRSTREGISTRYDATE = base.Reader.ReadElementString();
						array[7] = true;
					}
					else if (!array[8] && base.Reader.LocalName == this.id165_REGISTRYDATE && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.REGISTRYDATE = base.Reader.ReadElementString();
						array[8] = true;
					}
					else if (!array[9] && base.Reader.LocalName == this.id166_AGENTID && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.AGENTID = base.Reader.ReadElementString();
						array[9] = true;
					}
					else if (!array[10] && base.Reader.LocalName == this.id167_PRODUCTNAME && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.PRODUCTNAME = base.Reader.ReadElementString();
						array[10] = true;
					}
					else if (!array[11] && base.Reader.LocalName == this.id168_DESTMOBILE && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.DESTMOBILE = base.Reader.ReadElementString();
						array[11] = true;
					}
					else if (!array[12] && base.Reader.LocalName == this.id169_FLAG && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.FLAG = base.Reader.ReadElementString();
						array[12] = true;
					}
					else if (!array[13] && base.Reader.LocalName == this.id170_REPLYCONTENT && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.REPLYCONTENT = base.Reader.ReadElementString();
						array[13] = true;
					}
					else if (!array[14] && base.Reader.LocalName == this.id171_ISRETURN && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.ISRETURN = base.Reader.ReadElementString();
						array[14] = true;
					}
					else if (!array[15] && base.Reader.LocalName == this.id172_VERSION && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.VERSION = base.Reader.ReadElementString();
						array[15] = true;
					}
					else if (!array[16] && base.Reader.LocalName == this.id173_GRADE && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.GRADE = base.Reader.ReadElementString();
						array[16] = true;
					}
					else if (!array[17] && base.Reader.LocalName == this.id174_PARENT && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.PARENT = base.Reader.ReadElementString();
						array[17] = true;
					}
					else if (!array[18] && base.Reader.LocalName == this.id175_SUBSIDIARY && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.SUBSIDIARY = base.Reader.ReadElementString();
						array[18] = true;
					}
					else if (!array[19] && base.Reader.LocalName == this.id176_ROLES && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.ROLES = base.Reader.ReadElementString();
						array[19] = true;
					}
					else if (!array[20] && base.Reader.LocalName == this.id177_BALSTATUS && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.BALSTATUS = base.Reader.ReadElementString();
						array[20] = true;
					}
					else if (!array[21] && base.Reader.LocalName == this.id178_DISCOUNT && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.DISCOUNT = base.Reader.ReadElementString();
						array[21] = true;
					}
					else if (!array[22] && base.Reader.LocalName == this.id179_SLIST && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.SLIST = base.Reader.ReadElementString();
						array[22] = true;
					}
					else if (!array[23] && base.Reader.LocalName == this.id180_POPM && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.POPM = base.Reader.ReadElementString();
						array[23] = true;
					}
					else if (!array[24] && base.Reader.LocalName == this.id181_UPDATE && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.UPDATE = base.Reader.ReadElementString();
						array[24] = true;
					}
					else if (!array[25] && base.Reader.LocalName == this.id182_MMS && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.MMS = base.Reader.ReadElementString();
						array[25] = true;
					}
					else
					{
						base.UnknownNode(registryInfo, "http://tempuri.org/:RESULT, http://tempuri.org/:REGISTRYCODE, http://tempuri.org/:SERVICECODE, http://tempuri.org/:BALANCE, http://tempuri.org/:CREATEDATE, http://tempuri.org/:REGISTRYSTATEID, http://tempuri.org/:PRIORITY, http://tempuri.org/:FIRSTREGISTRYDATE, http://tempuri.org/:REGISTRYDATE, http://tempuri.org/:AGENTID, http://tempuri.org/:PRODUCTNAME, http://tempuri.org/:DESTMOBILE, http://tempuri.org/:FLAG, http://tempuri.org/:REPLYCONTENT, http://tempuri.org/:ISRETURN, http://tempuri.org/:VERSION, http://tempuri.org/:GRADE, http://tempuri.org/:PARENT, http://tempuri.org/:SUBSIDIARY, http://tempuri.org/:ROLES, http://tempuri.org/:BALSTATUS, http://tempuri.org/:DISCOUNT, http://tempuri.org/:SLIST, http://tempuri.org/:POPM, http://tempuri.org/:UPDATE, http://tempuri.org/:MMS");
					}
				}
				else
				{
					base.UnknownNode(registryInfo, "http://tempuri.org/:RESULT, http://tempuri.org/:REGISTRYCODE, http://tempuri.org/:SERVICECODE, http://tempuri.org/:BALANCE, http://tempuri.org/:CREATEDATE, http://tempuri.org/:REGISTRYSTATEID, http://tempuri.org/:PRIORITY, http://tempuri.org/:FIRSTREGISTRYDATE, http://tempuri.org/:REGISTRYDATE, http://tempuri.org/:AGENTID, http://tempuri.org/:PRODUCTNAME, http://tempuri.org/:DESTMOBILE, http://tempuri.org/:FLAG, http://tempuri.org/:REPLYCONTENT, http://tempuri.org/:ISRETURN, http://tempuri.org/:VERSION, http://tempuri.org/:GRADE, http://tempuri.org/:PARENT, http://tempuri.org/:SUBSIDIARY, http://tempuri.org/:ROLES, http://tempuri.org/:BALSTATUS, http://tempuri.org/:DISCOUNT, http://tempuri.org/:SLIST, http://tempuri.org/:POPM, http://tempuri.org/:UPDATE, http://tempuri.org/:MMS");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			base.ReadEndElement();
			return registryInfo;
		}

		// Token: 0x0600017D RID: 381 RVA: 0x000137B4 File Offset: 0x000119B4
		private RegistryInfo Read2_RegistryInfo(bool isNullable, bool checkType)
		{
			XmlQualifiedName xmlQualifiedName = checkType ? base.GetXsiType() : null;
			bool flag = false;
			if (isNullable)
			{
				flag = base.ReadNull();
			}
			if (checkType && !(xmlQualifiedName == null) && (xmlQualifiedName.Name != this.id183_RegistryInfo || xmlQualifiedName.Namespace != this.id2_httptempuriorg))
			{
				throw base.CreateUnknownTypeException(xmlQualifiedName);
			}
			if (flag)
			{
				return null;
			}
			RegistryInfo registryInfo = new RegistryInfo();
			bool[] array = new bool[22];
			while (base.Reader.MoveToNextAttribute())
			{
				if (!base.IsXmlnsAttribute(base.Reader.Name))
				{
					base.UnknownNode(registryInfo);
				}
			}
			base.Reader.MoveToElement();
			if (base.Reader.IsEmptyElement)
			{
				base.Reader.Skip();
				return registryInfo;
			}
			base.Reader.ReadStartElement();
			base.Reader.MoveToContent();
			int num = 0;
			int readerCount = base.ReaderCount;
			while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
			{
				if (base.Reader.NodeType == XmlNodeType.Element)
				{
					if (!array[0] && base.Reader.LocalName == this.id157_RESULT && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.RESULT = base.Reader.ReadElementString();
						array[0] = true;
					}
					else if (!array[1] && base.Reader.LocalName == this.id158_REGISTRYCODE && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.REGISTRYCODE = base.Reader.ReadElementString();
						array[1] = true;
					}
					else if (!array[2] && base.Reader.LocalName == this.id159_SERVICECODE && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.SERVICECODE = base.Reader.ReadElementString();
						array[2] = true;
					}
					else if (!array[3] && base.Reader.LocalName == this.id160_BALANCE && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.BALANCE = base.Reader.ReadElementString();
						array[3] = true;
					}
					else if (!array[4] && base.Reader.LocalName == this.id161_CREATEDATE && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.CREATEDATE = base.Reader.ReadElementString();
						array[4] = true;
					}
					else if (!array[5] && base.Reader.LocalName == this.id162_REGISTRYSTATEID && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.REGISTRYSTATEID = base.Reader.ReadElementString();
						array[5] = true;
					}
					else if (!array[6] && base.Reader.LocalName == this.id163_PRIORITY && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.PRIORITY = base.Reader.ReadElementString();
						array[6] = true;
					}
					else if (!array[7] && base.Reader.LocalName == this.id164_FIRSTREGISTRYDATE && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.FIRSTREGISTRYDATE = base.Reader.ReadElementString();
						array[7] = true;
					}
					else if (!array[8] && base.Reader.LocalName == this.id165_REGISTRYDATE && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.REGISTRYDATE = base.Reader.ReadElementString();
						array[8] = true;
					}
					else if (!array[9] && base.Reader.LocalName == this.id166_AGENTID && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.AGENTID = base.Reader.ReadElementString();
						array[9] = true;
					}
					else if (!array[10] && base.Reader.LocalName == this.id167_PRODUCTNAME && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.PRODUCTNAME = base.Reader.ReadElementString();
						array[10] = true;
					}
					else if (!array[11] && base.Reader.LocalName == this.id168_DESTMOBILE && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.DESTMOBILE = base.Reader.ReadElementString();
						array[11] = true;
					}
					else if (!array[12] && base.Reader.LocalName == this.id169_FLAG && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.FLAG = base.Reader.ReadElementString();
						array[12] = true;
					}
					else if (!array[13] && base.Reader.LocalName == this.id170_REPLYCONTENT && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.REPLYCONTENT = base.Reader.ReadElementString();
						array[13] = true;
					}
					else if (!array[14] && base.Reader.LocalName == this.id171_ISRETURN && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.ISRETURN = base.Reader.ReadElementString();
						array[14] = true;
					}
					else if (!array[15] && base.Reader.LocalName == this.id172_VERSION && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.VERSION = base.Reader.ReadElementString();
						array[15] = true;
					}
					else if (!array[16] && base.Reader.LocalName == this.id173_GRADE && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.GRADE = base.Reader.ReadElementString();
						array[16] = true;
					}
					else if (!array[17] && base.Reader.LocalName == this.id174_PARENT && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.PARENT = base.Reader.ReadElementString();
						array[17] = true;
					}
					else if (!array[18] && base.Reader.LocalName == this.id175_SUBSIDIARY && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.SUBSIDIARY = base.Reader.ReadElementString();
						array[18] = true;
					}
					else if (!array[19] && base.Reader.LocalName == this.id176_ROLES && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.ROLES = base.Reader.ReadElementString();
						array[19] = true;
					}
					else if (!array[20] && base.Reader.LocalName == this.id177_BALSTATUS && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.BALSTATUS = base.Reader.ReadElementString();
						array[20] = true;
					}
					else if (!array[21] && base.Reader.LocalName == this.id178_DISCOUNT && base.Reader.NamespaceURI == this.id2_httptempuriorg)
					{
						registryInfo.DISCOUNT = base.Reader.ReadElementString();
						array[21] = true;
					}
					else
					{
						base.UnknownNode(registryInfo, "http://tempuri.org/:RESULT, http://tempuri.org/:REGISTRYCODE, http://tempuri.org/:SERVICECODE, http://tempuri.org/:BALANCE, http://tempuri.org/:CREATEDATE, http://tempuri.org/:REGISTRYSTATEID, http://tempuri.org/:PRIORITY, http://tempuri.org/:FIRSTREGISTRYDATE, http://tempuri.org/:REGISTRYDATE, http://tempuri.org/:AGENTID, http://tempuri.org/:PRODUCTNAME, http://tempuri.org/:DESTMOBILE, http://tempuri.org/:FLAG, http://tempuri.org/:REPLYCONTENT, http://tempuri.org/:ISRETURN, http://tempuri.org/:VERSION, http://tempuri.org/:GRADE, http://tempuri.org/:PARENT, http://tempuri.org/:SUBSIDIARY, http://tempuri.org/:ROLES, http://tempuri.org/:BALSTATUS, http://tempuri.org/:DISCOUNT");
					}
				}
				else
				{
					base.UnknownNode(registryInfo, "http://tempuri.org/:RESULT, http://tempuri.org/:REGISTRYCODE, http://tempuri.org/:SERVICECODE, http://tempuri.org/:BALANCE, http://tempuri.org/:CREATEDATE, http://tempuri.org/:REGISTRYSTATEID, http://tempuri.org/:PRIORITY, http://tempuri.org/:FIRSTREGISTRYDATE, http://tempuri.org/:REGISTRYDATE, http://tempuri.org/:AGENTID, http://tempuri.org/:PRODUCTNAME, http://tempuri.org/:DESTMOBILE, http://tempuri.org/:FLAG, http://tempuri.org/:REPLYCONTENT, http://tempuri.org/:ISRETURN, http://tempuri.org/:VERSION, http://tempuri.org/:GRADE, http://tempuri.org/:PARENT, http://tempuri.org/:SUBSIDIARY, http://tempuri.org/:ROLES, http://tempuri.org/:BALSTATUS, http://tempuri.org/:DISCOUNT");
				}
				base.Reader.MoveToContent();
				base.CheckReaderCount(ref num, ref readerCount);
			}
			base.ReadEndElement();
			return registryInfo;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00013EFC File Offset: 0x000120FC
		protected override void InitCallbacks()
		{
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00013F00 File Offset: 0x00012100
		protected override void InitIDs()
		{
			this.id72_balanceResult = base.Reader.NameTable.Add("balanceResult");
			this.id98_RECSMSResult = base.Reader.NameTable.Add("RECSMSResult");
			this.id1_gxmtResponse = base.Reader.NameTable.Add("gxmtResponse");
			this.id169_FLAG = base.Reader.NameTable.Add("FLAG");
			this.id70_msgidResult = base.Reader.NameTable.Add("msgidResult");
			this.id89_GetCodeResponse = base.Reader.NameTable.Add("GetCodeResponse");
			this.id75_SendSMS_RResponse = base.Reader.NameTable.Add("SendSMS_RResponse");
			this.id30_bianliangResult = base.Reader.NameTable.Add("bianliangResult");
			this.id134_GetTeacherInfomationResult = base.Reader.NameTable.Add("GetTeacherInfomationResult");
			this.id122_CheckTeacherResult = base.Reader.NameTable.Add("CheckTeacherResult");
			this.id129_GetUserTransferResponse = base.Reader.NameTable.Add("GetUserTransferResponse");
			this.id38_TestCodeResult = base.Reader.NameTable.Add("TestCodeResult");
			this.id33_GetFlagResponse = base.Reader.NameTable.Add("GetFlagResponse");
			this.id126_GetStatisticsResult = base.Reader.NameTable.Add("GetStatisticsResult");
			this.id179_SLIST = base.Reader.NameTable.Add("SLIST");
			this.id18_mdFaxSendResponse = base.Reader.NameTable.Add("mdFaxSendResponse");
			this.id147_GetSchoolCountResult = base.Reader.NameTable.Add("GetSchoolCountResult");
			this.id97_RECSMSResponse = base.Reader.NameTable.Add("RECSMSResponse");
			this.id16_mdAudioSendResponse = base.Reader.NameTable.Add("mdAudioSendResponse");
			this.id8_mdMmsSendResponse = base.Reader.NameTable.Add("mdMmsSendResponse");
			this.id37_TestCodeResponse = base.Reader.NameTable.Add("TestCodeResponse");
			this.id164_FIRSTREGISTRYDATE = base.Reader.NameTable.Add("FIRSTREGISTRYDATE");
			this.id17_mdAudioSendResult = base.Reader.NameTable.Add("mdAudioSendResult");
			this.id52_mdSmsSend_uResult = base.Reader.NameTable.Add("mdSmsSend_uResult");
			this.id60_moResult = base.Reader.NameTable.Add("moResult");
			this.id168_DESTMOBILE = base.Reader.NameTable.Add("DESTMOBILE");
			this.id58_mdSmsSend_gResult = base.Reader.NameTable.Add("mdSmsSend_gResult");
			this.id29_bianliangResponse = base.Reader.NameTable.Add("bianliangResponse");
			this.id136_GetCountryCountyResponse = base.Reader.NameTable.Add("GetCountryCountyResponse");
			this.id166_AGENTID = base.Reader.NameTable.Add("AGENTID");
			this.id172_VERSION = base.Reader.NameTable.Add("VERSION");
			this.id41_GetAllInfo2Response = base.Reader.NameTable.Add("GetAllInfo2Response");
			this.id109_GetAuditCountResponse = base.Reader.NameTable.Add("GetAuditCountResponse");
			this.id11_mdMmsSend_exResult = base.Reader.NameTable.Add("mdMmsSend_exResult");
			this.id82_UnRegisterResult = base.Reader.NameTable.Add("UnRegisterResult");
			this.id152_recvtel = base.Reader.NameTable.Add("recvtel");
			this.id131_GetUserInfomationResponse = base.Reader.NameTable.Add("GetUserInfomationResponse");
			this.id107_httpwwwjxteachercom = base.Reader.NameTable.Add("http://www.jxteacher.com/");
			this.id130_GetUserTransferResult = base.Reader.NameTable.Add("GetUserTransferResult");
			this.id110_GetAuditCountResult = base.Reader.NameTable.Add("GetAuditCountResult");
			this.id28_Item = base.Reader.NameTable.Add("MongateCsGetStatusReportExExResult");
			this.id159_SERVICECODE = base.Reader.NameTable.Add("SERVICECODE");
			this.id85_GetBalanceResponse = base.Reader.NameTable.Add("GetBalanceResponse");
			this.id54_mdSmsSend_DESResult = base.Reader.NameTable.Add("mdSmsSend_DESResult");
			this.id132_GetUserInfomationResult = base.Reader.NameTable.Add("GetUserInfomationResult");
			this.id113_GetSexCountResponse = base.Reader.NameTable.Add("GetSexCountResponse");
			this.id151_this_num = base.Reader.NameTable.Add("this_num");
			this.id128_GetDataSetResult = base.Reader.NameTable.Add("GetDataSetResult");
			this.id118_GetSubjectCountResult = base.Reader.NameTable.Add("GetSubjectCountResult");
			this.id127_GetDataSetResponse = base.Reader.NameTable.Add("GetDataSetResponse");
			this.id93_UDPSIGNResponse = base.Reader.NameTable.Add("UDPSIGNResponse");
			this.id106_GetUserCountResponse = base.Reader.NameTable.Add("GetUserCountResponse");
			this.id157_RESULT = base.Reader.NameTable.Add("RESULT");
			this.id55_mdSmsSend_AESResponse = base.Reader.NameTable.Add("mdSmsSend_AESResponse");
			this.id175_SUBSIDIARY = base.Reader.NameTable.Add("SUBSIDIARY");
			this.id49_mdSmsSendResponse = base.Reader.NameTable.Add("mdSmsSendResponse");
			this.id84_ChargUpResult = base.Reader.NameTable.Add("ChargUpResult");
			this.id112_GetAddInfomationCountResult = base.Reader.NameTable.Add("GetAddInfomationCountResult");
			this.id104_RECSMSEx_UTF8Response = base.Reader.NameTable.Add("RECSMSEx_UTF8Response");
			this.id137_GetCountryCountyResult = base.Reader.NameTable.Add("GetCountryCountyResult");
			this.id36_SMSTestResult = base.Reader.NameTable.Add("SMSTestResult");
			this.id35_SMSTestResponse = base.Reader.NameTable.Add("SMSTestResponse");
			this.id150_total_num = base.Reader.NameTable.Add("total_num");
			this.id144_GetUserColumnToStrResponse = base.Reader.NameTable.Add("GetUserColumnToStrResponse");
			this.id174_PARENT = base.Reader.NameTable.Add("PARENT");
			this.id47_mtResponse = base.Reader.NameTable.Add("mtResponse");
			this.id44_SetGaoDuanResult = base.Reader.NameTable.Add("SetGaoDuanResult");
			this.id102_RECSMS_UTF8Response = base.Reader.NameTable.Add("RECSMS_UTF8Response");
			this.id99_MOBody = base.Reader.NameTable.Add("MOBody");
			this.id74_SendSMSResult = base.Reader.NameTable.Add("SendSMSResult");
			this.id32_RegisterResult = base.Reader.NameTable.Add("RegisterResult");
			this.id78_SendSMSExResult = base.Reader.NameTable.Add("SendSMSExResult");
			this.id69_msgidResponse = base.Reader.NameTable.Add("msgidResponse");
			this.id124_CheckIdCardResult = base.Reader.NameTable.Add("CheckIdCardResult");
			this.id91_UDPPwdResponse = base.Reader.NameTable.Add("UDPPwdResponse");
			this.id117_GetSubjectCountResponse = base.Reader.NameTable.Add("GetSubjectCountResponse");
			this.id121_CheckTeacherResponse = base.Reader.NameTable.Add("CheckTeacherResponse");
			this.id143_GetUserStatusResult = base.Reader.NameTable.Add("GetUserStatusResult");
			this.id40_GetAllInfoResult = base.Reader.NameTable.Add("GetAllInfoResult");
			this.id178_DISCOUNT = base.Reader.NameTable.Add("DISCOUNT");
			this.id4_fileMTResponse = base.Reader.NameTable.Add("fileMTResponse");
			this.id167_PRODUCTNAME = base.Reader.NameTable.Add("PRODUCTNAME");
			this.id20_mdMmsReceiveResponse = base.Reader.NameTable.Add("mdMmsReceiveResponse");
			this.id76_SendSMS_RResult = base.Reader.NameTable.Add("SendSMS_RResult");
			this.id145_GetUserColumnToStrResult = base.Reader.NameTable.Add("GetUserColumnToStrResult");
			this.id71_balanceResponse = base.Reader.NameTable.Add("balanceResponse");
			this.id139_GetDataResult = base.Reader.NameTable.Add("GetDataResult");
			this.id138_GetDataResponse = base.Reader.NameTable.Add("GetDataResponse");
			this.id103_RECSMS_UTF8Result = base.Reader.NameTable.Add("RECSMS_UTF8Result");
			this.id182_MMS = base.Reader.NameTable.Add("MMS");
			this.id19_mdFaxSendResult = base.Reader.NameTable.Add("mdFaxSendResult");
			this.id24_MongateCsGetSmsExExResponse = base.Reader.NameTable.Add("MongateCsGetSmsExExResponse");
			this.id62_mo2Result = base.Reader.NameTable.Add("mo2Result");
			this.id79_SendSMSEx_RResponse = base.Reader.NameTable.Add("SendSMSEx_RResponse");
			this.id50_mdSmsSendResult = base.Reader.NameTable.Add("mdSmsSendResult");
			this.id88_GetStatusResult = base.Reader.NameTable.Add("GetStatusResult");
			this.id39_GetAllInfoResponse = base.Reader.NameTable.Add("GetAllInfoResponse");
			this.id46_GetGaoDuanResult = base.Reader.NameTable.Add("GetGaoDuanResult");
			this.id176_ROLES = base.Reader.NameTable.Add("ROLES");
			this.id116_GetAgeCountResult = base.Reader.NameTable.Add("GetAgeCountResult");
			this.id154_content = base.Reader.NameTable.Add("content");
			this.id115_GetAgeCountResponse = base.Reader.NameTable.Add("GetAgeCountResponse");
			this.id158_REGISTRYCODE = base.Reader.NameTable.Add("REGISTRYCODE");
			this.id170_REPLYCONTENT = base.Reader.NameTable.Add("REPLYCONTENT");
			this.id100_RECSMSExResponse = base.Reader.NameTable.Add("RECSMSExResponse");
			this.id83_ChargUpResponse = base.Reader.NameTable.Add("ChargUpResponse");
			this.id48_mtResult = base.Reader.NameTable.Add("mtResult");
			this.id108_GetUserCountResult = base.Reader.NameTable.Add("GetUserCountResult");
			this.id45_GetGaoDuanResponse = base.Reader.NameTable.Add("GetGaoDuanResponse");
			this.id101_RECSMSExResult = base.Reader.NameTable.Add("RECSMSExResult");
			this.id68_report2DESResult = base.Reader.NameTable.Add("report2DESResult");
			this.id65_report2Response = base.Reader.NameTable.Add("report2Response");
			this.id177_BALSTATUS = base.Reader.NameTable.Add("BALSTATUS");
			this.id13_mdMmsSend_uexResult = base.Reader.NameTable.Add("mdMmsSend_uexResult");
			this.id43_SetGaoDuanResponse = base.Reader.NameTable.Add("SetGaoDuanResponse");
			this.id5_fileMTResult = base.Reader.NameTable.Add("fileMTResult");
			this.id96_UDPSIGNEXResult = base.Reader.NameTable.Add("UDPSIGNEXResult");
			this.id87_GetStatusResponse = base.Reader.NameTable.Add("GetStatusResponse");
			this.id73_SendSMSResponse = base.Reader.NameTable.Add("SendSMSResponse");
			this.id77_SendSMSExResponse = base.Reader.NameTable.Add("SendSMSExResponse");
			this.id26_string = base.Reader.NameTable.Add("string");
			this.id181_UPDATE = base.Reader.NameTable.Add("UPDATE");
			this.id142_GetUserStatusResponse = base.Reader.NameTable.Add("GetUserStatusResponse");
			this.id173_GRADE = base.Reader.NameTable.Add("GRADE");
			this.id21_mdMmsReceiveResult = base.Reader.NameTable.Add("mdMmsReceiveResult");
			this.id61_mo2Response = base.Reader.NameTable.Add("mo2Response");
			this.id123_CheckIdCardResponse = base.Reader.NameTable.Add("CheckIdCardResponse");
			this.id81_UnRegisterResponse = base.Reader.NameTable.Add("UnRegisterResponse");
			this.id9_mdMmsSendResult = base.Reader.NameTable.Add("mdMmsSendResult");
			this.id25_MongateCsGetSmsExExResult = base.Reader.NameTable.Add("MongateCsGetSmsExExResult");
			this.id51_mdSmsSend_uResponse = base.Reader.NameTable.Add("mdSmsSend_uResponse");
			this.id31_RegisterResponse = base.Reader.NameTable.Add("RegisterResponse");
			this.id171_ISRETURN = base.Reader.NameTable.Add("ISRETURN");
			this.id105_RECSMSEx_UTF8Result = base.Reader.NameTable.Add("RECSMSEx_UTF8Result");
			this.id6_mmsFileMTResponse = base.Reader.NameTable.Add("mmsFileMTResponse");
			this.id3_gxmtResult = base.Reader.NameTable.Add("gxmtResult");
			this.id140_GetDataCountResponse = base.Reader.NameTable.Add("GetDataCountResponse");
			this.id163_PRIORITY = base.Reader.NameTable.Add("PRIORITY");
			this.id133_GetTeacherInfomationResponse = base.Reader.NameTable.Add("GetTeacherInfomationResponse");
			this.id80_SendSMSEx_RResult = base.Reader.NameTable.Add("SendSMSEx_RResult");
			this.id59_moResponse = base.Reader.NameTable.Add("moResponse");
			this.id56_mdSmsSend_AESResult = base.Reader.NameTable.Add("mdSmsSend_AESResult");
			this.id2_httptempuriorg = base.Reader.NameTable.Add("http://tempuri.org/");
			this.id66_report2Result = base.Reader.NameTable.Add("report2Result");
			this.id125_GetStatisticsResponse = base.Reader.NameTable.Add("GetStatisticsResponse");
			this.id180_POPM = base.Reader.NameTable.Add("POPM");
			this.id10_mdMmsSend_exResponse = base.Reader.NameTable.Add("mdMmsSend_exResponse");
			this.id86_GetBalanceResult = base.Reader.NameTable.Add("GetBalanceResult");
			this.id135_Item = base.Reader.NameTable.Add("DelUserInfoAndAddToHistoryResponse");
			this.id94_UDPSIGNResult = base.Reader.NameTable.Add("UDPSIGNResult");
			this.id161_CREATEDATE = base.Reader.NameTable.Add("CREATEDATE");
			this.id67_report2DESResponse = base.Reader.NameTable.Add("report2DESResponse");
			this.id34_GetFlagResult = base.Reader.NameTable.Add("GetFlagResult");
			this.id92_UDPPwdResult = base.Reader.NameTable.Add("UDPPwdResult");
			this.id114_GetSexCountResult = base.Reader.NameTable.Add("GetSexCountResult");
			this.id155_recdate = base.Reader.NameTable.Add("recdate");
			this.id183_RegistryInfo = base.Reader.NameTable.Add("RegistryInfo");
			this.id27_Item = base.Reader.NameTable.Add("MongateCsGetStatusReportExExResponse");
			this.id14_mdMmsSendFResponse = base.Reader.NameTable.Add("mdMmsSendFResponse");
			this.id141_GetDataCountResult = base.Reader.NameTable.Add("GetDataCountResult");
			this.id53_mdSmsSend_DESResponse = base.Reader.NameTable.Add("mdSmsSend_DESResponse");
			this.id95_UDPSIGNEXResponse = base.Reader.NameTable.Add("UDPSIGNEXResponse");
			this.id64_reportResult = base.Reader.NameTable.Add("reportResult");
			this.id156_RegistryInfo2 = base.Reader.NameTable.Add("RegistryInfo2");
			this.id148_CreateSiteUsersResponse = base.Reader.NameTable.Add("CreateSiteUsersResponse");
			this.id162_REGISTRYSTATEID = base.Reader.NameTable.Add("REGISTRYSTATEID");
			this.id15_mdMmsSendFResult = base.Reader.NameTable.Add("mdMmsSendFResult");
			this.id165_REGISTRYDATE = base.Reader.NameTable.Add("REGISTRYDATE");
			this.id22_MongateCsSpSendSmsNewResponse = base.Reader.NameTable.Add("MongateCsSpSendSmsNewResponse");
			this.id160_BALANCE = base.Reader.NameTable.Add("BALANCE");
			this.id57_mdSmsSend_gResponse = base.Reader.NameTable.Add("mdSmsSend_gResponse");
			this.id23_MongateCsSpSendSmsNewResult = base.Reader.NameTable.Add("MongateCsSpSendSmsNewResult");
			this.id149_CreateSiteUsersResult = base.Reader.NameTable.Add("CreateSiteUsersResult");
			this.id90_GetCodeResult = base.Reader.NameTable.Add("GetCodeResult");
			this.id7_mmsFileMTResult = base.Reader.NameTable.Add("mmsFileMTResult");
			this.id120_GetEliteTeaCountResult = base.Reader.NameTable.Add("GetEliteTeaCountResult");
			this.id42_GetAllInfo2Result = base.Reader.NameTable.Add("GetAllInfo2Result");
			this.id119_GetEliteTeaCountResponse = base.Reader.NameTable.Add("GetEliteTeaCountResponse");
			this.id63_reportResponse = base.Reader.NameTable.Add("reportResponse");
			this.id111_GetAddInfomationCountResponse = base.Reader.NameTable.Add("GetAddInfomationCountResponse");
			this.id153_sender = base.Reader.NameTable.Add("sender");
			this.id12_mdMmsSend_uexResponse = base.Reader.NameTable.Add("mdMmsSend_uexResponse");
			this.id146_GetSchoolCountResponse = base.Reader.NameTable.Add("GetSchoolCountResponse");
		}

		// Token: 0x04000001 RID: 1
		private string id72_balanceResult;

		// Token: 0x04000002 RID: 2
		private string id98_RECSMSResult;

		// Token: 0x04000003 RID: 3
		private string id1_gxmtResponse;

		// Token: 0x04000004 RID: 4
		private string id169_FLAG;

		// Token: 0x04000005 RID: 5
		private string id70_msgidResult;

		// Token: 0x04000006 RID: 6
		private string id89_GetCodeResponse;

		// Token: 0x04000007 RID: 7
		private string id75_SendSMS_RResponse;

		// Token: 0x04000008 RID: 8
		private string id30_bianliangResult;

		// Token: 0x04000009 RID: 9
		private string id134_GetTeacherInfomationResult;

		// Token: 0x0400000A RID: 10
		private string id122_CheckTeacherResult;

		// Token: 0x0400000B RID: 11
		private string id129_GetUserTransferResponse;

		// Token: 0x0400000C RID: 12
		private string id38_TestCodeResult;

		// Token: 0x0400000D RID: 13
		private string id33_GetFlagResponse;

		// Token: 0x0400000E RID: 14
		private string id126_GetStatisticsResult;

		// Token: 0x0400000F RID: 15
		private string id179_SLIST;

		// Token: 0x04000010 RID: 16
		private string id18_mdFaxSendResponse;

		// Token: 0x04000011 RID: 17
		private string id147_GetSchoolCountResult;

		// Token: 0x04000012 RID: 18
		private string id97_RECSMSResponse;

		// Token: 0x04000013 RID: 19
		private string id16_mdAudioSendResponse;

		// Token: 0x04000014 RID: 20
		private string id8_mdMmsSendResponse;

		// Token: 0x04000015 RID: 21
		private string id37_TestCodeResponse;

		// Token: 0x04000016 RID: 22
		private string id164_FIRSTREGISTRYDATE;

		// Token: 0x04000017 RID: 23
		private string id17_mdAudioSendResult;

		// Token: 0x04000018 RID: 24
		private string id52_mdSmsSend_uResult;

		// Token: 0x04000019 RID: 25
		private string id60_moResult;

		// Token: 0x0400001A RID: 26
		private string id168_DESTMOBILE;

		// Token: 0x0400001B RID: 27
		private string id58_mdSmsSend_gResult;

		// Token: 0x0400001C RID: 28
		private string id29_bianliangResponse;

		// Token: 0x0400001D RID: 29
		private string id136_GetCountryCountyResponse;

		// Token: 0x0400001E RID: 30
		private string id166_AGENTID;

		// Token: 0x0400001F RID: 31
		private string id172_VERSION;

		// Token: 0x04000020 RID: 32
		private string id41_GetAllInfo2Response;

		// Token: 0x04000021 RID: 33
		private string id109_GetAuditCountResponse;

		// Token: 0x04000022 RID: 34
		private string id11_mdMmsSend_exResult;

		// Token: 0x04000023 RID: 35
		private string id82_UnRegisterResult;

		// Token: 0x04000024 RID: 36
		private string id152_recvtel;

		// Token: 0x04000025 RID: 37
		private string id131_GetUserInfomationResponse;

		// Token: 0x04000026 RID: 38
		private string id107_httpwwwjxteachercom;

		// Token: 0x04000027 RID: 39
		private string id130_GetUserTransferResult;

		// Token: 0x04000028 RID: 40
		private string id110_GetAuditCountResult;

		// Token: 0x04000029 RID: 41
		private string id28_Item;

		// Token: 0x0400002A RID: 42
		private string id159_SERVICECODE;

		// Token: 0x0400002B RID: 43
		private string id85_GetBalanceResponse;

		// Token: 0x0400002C RID: 44
		private string id54_mdSmsSend_DESResult;

		// Token: 0x0400002D RID: 45
		private string id132_GetUserInfomationResult;

		// Token: 0x0400002E RID: 46
		private string id113_GetSexCountResponse;

		// Token: 0x0400002F RID: 47
		private string id151_this_num;

		// Token: 0x04000030 RID: 48
		private string id128_GetDataSetResult;

		// Token: 0x04000031 RID: 49
		private string id118_GetSubjectCountResult;

		// Token: 0x04000032 RID: 50
		private string id127_GetDataSetResponse;

		// Token: 0x04000033 RID: 51
		private string id93_UDPSIGNResponse;

		// Token: 0x04000034 RID: 52
		private string id106_GetUserCountResponse;

		// Token: 0x04000035 RID: 53
		private string id157_RESULT;

		// Token: 0x04000036 RID: 54
		private string id55_mdSmsSend_AESResponse;

		// Token: 0x04000037 RID: 55
		private string id175_SUBSIDIARY;

		// Token: 0x04000038 RID: 56
		private string id49_mdSmsSendResponse;

		// Token: 0x04000039 RID: 57
		private string id84_ChargUpResult;

		// Token: 0x0400003A RID: 58
		private string id112_GetAddInfomationCountResult;

		// Token: 0x0400003B RID: 59
		private string id104_RECSMSEx_UTF8Response;

		// Token: 0x0400003C RID: 60
		private string id137_GetCountryCountyResult;

		// Token: 0x0400003D RID: 61
		private string id36_SMSTestResult;

		// Token: 0x0400003E RID: 62
		private string id35_SMSTestResponse;

		// Token: 0x0400003F RID: 63
		private string id150_total_num;

		// Token: 0x04000040 RID: 64
		private string id144_GetUserColumnToStrResponse;

		// Token: 0x04000041 RID: 65
		private string id174_PARENT;

		// Token: 0x04000042 RID: 66
		private string id47_mtResponse;

		// Token: 0x04000043 RID: 67
		private string id44_SetGaoDuanResult;

		// Token: 0x04000044 RID: 68
		private string id102_RECSMS_UTF8Response;

		// Token: 0x04000045 RID: 69
		private string id99_MOBody;

		// Token: 0x04000046 RID: 70
		private string id74_SendSMSResult;

		// Token: 0x04000047 RID: 71
		private string id32_RegisterResult;

		// Token: 0x04000048 RID: 72
		private string id78_SendSMSExResult;

		// Token: 0x04000049 RID: 73
		private string id69_msgidResponse;

		// Token: 0x0400004A RID: 74
		private string id124_CheckIdCardResult;

		// Token: 0x0400004B RID: 75
		private string id91_UDPPwdResponse;

		// Token: 0x0400004C RID: 76
		private string id117_GetSubjectCountResponse;

		// Token: 0x0400004D RID: 77
		private string id121_CheckTeacherResponse;

		// Token: 0x0400004E RID: 78
		private string id143_GetUserStatusResult;

		// Token: 0x0400004F RID: 79
		private string id40_GetAllInfoResult;

		// Token: 0x04000050 RID: 80
		private string id178_DISCOUNT;

		// Token: 0x04000051 RID: 81
		private string id4_fileMTResponse;

		// Token: 0x04000052 RID: 82
		private string id167_PRODUCTNAME;

		// Token: 0x04000053 RID: 83
		private string id20_mdMmsReceiveResponse;

		// Token: 0x04000054 RID: 84
		private string id76_SendSMS_RResult;

		// Token: 0x04000055 RID: 85
		private string id145_GetUserColumnToStrResult;

		// Token: 0x04000056 RID: 86
		private string id71_balanceResponse;

		// Token: 0x04000057 RID: 87
		private string id139_GetDataResult;

		// Token: 0x04000058 RID: 88
		private string id138_GetDataResponse;

		// Token: 0x04000059 RID: 89
		private string id103_RECSMS_UTF8Result;

		// Token: 0x0400005A RID: 90
		private string id182_MMS;

		// Token: 0x0400005B RID: 91
		private string id19_mdFaxSendResult;

		// Token: 0x0400005C RID: 92
		private string id24_MongateCsGetSmsExExResponse;

		// Token: 0x0400005D RID: 93
		private string id62_mo2Result;

		// Token: 0x0400005E RID: 94
		private string id79_SendSMSEx_RResponse;

		// Token: 0x0400005F RID: 95
		private string id50_mdSmsSendResult;

		// Token: 0x04000060 RID: 96
		private string id88_GetStatusResult;

		// Token: 0x04000061 RID: 97
		private string id39_GetAllInfoResponse;

		// Token: 0x04000062 RID: 98
		private string id46_GetGaoDuanResult;

		// Token: 0x04000063 RID: 99
		private string id176_ROLES;

		// Token: 0x04000064 RID: 100
		private string id116_GetAgeCountResult;

		// Token: 0x04000065 RID: 101
		private string id154_content;

		// Token: 0x04000066 RID: 102
		private string id115_GetAgeCountResponse;

		// Token: 0x04000067 RID: 103
		private string id158_REGISTRYCODE;

		// Token: 0x04000068 RID: 104
		private string id170_REPLYCONTENT;

		// Token: 0x04000069 RID: 105
		private string id100_RECSMSExResponse;

		// Token: 0x0400006A RID: 106
		private string id83_ChargUpResponse;

		// Token: 0x0400006B RID: 107
		private string id48_mtResult;

		// Token: 0x0400006C RID: 108
		private string id108_GetUserCountResult;

		// Token: 0x0400006D RID: 109
		private string id45_GetGaoDuanResponse;

		// Token: 0x0400006E RID: 110
		private string id101_RECSMSExResult;

		// Token: 0x0400006F RID: 111
		private string id68_report2DESResult;

		// Token: 0x04000070 RID: 112
		private string id65_report2Response;

		// Token: 0x04000071 RID: 113
		private string id177_BALSTATUS;

		// Token: 0x04000072 RID: 114
		private string id13_mdMmsSend_uexResult;

		// Token: 0x04000073 RID: 115
		private string id43_SetGaoDuanResponse;

		// Token: 0x04000074 RID: 116
		private string id5_fileMTResult;

		// Token: 0x04000075 RID: 117
		private string id96_UDPSIGNEXResult;

		// Token: 0x04000076 RID: 118
		private string id87_GetStatusResponse;

		// Token: 0x04000077 RID: 119
		private string id73_SendSMSResponse;

		// Token: 0x04000078 RID: 120
		private string id77_SendSMSExResponse;

		// Token: 0x04000079 RID: 121
		private string id26_string;

		// Token: 0x0400007A RID: 122
		private string id181_UPDATE;

		// Token: 0x0400007B RID: 123
		private string id142_GetUserStatusResponse;

		// Token: 0x0400007C RID: 124
		private string id173_GRADE;

		// Token: 0x0400007D RID: 125
		private string id21_mdMmsReceiveResult;

		// Token: 0x0400007E RID: 126
		private string id61_mo2Response;

		// Token: 0x0400007F RID: 127
		private string id123_CheckIdCardResponse;

		// Token: 0x04000080 RID: 128
		private string id81_UnRegisterResponse;

		// Token: 0x04000081 RID: 129
		private string id9_mdMmsSendResult;

		// Token: 0x04000082 RID: 130
		private string id25_MongateCsGetSmsExExResult;

		// Token: 0x04000083 RID: 131
		private string id51_mdSmsSend_uResponse;

		// Token: 0x04000084 RID: 132
		private string id31_RegisterResponse;

		// Token: 0x04000085 RID: 133
		private string id171_ISRETURN;

		// Token: 0x04000086 RID: 134
		private string id105_RECSMSEx_UTF8Result;

		// Token: 0x04000087 RID: 135
		private string id6_mmsFileMTResponse;

		// Token: 0x04000088 RID: 136
		private string id3_gxmtResult;

		// Token: 0x04000089 RID: 137
		private string id140_GetDataCountResponse;

		// Token: 0x0400008A RID: 138
		private string id163_PRIORITY;

		// Token: 0x0400008B RID: 139
		private string id133_GetTeacherInfomationResponse;

		// Token: 0x0400008C RID: 140
		private string id80_SendSMSEx_RResult;

		// Token: 0x0400008D RID: 141
		private string id59_moResponse;

		// Token: 0x0400008E RID: 142
		private string id56_mdSmsSend_AESResult;

		// Token: 0x0400008F RID: 143
		private string id2_httptempuriorg;

		// Token: 0x04000090 RID: 144
		private string id66_report2Result;

		// Token: 0x04000091 RID: 145
		private string id125_GetStatisticsResponse;

		// Token: 0x04000092 RID: 146
		private string id180_POPM;

		// Token: 0x04000093 RID: 147
		private string id10_mdMmsSend_exResponse;

		// Token: 0x04000094 RID: 148
		private string id86_GetBalanceResult;

		// Token: 0x04000095 RID: 149
		private string id135_Item;

		// Token: 0x04000096 RID: 150
		private string id94_UDPSIGNResult;

		// Token: 0x04000097 RID: 151
		private string id161_CREATEDATE;

		// Token: 0x04000098 RID: 152
		private string id67_report2DESResponse;

		// Token: 0x04000099 RID: 153
		private string id34_GetFlagResult;

		// Token: 0x0400009A RID: 154
		private string id92_UDPPwdResult;

		// Token: 0x0400009B RID: 155
		private string id114_GetSexCountResult;

		// Token: 0x0400009C RID: 156
		private string id155_recdate;

		// Token: 0x0400009D RID: 157
		private string id183_RegistryInfo;

		// Token: 0x0400009E RID: 158
		private string id27_Item;

		// Token: 0x0400009F RID: 159
		private string id14_mdMmsSendFResponse;

		// Token: 0x040000A0 RID: 160
		private string id141_GetDataCountResult;

		// Token: 0x040000A1 RID: 161
		private string id53_mdSmsSend_DESResponse;

		// Token: 0x040000A2 RID: 162
		private string id95_UDPSIGNEXResponse;

		// Token: 0x040000A3 RID: 163
		private string id64_reportResult;

		// Token: 0x040000A4 RID: 164
		private string id156_RegistryInfo2;

		// Token: 0x040000A5 RID: 165
		private string id148_CreateSiteUsersResponse;

		// Token: 0x040000A6 RID: 166
		private string id162_REGISTRYSTATEID;

		// Token: 0x040000A7 RID: 167
		private string id15_mdMmsSendFResult;

		// Token: 0x040000A8 RID: 168
		private string id165_REGISTRYDATE;

		// Token: 0x040000A9 RID: 169
		private string id22_MongateCsSpSendSmsNewResponse;

		// Token: 0x040000AA RID: 170
		private string id160_BALANCE;

		// Token: 0x040000AB RID: 171
		private string id57_mdSmsSend_gResponse;

		// Token: 0x040000AC RID: 172
		private string id23_MongateCsSpSendSmsNewResult;

		// Token: 0x040000AD RID: 173
		private string id149_CreateSiteUsersResult;

		// Token: 0x040000AE RID: 174
		private string id90_GetCodeResult;

		// Token: 0x040000AF RID: 175
		private string id7_mmsFileMTResult;

		// Token: 0x040000B0 RID: 176
		private string id120_GetEliteTeaCountResult;

		// Token: 0x040000B1 RID: 177
		private string id42_GetAllInfo2Result;

		// Token: 0x040000B2 RID: 178
		private string id119_GetEliteTeaCountResponse;

		// Token: 0x040000B3 RID: 179
		private string id63_reportResponse;

		// Token: 0x040000B4 RID: 180
		private string id111_GetAddInfomationCountResponse;

		// Token: 0x040000B5 RID: 181
		private string id153_sender;

		// Token: 0x040000B6 RID: 182
		private string id12_mdMmsSend_uexResponse;

		// Token: 0x040000B7 RID: 183
		private string id146_GetSchoolCountResponse;
	}
}
