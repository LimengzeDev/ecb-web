using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000002 RID: 2
	public class XmlSerializationWriter1 : XmlSerializationWriter
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public void Write5_gxmt(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("gxmt", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("mobile", "http://tempuri.org/", (string)p[2]);
			}
			if (num > 3)
			{
				base.WriteElementString("content", "http://tempuri.org/", (string)p[3]);
			}
			if (num > 4)
			{
				base.WriteElementString("ext", "http://tempuri.org/", (string)p[4]);
			}
			if (num > 5)
			{
				base.WriteElementString("stime", "http://tempuri.org/", (string)p[5]);
			}
			if (num > 6)
			{
				base.WriteElementString("rrid", "http://tempuri.org/", (string)p[6]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002149 File Offset: 0x00000349
		public void Write6_gxmtInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002158 File Offset: 0x00000358
		public void Write7_fileMT(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("fileMT", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("fname", "http://tempuri.org/", (string)p[2]);
			}
			if (num > 3)
			{
				base.WriteElementString("rrid", "http://tempuri.org/", (string)p[3]);
			}
			if (num > 4)
			{
				base.WriteElementStringRaw("sort", "http://tempuri.org/", XmlConvert.ToString((int)p[4]));
			}
			if (num > 5)
			{
				base.WriteElementStringRaw("total", "http://tempuri.org/", XmlConvert.ToString((int)p[5]));
			}
			if (num > 6)
			{
				base.WriteElementStringRaw("ftype", "http://tempuri.org/", XmlConvert.ToString((int)p[6]));
			}
			if (num > 7)
			{
				base.WriteElementString("content", "http://tempuri.org/", (string)p[7]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000227C File Offset: 0x0000047C
		public void Write8_fileMTInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000228C File Offset: 0x0000048C
		public void Write9_mmsFileMT(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("mmsFileMT", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("rrid", "http://tempuri.org/", (string)p[2]);
			}
			if (num > 3)
			{
				base.WriteElementString("content", "http://tempuri.org/", (string)p[3]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002331 File Offset: 0x00000531
		public void Write10_mmsFileMTInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002340 File Offset: 0x00000540
		public void Write11_mdMmsSend(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("mdMmsSend", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("title", "http://tempuri.org/", (string)p[2]);
			}
			if (num > 3)
			{
				base.WriteElementString("mobile", "http://tempuri.org/", (string)p[3]);
			}
			if (num > 4)
			{
				base.WriteElementString("content", "http://tempuri.org/", (string)p[4]);
			}
			if (num > 5)
			{
				base.WriteElementString("stime", "http://tempuri.org/", (string)p[5]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000241D File Offset: 0x0000061D
		public void Write12_mdMmsSendInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000242C File Offset: 0x0000062C
		public void Write13_mdMmsSend_ex(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("mdMmsSend_ex", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("title", "http://tempuri.org/", (string)p[2]);
			}
			if (num > 3)
			{
				base.WriteElementString("mobile", "http://tempuri.org/", (string)p[3]);
			}
			if (num > 4)
			{
				base.WriteElementString("content", "http://tempuri.org/", (string)p[4]);
			}
			if (num > 5)
			{
				base.WriteElementString("stime", "http://tempuri.org/", (string)p[5]);
			}
			if (num > 6)
			{
				base.WriteElementString("ext", "http://tempuri.org/", (string)p[6]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002525 File Offset: 0x00000725
		public void Write14_mdMmsSend_exInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002534 File Offset: 0x00000734
		public void Write15_mdMmsSend_uex(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("mdMmsSend_uex", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("title", "http://tempuri.org/", (string)p[2]);
			}
			if (num > 3)
			{
				base.WriteElementString("mobile", "http://tempuri.org/", (string)p[3]);
			}
			if (num > 4)
			{
				base.WriteElementString("content", "http://tempuri.org/", (string)p[4]);
			}
			if (num > 5)
			{
				base.WriteElementString("stime", "http://tempuri.org/", (string)p[5]);
			}
			if (num > 6)
			{
				base.WriteElementString("ext", "http://tempuri.org/", (string)p[6]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000262D File Offset: 0x0000082D
		public void Write16_mdMmsSend_uexInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600000D RID: 13 RVA: 0x0000263C File Offset: 0x0000083C
		public void Write17_mdMmsSendF(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("mdMmsSendF", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("mobile", "http://tempuri.org/", (string)p[2]);
			}
			if (num > 3)
			{
				base.WriteElementString("content", "http://tempuri.org/", (string)p[3]);
			}
			if (num > 4)
			{
				base.WriteElementString("stime", "http://tempuri.org/", (string)p[4]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000026FD File Offset: 0x000008FD
		public void Write18_mdMmsSendFInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600000F RID: 15 RVA: 0x0000270C File Offset: 0x0000090C
		public void Write19_mdAudioSend(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("mdAudioSend", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("title", "http://tempuri.org/", (string)p[2]);
			}
			if (num > 3)
			{
				base.WriteElementString("mobile", "http://tempuri.org/", (string)p[3]);
			}
			if (num > 4)
			{
				base.WriteElementString("txt", "http://tempuri.org/", (string)p[4]);
			}
			if (num > 5)
			{
				base.WriteElementString("content", "http://tempuri.org/", (string)p[5]);
			}
			if (num > 6)
			{
				base.WriteElementString("srcnumber", "http://tempuri.org/", (string)p[6]);
			}
			if (num > 7)
			{
				base.WriteElementString("stime", "http://tempuri.org/", (string)p[7]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002821 File Offset: 0x00000A21
		public void Write20_mdAudioSendInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002830 File Offset: 0x00000A30
		public void Write21_mdFaxSend(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("mdFaxSend", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("title", "http://tempuri.org/", (string)p[2]);
			}
			if (num > 3)
			{
				base.WriteElementString("mobile", "http://tempuri.org/", (string)p[3]);
			}
			if (num > 4)
			{
				base.WriteElementString("content", "http://tempuri.org/", (string)p[4]);
			}
			if (num > 5)
			{
				base.WriteElementString("srcnumber", "http://tempuri.org/", (string)p[5]);
			}
			if (num > 6)
			{
				base.WriteElementString("stime", "http://tempuri.org/", (string)p[6]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002929 File Offset: 0x00000B29
		public void Write22_mdFaxSendInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002938 File Offset: 0x00000B38
		public void Write23_mdMmsReceive(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("mdMmsReceive", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000029A5 File Offset: 0x00000BA5
		public void Write24_mdMmsReceiveInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000029B4 File Offset: 0x00000BB4
		public void Write25_MongateCsSpSendSmsNew(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("MongateCsSpSendSmsNew", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("userId", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("password", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("pszMobis", "http://tempuri.org/", (string)p[2]);
			}
			if (num > 3)
			{
				base.WriteElementString("pszMsg", "http://tempuri.org/", (string)p[3]);
			}
			if (num > 4)
			{
				base.WriteElementStringRaw("iMobiCount", "http://tempuri.org/", XmlConvert.ToString((int)p[4]));
			}
			if (num > 5)
			{
				base.WriteElementString("pszSubPort", "http://tempuri.org/", (string)p[5]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002A96 File Offset: 0x00000C96
		public void Write26_MongateCsSpSendSmsNewInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002AA4 File Offset: 0x00000CA4
		public void Write27_MongateCsGetSmsExEx(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("MongateCsGetSmsExEx", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("userId", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("password", "http://tempuri.org/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002B11 File Offset: 0x00000D11
		public void Write28_MongateCsGetSmsExExInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002B20 File Offset: 0x00000D20
		public void Write29_MongateCsGetStatusReportExEx(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("MongateCsGetStatusReportExEx", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("userId", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("password", "http://tempuri.org/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002B8D File Offset: 0x00000D8D
		public void Write30_Item(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002B9C File Offset: 0x00000D9C
		public void Write31_bianliang(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("bianliang", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("mobile", "http://tempuri.org/", (string)p[2]);
			}
			if (num > 3)
			{
				base.WriteElementString("content", "http://tempuri.org/", (string)p[3]);
			}
			if (num > 4)
			{
				base.WriteElementString("ext", "http://tempuri.org/", (string)p[4]);
			}
			if (num > 5)
			{
				base.WriteElementString("stime", "http://tempuri.org/", (string)p[5]);
			}
			if (num > 6)
			{
				base.WriteElementString("rrid", "http://tempuri.org/", (string)p[6]);
			}
			if (num > 7)
			{
				base.WriteElementString("bcode", "http://tempuri.org/", (string)p[7]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002CB1 File Offset: 0x00000EB1
		public void Write32_bianliangInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002CC0 File Offset: 0x00000EC0
		public void Write33_Register(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("Register", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("province", "http://tempuri.org/", (string)p[2]);
			}
			if (num > 3)
			{
				base.WriteElementString("city", "http://tempuri.org/", (string)p[3]);
			}
			if (num > 4)
			{
				base.WriteElementString("trade", "http://tempuri.org/", (string)p[4]);
			}
			if (num > 5)
			{
				base.WriteElementString("entname", "http://tempuri.org/", (string)p[5]);
			}
			if (num > 6)
			{
				base.WriteElementString("linkman", "http://tempuri.org/", (string)p[6]);
			}
			if (num > 7)
			{
				base.WriteElementString("phone", "http://tempuri.org/", (string)p[7]);
			}
			if (num > 8)
			{
				base.WriteElementString("mobile", "http://tempuri.org/", (string)p[8]);
			}
			if (num > 9)
			{
				base.WriteElementString("email", "http://tempuri.org/", (string)p[9]);
			}
			if (num > 10)
			{
				base.WriteElementString("fax", "http://tempuri.org/", (string)p[10]);
			}
			if (num > 11)
			{
				base.WriteElementString("address", "http://tempuri.org/", (string)p[11]);
			}
			if (num > 12)
			{
				base.WriteElementString("postcode", "http://tempuri.org/", (string)p[12]);
			}
			if (num > 13)
			{
				base.WriteElementString("sign", "http://tempuri.org/", (string)p[13]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002E87 File Offset: 0x00001087
		public void Write34_RegisterInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002E98 File Offset: 0x00001098
		public void Write35_GetFlag(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetFlag", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002F05 File Offset: 0x00001105
		public void Write36_GetFlagInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002F14 File Offset: 0x00001114
		public void Write37_SMSTest(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("SMSTest", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("mobile", "http://tempuri.org/", (string)p[2]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002F9D File Offset: 0x0000119D
		public void Write38_SMSTestInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002FAC File Offset: 0x000011AC
		public void Write39_TestCode(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("TestCode", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("content", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("code", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("type", "http://tempuri.org/", (string)p[2]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003035 File Offset: 0x00001235
		public void Write40_TestCodeInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00003044 File Offset: 0x00001244
		public void Write41_GetAllInfo(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetAllInfo", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000030B1 File Offset: 0x000012B1
		public void Write42_GetAllInfoInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000030C0 File Offset: 0x000012C0
		public void Write43_GetAllInfo2(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetAllInfo2", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("ver", "http://tempuri.org/", (string)p[2]);
			}
			if (num > 3)
			{
				base.WriteElementString("oem", "http://tempuri.org/", (string)p[3]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003165 File Offset: 0x00001365
		public void Write44_GetAllInfo2InHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003174 File Offset: 0x00001374
		public void Write45_SetGaoDuan(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("SetGaoDuan", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("gd", "http://tempuri.org/", (string)p[2]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000031FD File Offset: 0x000013FD
		public void Write46_SetGaoDuanInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600002B RID: 43 RVA: 0x0000320C File Offset: 0x0000140C
		public void Write47_GetGaoDuan(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetGaoDuan", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00003279 File Offset: 0x00001479
		public void Write48_GetGaoDuanInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00003288 File Offset: 0x00001488
		public void Write49_mt(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("mt", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("mobile", "http://tempuri.org/", (string)p[2]);
			}
			if (num > 3)
			{
				base.WriteElementString("content", "http://tempuri.org/", (string)p[3]);
			}
			if (num > 4)
			{
				base.WriteElementString("ext", "http://tempuri.org/", (string)p[4]);
			}
			if (num > 5)
			{
				base.WriteElementString("stime", "http://tempuri.org/", (string)p[5]);
			}
			if (num > 6)
			{
				base.WriteElementString("rrid", "http://tempuri.org/", (string)p[6]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00003381 File Offset: 0x00001581
		public void Write50_mtInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00003390 File Offset: 0x00001590
		public void Write51_mdSmsSend(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("mdSmsSend", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("mobile", "http://tempuri.org/", (string)p[2]);
			}
			if (num > 3)
			{
				base.WriteElementString("content", "http://tempuri.org/", (string)p[3]);
			}
			if (num > 4)
			{
				base.WriteElementString("ext", "http://tempuri.org/", (string)p[4]);
			}
			if (num > 5)
			{
				base.WriteElementString("stime", "http://tempuri.org/", (string)p[5]);
			}
			if (num > 6)
			{
				base.WriteElementString("rrid", "http://tempuri.org/", (string)p[6]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00003489 File Offset: 0x00001689
		public void Write52_mdSmsSendInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00003498 File Offset: 0x00001698
		public void Write53_mdSmsSend_u(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("mdSmsSend_u", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("mobile", "http://tempuri.org/", (string)p[2]);
			}
			if (num > 3)
			{
				base.WriteElementString("content", "http://tempuri.org/", (string)p[3]);
			}
			if (num > 4)
			{
				base.WriteElementString("ext", "http://tempuri.org/", (string)p[4]);
			}
			if (num > 5)
			{
				base.WriteElementString("stime", "http://tempuri.org/", (string)p[5]);
			}
			if (num > 6)
			{
				base.WriteElementString("rrid", "http://tempuri.org/", (string)p[6]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00003591 File Offset: 0x00001791
		public void Write54_mdSmsSend_uInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000035A0 File Offset: 0x000017A0
		public void Write55_mdSmsSend_DES(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("mdSmsSend_DES", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("mobile", "http://tempuri.org/", (string)p[2]);
			}
			if (num > 3)
			{
				base.WriteElementString("content", "http://tempuri.org/", (string)p[3]);
			}
			if (num > 4)
			{
				base.WriteElementString("ext", "http://tempuri.org/", (string)p[4]);
			}
			if (num > 5)
			{
				base.WriteElementString("stime", "http://tempuri.org/", (string)p[5]);
			}
			if (num > 6)
			{
				base.WriteElementString("rrid", "http://tempuri.org/", (string)p[6]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00003699 File Offset: 0x00001899
		public void Write56_mdSmsSend_DESInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000036A8 File Offset: 0x000018A8
		public void Write57_mdSmsSend_AES(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("mdSmsSend_AES", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("mobile", "http://tempuri.org/", (string)p[2]);
			}
			if (num > 3)
			{
				base.WriteElementString("content", "http://tempuri.org/", (string)p[3]);
			}
			if (num > 4)
			{
				base.WriteElementString("ext", "http://tempuri.org/", (string)p[4]);
			}
			if (num > 5)
			{
				base.WriteElementString("stime", "http://tempuri.org/", (string)p[5]);
			}
			if (num > 6)
			{
				base.WriteElementString("rrid", "http://tempuri.org/", (string)p[6]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000037A1 File Offset: 0x000019A1
		public void Write58_mdSmsSend_AESInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000037B0 File Offset: 0x000019B0
		public void Write59_mdSmsSend_g(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("mdSmsSend_g", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("mobile", "http://tempuri.org/", (string)p[2]);
			}
			if (num > 3)
			{
				base.WriteElementString("content", "http://tempuri.org/", (string)p[3]);
			}
			if (num > 4)
			{
				base.WriteElementString("ext", "http://tempuri.org/", (string)p[4]);
			}
			if (num > 5)
			{
				base.WriteElementString("stime", "http://tempuri.org/", (string)p[5]);
			}
			if (num > 6)
			{
				base.WriteElementString("rrid", "http://tempuri.org/", (string)p[6]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000038A9 File Offset: 0x00001AA9
		public void Write60_mdSmsSend_gInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000038B8 File Offset: 0x00001AB8
		public void Write61_mo(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("mo", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00003925 File Offset: 0x00001B25
		public void Write62_moInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00003934 File Offset: 0x00001B34
		public void Write63_mo2(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("mo2", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementStringRaw("maxID", "http://tempuri.org/", XmlConvert.ToString((int)p[2]));
			}
			base.WriteEndElement();
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000039C2 File Offset: 0x00001BC2
		public void Write64_mo2InHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000039D0 File Offset: 0x00001BD0
		public void Write65_report(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("report", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementStringRaw("maxid", "http://tempuri.org/", XmlConvert.ToString((long)p[2]));
			}
			base.WriteEndElement();
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00003A5E File Offset: 0x00001C5E
		public void Write66_reportInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00003A6C File Offset: 0x00001C6C
		public void Write67_report2(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("report2", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementStringRaw("maxid", "http://tempuri.org/", XmlConvert.ToString((long)p[2]));
			}
			if (num > 3)
			{
				base.WriteElementString("rrid", "http://tempuri.org/", (string)p[3]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00003B16 File Offset: 0x00001D16
		public void Write68_report2InHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003B24 File Offset: 0x00001D24
		public void Write69_report2DES(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("report2DES", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementStringRaw("maxid", "http://tempuri.org/", XmlConvert.ToString((long)p[2]));
			}
			if (num > 3)
			{
				base.WriteElementString("rrid", "http://tempuri.org/", (string)p[3]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003BCE File Offset: 0x00001DCE
		public void Write70_report2DESInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003BDC File Offset: 0x00001DDC
		public void Write71_msgid(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("msgid", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003C49 File Offset: 0x00001E49
		public void Write72_msgidInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003C58 File Offset: 0x00001E58
		public void Write73_balance(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("balance", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003CC5 File Offset: 0x00001EC5
		public void Write74_balanceInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003CD4 File Offset: 0x00001ED4
		public void Write75_SendSMS(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("SendSMS", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("mobile", "http://tempuri.org/", (string)p[2]);
			}
			if (num > 3)
			{
				base.WriteElementString("content", "http://tempuri.org/", (string)p[3]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003D79 File Offset: 0x00001F79
		public void Write76_SendSMSInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003D88 File Offset: 0x00001F88
		public void Write77_SendSMS_R(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("SendSMS_R", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("mobile", "http://tempuri.org/", (string)p[2]);
			}
			if (num > 3)
			{
				base.WriteElementString("content", "http://tempuri.org/", (string)p[3]);
			}
			if (num > 4)
			{
				base.WriteElementString("rrid", "http://tempuri.org/", (string)p[4]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003E49 File Offset: 0x00002049
		public void Write78_SendSMS_RInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003E58 File Offset: 0x00002058
		public void Write79_SendSMSEx(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("SendSMSEx", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("mobile", "http://tempuri.org/", (string)p[2]);
			}
			if (num > 3)
			{
				base.WriteElementString("content", "http://tempuri.org/", (string)p[3]);
			}
			if (num > 4)
			{
				base.WriteElementString("subcode", "http://tempuri.org/", (string)p[4]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00003F19 File Offset: 0x00002119
		public void Write80_SendSMSExInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003F28 File Offset: 0x00002128
		public void Write81_SendSMSEx_R(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("SendSMSEx_R", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("mobile", "http://tempuri.org/", (string)p[2]);
			}
			if (num > 3)
			{
				base.WriteElementString("content", "http://tempuri.org/", (string)p[3]);
			}
			if (num > 4)
			{
				base.WriteElementString("subcode", "http://tempuri.org/", (string)p[4]);
			}
			if (num > 5)
			{
				base.WriteElementString("rrid", "http://tempuri.org/", (string)p[5]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00004005 File Offset: 0x00002205
		public void Write82_SendSMSEx_RInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00004014 File Offset: 0x00002214
		public void Write83_UnRegister(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("UnRegister", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00004081 File Offset: 0x00002281
		public void Write84_UnRegisterInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00004090 File Offset: 0x00002290
		public void Write85_ChargUp(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("ChargUp", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("cardno", "http://tempuri.org/", (string)p[2]);
			}
			if (num > 3)
			{
				base.WriteElementString("cardpwd", "http://tempuri.org/", (string)p[3]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00004135 File Offset: 0x00002335
		public void Write86_ChargUpInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00004144 File Offset: 0x00002344
		public void Write87_GetBalance(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetBalance", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000041B1 File Offset: 0x000023B1
		public void Write88_GetBalanceInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000041C0 File Offset: 0x000023C0
		public void Write89_GetStatus(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetStatus", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000056 RID: 86 RVA: 0x0000422D File Offset: 0x0000242D
		public void Write90_GetStatusInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000423C File Offset: 0x0000243C
		public void Write91_GetCode(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetCode", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000042A9 File Offset: 0x000024A9
		public void Write92_GetCodeInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000059 RID: 89 RVA: 0x000042B8 File Offset: 0x000024B8
		public void Write93_UDPPwd(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("UDPPwd", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("newpwd", "http://tempuri.org/", (string)p[2]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00004341 File Offset: 0x00002541
		public void Write94_UDPPwdInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00004350 File Offset: 0x00002550
		public void Write95_UDPSIGN(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("UDPSIGN", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("sign", "http://tempuri.org/", (string)p[2]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000043D9 File Offset: 0x000025D9
		public void Write96_UDPSIGNInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000043E8 File Offset: 0x000025E8
		public void Write97_UDPSIGNEX(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("UDPSIGNEX", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("subcode", "http://tempuri.org/", (string)p[2]);
			}
			if (num > 3)
			{
				base.WriteElementString("sign", "http://tempuri.org/", (string)p[3]);
			}
			if (num > 4)
			{
				base.WriteElementString("comName", "http://tempuri.org/", (string)p[4]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000044A9 File Offset: 0x000026A9
		public void Write98_UDPSIGNEXInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000044B8 File Offset: 0x000026B8
		public void Write99_RECSMS(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("RECSMS", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00004525 File Offset: 0x00002725
		public void Write100_RECSMSInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00004534 File Offset: 0x00002734
		public void Write101_RECSMSEx(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("RECSMSEx", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("subcode", "http://tempuri.org/", (string)p[2]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000045BD File Offset: 0x000027BD
		public void Write102_RECSMSExInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000045CC File Offset: 0x000027CC
		public void Write103_RECSMS_UTF8(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("RECSMS_UTF8", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00004639 File Offset: 0x00002839
		public void Write104_RECSMS_UTF8InHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00004648 File Offset: 0x00002848
		public void Write105_RECSMSEx_UTF8(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("RECSMSEx_UTF8", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("sn", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("pwd", "http://tempuri.org/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("subcode", "http://tempuri.org/", (string)p[2]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000046D1 File Offset: 0x000028D1
		public void Write106_RECSMSEx_UTF8InHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000067 RID: 103 RVA: 0x000046E0 File Offset: 0x000028E0
		public void Write107_GetUserCount(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetUserCount", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("columnpath", "http://www.jxteacher.com/", (string)p[0]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00004731 File Offset: 0x00002931
		public void Write108_GetUserCountInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00004740 File Offset: 0x00002940
		public void Write109_GetAuditCount(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetAuditCount", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("columnpath", "http://www.jxteacher.com/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("key", "http://www.jxteacher.com/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600006A RID: 106 RVA: 0x000047AD File Offset: 0x000029AD
		public void Write110_GetAuditCountInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000047BC File Offset: 0x000029BC
		public void Write111_GetAddInfomationCount(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetAddInfomationCount", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("columnpath", "http://www.jxteacher.com/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("key", "http://www.jxteacher.com/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00004829 File Offset: 0x00002A29
		public void Write112_GetAddInfomationCountInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00004838 File Offset: 0x00002A38
		public void Write113_GetSexCount(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetSexCount", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("columnpath", "http://www.jxteacher.com/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("key", "http://www.jxteacher.com/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000048A5 File Offset: 0x00002AA5
		public void Write114_GetSexCountInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000048B4 File Offset: 0x00002AB4
		public void Write115_GetAgeCount(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetAgeCount", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("columnpath", "http://www.jxteacher.com/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("key", "http://www.jxteacher.com/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00004921 File Offset: 0x00002B21
		public void Write116_GetAgeCountInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00004930 File Offset: 0x00002B30
		public void Write117_GetSubjectCount(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetSubjectCount", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("columnpath", "http://www.jxteacher.com/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("key", "http://www.jxteacher.com/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000072 RID: 114 RVA: 0x0000499D File Offset: 0x00002B9D
		public void Write118_GetSubjectCountInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000049AC File Offset: 0x00002BAC
		public void Write119_GetEliteTeaCount(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetEliteTeaCount", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("columnpath", "http://www.jxteacher.com/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("key", "http://www.jxteacher.com/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00004A19 File Offset: 0x00002C19
		public void Write120_GetEliteTeaCountInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00004A28 File Offset: 0x00002C28
		public void Write121_CheckTeacher(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("CheckTeacher", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("userName", "http://www.jxteacher.com/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("password", "http://www.jxteacher.com/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00004A95 File Offset: 0x00002C95
		public void Write122_CheckTeacherInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00004AA4 File Offset: 0x00002CA4
		public void Write123_CheckIdCard(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("CheckIdCard", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("idcard", "http://www.jxteacher.com/", (string)p[0]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00004AF5 File Offset: 0x00002CF5
		public void Write124_CheckIdCardInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00004B04 File Offset: 0x00002D04
		public void Write125_GetStatistics(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetStatistics", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("viewName", "http://www.jxteacher.com/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("columnPath", "http://www.jxteacher.com/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00004B71 File Offset: 0x00002D71
		public void Write126_GetStatisticsInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00004B80 File Offset: 0x00002D80
		public void Write127_GetDataSet(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetDataSet", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("tableName", "http://www.jxteacher.com/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("where", "http://www.jxteacher.com/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("order", "http://www.jxteacher.com/", (string)p[2]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00004C09 File Offset: 0x00002E09
		public void Write128_GetDataSetInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00004C18 File Offset: 0x00002E18
		public void Write129_GetUserTransfer(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetUserTransfer", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("columnpath", "http://www.jxteacher.com/", (string)p[0]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00004C69 File Offset: 0x00002E69
		public void Write130_GetUserTransferInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00004C78 File Offset: 0x00002E78
		public void Write131_GetUserInfomation(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetUserInfomation", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("userId", "http://www.jxteacher.com/", (string)p[0]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00004CC9 File Offset: 0x00002EC9
		public void Write132_GetUserInfomationInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00004CD8 File Offset: 0x00002ED8
		public void Write133_GetTeacherInfomation(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetTeacherInfomation", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("userId", "http://www.jxteacher.com/", (string)p[0]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00004D29 File Offset: 0x00002F29
		public void Write134_GetTeacherInfomationInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00004D38 File Offset: 0x00002F38
		public void Write135_DelUserInfoAndAddToHistory(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("DelUserInfoAndAddToHistory", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("userId", "http://www.jxteacher.com/", (string)p[0]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00004D89 File Offset: 0x00002F89
		public void Write136_Item(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00004D98 File Offset: 0x00002F98
		public void Write137_GetCountryCounty(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetCountryCounty", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("columnpath", "http://www.jxteacher.com/", (string)p[0]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00004DE9 File Offset: 0x00002FE9
		public void Write138_GetCountryCountyInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00004DF8 File Offset: 0x00002FF8
		public void Write139_GetData(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetData", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("viewName", "http://www.jxteacher.com/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("key", "http://www.jxteacher.com/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementStringRaw("pageSize", "http://www.jxteacher.com/", XmlConvert.ToString((int)p[2]));
			}
			if (num > 3)
			{
				base.WriteElementStringRaw("pageIndex", "http://www.jxteacher.com/", XmlConvert.ToString((int)p[3]));
			}
			if (num > 4)
			{
				base.WriteElementString("where", "http://www.jxteacher.com/", (string)p[4]);
			}
			if (num > 5)
			{
				base.WriteElementString("order", "http://www.jxteacher.com/", (string)p[5]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00004EDF File Offset: 0x000030DF
		public void Write140_GetDataInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00004EF0 File Offset: 0x000030F0
		public void Write141_GetDataCount(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetDataCount", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("viewName", "http://www.jxteacher.com/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("where", "http://www.jxteacher.com/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00004F5D File Offset: 0x0000315D
		public void Write142_GetDataCountInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00004F6C File Offset: 0x0000316C
		public void Write143_GetUserStatus(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetUserStatus", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("_userId", "http://www.jxteacher.com/", (string)p[0]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00004FBD File Offset: 0x000031BD
		public void Write144_GetUserStatusInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00004FCC File Offset: 0x000031CC
		public void Write145_GetUserColumnToStr(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetUserColumnToStr", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("columnpath", "http://www.jxteacher.com/", (string)p[0]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000501D File Offset: 0x0000321D
		public void Write146_GetUserColumnToStrInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000502C File Offset: 0x0000322C
		public void Write147_GetSchoolCount(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetSchoolCount", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("columnpath", "http://www.jxteacher.com/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementStringRaw("top", "http://www.jxteacher.com/", XmlConvert.ToString((int)p[1]));
			}
			if (num > 2)
			{
				base.WriteElementString("py", "http://www.jxteacher.com/", (string)p[2]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000050BA File Offset: 0x000032BA
		public void Write148_GetSchoolCountInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000050C8 File Offset: 0x000032C8
		public void Write149_CreateSiteUsers(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("CreateSiteUsers", "http://tempuri.org/", null, false);
			if (num > 0)
			{
				base.WriteElementString("UserNo", "http://tempuri.org/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("SiteId", "http://tempuri.org/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00005135 File Offset: 0x00003335
		public void Write150_CreateSiteUsersInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00005144 File Offset: 0x00003344
		public void Write151_GetUserCount(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetUserCount", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("columnpath", "http://www.jxteacher.com/", (string)p[0]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00005195 File Offset: 0x00003395
		public void Write152_GetUserCountInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000051A4 File Offset: 0x000033A4
		public void Write153_GetAuditCount(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetAuditCount", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("columnpath", "http://www.jxteacher.com/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("key", "http://www.jxteacher.com/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00005211 File Offset: 0x00003411
		public void Write154_GetAuditCountInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00005220 File Offset: 0x00003420
		public void Write155_GetAddInfomationCount(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetAddInfomationCount", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("columnpath", "http://www.jxteacher.com/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("key", "http://www.jxteacher.com/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000528D File Offset: 0x0000348D
		public void Write156_GetAddInfomationCountInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000529C File Offset: 0x0000349C
		public void Write157_GetSexCount(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetSexCount", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("columnpath", "http://www.jxteacher.com/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("key", "http://www.jxteacher.com/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00005309 File Offset: 0x00003509
		public void Write158_GetSexCountInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00005318 File Offset: 0x00003518
		public void Write159_GetAgeCount(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetAgeCount", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("columnpath", "http://www.jxteacher.com/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("key", "http://www.jxteacher.com/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00005385 File Offset: 0x00003585
		public void Write160_GetAgeCountInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00005394 File Offset: 0x00003594
		public void Write161_GetSubjectCount(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetSubjectCount", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("columnpath", "http://www.jxteacher.com/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("key", "http://www.jxteacher.com/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00005401 File Offset: 0x00003601
		public void Write162_GetSubjectCountInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00005410 File Offset: 0x00003610
		public void Write163_GetEliteTeaCount(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetEliteTeaCount", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("columnpath", "http://www.jxteacher.com/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("key", "http://www.jxteacher.com/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000547D File Offset: 0x0000367D
		public void Write164_GetEliteTeaCountInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000548C File Offset: 0x0000368C
		public void Write165_CheckTeacher(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("CheckTeacher", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("userName", "http://www.jxteacher.com/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("password", "http://www.jxteacher.com/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000054F9 File Offset: 0x000036F9
		public void Write166_CheckTeacherInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00005508 File Offset: 0x00003708
		public void Write167_CheckIdCard(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("CheckIdCard", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("idcard", "http://www.jxteacher.com/", (string)p[0]);
			}
			base.WriteEndElement();
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00005559 File Offset: 0x00003759
		public void Write168_CheckIdCardInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00005568 File Offset: 0x00003768
		public void Write169_GetStatistics(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetStatistics", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("viewName", "http://www.jxteacher.com/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("columnPath", "http://www.jxteacher.com/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000055D5 File Offset: 0x000037D5
		public void Write170_GetStatisticsInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000055E4 File Offset: 0x000037E4
		public void Write171_GetDataSet(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetDataSet", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("tableName", "http://www.jxteacher.com/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("where", "http://www.jxteacher.com/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementString("order", "http://www.jxteacher.com/", (string)p[2]);
			}
			base.WriteEndElement();
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000566D File Offset: 0x0000386D
		public void Write172_GetDataSetInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000567C File Offset: 0x0000387C
		public void Write173_GetUserTransfer(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetUserTransfer", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("columnpath", "http://www.jxteacher.com/", (string)p[0]);
			}
			base.WriteEndElement();
		}

		// Token: 0x060000AA RID: 170 RVA: 0x000056CD File Offset: 0x000038CD
		public void Write174_GetUserTransferInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x060000AB RID: 171 RVA: 0x000056DC File Offset: 0x000038DC
		public void Write175_GetUserInfomation(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetUserInfomation", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("userId", "http://www.jxteacher.com/", (string)p[0]);
			}
			base.WriteEndElement();
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000572D File Offset: 0x0000392D
		public void Write176_GetUserInfomationInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000573C File Offset: 0x0000393C
		public void Write177_GetTeacherInfomation(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetTeacherInfomation", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("userId", "http://www.jxteacher.com/", (string)p[0]);
			}
			base.WriteEndElement();
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000578D File Offset: 0x0000398D
		public void Write178_GetTeacherInfomationInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000579C File Offset: 0x0000399C
		public void Write179_DelUserInfoAndAddToHistory(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("DelUserInfoAndAddToHistory", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("userId", "http://www.jxteacher.com/", (string)p[0]);
			}
			base.WriteEndElement();
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000057ED File Offset: 0x000039ED
		public void Write180_Item(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x000057FC File Offset: 0x000039FC
		public void Write181_GetCountryCounty(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetCountryCounty", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("columnpath", "http://www.jxteacher.com/", (string)p[0]);
			}
			base.WriteEndElement();
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000584D File Offset: 0x00003A4D
		public void Write182_GetCountryCountyInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000585C File Offset: 0x00003A5C
		public void Write183_GetData(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetData", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("viewName", "http://www.jxteacher.com/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("key", "http://www.jxteacher.com/", (string)p[1]);
			}
			if (num > 2)
			{
				base.WriteElementStringRaw("pageSize", "http://www.jxteacher.com/", XmlConvert.ToString((int)p[2]));
			}
			if (num > 3)
			{
				base.WriteElementStringRaw("pageIndex", "http://www.jxteacher.com/", XmlConvert.ToString((int)p[3]));
			}
			if (num > 4)
			{
				base.WriteElementString("where", "http://www.jxteacher.com/", (string)p[4]);
			}
			if (num > 5)
			{
				base.WriteElementString("order", "http://www.jxteacher.com/", (string)p[5]);
			}
			base.WriteEndElement();
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00005943 File Offset: 0x00003B43
		public void Write184_GetDataInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00005954 File Offset: 0x00003B54
		public void Write185_GetDataCount(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetDataCount", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("viewName", "http://www.jxteacher.com/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementString("where", "http://www.jxteacher.com/", (string)p[1]);
			}
			base.WriteEndElement();
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000059C1 File Offset: 0x00003BC1
		public void Write186_GetDataCountInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000059D0 File Offset: 0x00003BD0
		public void Write187_GetUserStatus(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetUserStatus", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("_userId", "http://www.jxteacher.com/", (string)p[0]);
			}
			base.WriteEndElement();
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00005A21 File Offset: 0x00003C21
		public void Write188_GetUserStatusInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00005A30 File Offset: 0x00003C30
		public void Write189_GetUserColumnToStr(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetUserColumnToStr", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("columnpath", "http://www.jxteacher.com/", (string)p[0]);
			}
			base.WriteEndElement();
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00005A81 File Offset: 0x00003C81
		public void Write190_GetUserColumnToStrInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00005A90 File Offset: 0x00003C90
		public void Write191_GetSchoolCount(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
			int num = p.Length;
			base.WriteStartElement("GetSchoolCount", "http://www.jxteacher.com/", null, false);
			if (num > 0)
			{
				base.WriteElementString("columnpath", "http://www.jxteacher.com/", (string)p[0]);
			}
			if (num > 1)
			{
				base.WriteElementStringRaw("top", "http://www.jxteacher.com/", XmlConvert.ToString((int)p[1]));
			}
			if (num > 2)
			{
				base.WriteElementString("py", "http://www.jxteacher.com/", (string)p[2]);
			}
			base.WriteEndElement();
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00005B1E File Offset: 0x00003D1E
		public void Write192_GetSchoolCountInHeaders(object[] p)
		{
			base.WriteStartDocument();
			base.TopLevelElement();
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00005B2C File Offset: 0x00003D2C
		protected override void InitCallbacks()
		{
		}
	}
}
