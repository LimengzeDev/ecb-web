using System;
using System.Collections;
using System.Security.Cryptography;
using System.Text;
using System.Xml;

namespace YunEdu.Weixin.Tencent
{
	// Token: 0x02000051 RID: 81
	public class WXBizMsgCrypt
	{
		// Token: 0x060001D9 RID: 473 RVA: 0x00006AE6 File Offset: 0x00004CE6
		public WXBizMsgCrypt(string sToken, string sEncodingAESKey, string sCorpID)
		{
			this.m_sToken = sToken;
			this.m_sCorpID = sCorpID;
			this.m_sEncodingAESKey = sEncodingAESKey;
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00006B04 File Offset: 0x00004D04
		public int VerifyURL(string sMsgSignature, string sTimeStamp, string sNonce, string sEchoStr, ref string sReplyEchoStr)
		{
			if (this.m_sEncodingAESKey.Length != 43)
			{
				return -40004;
			}
			int num = WXBizMsgCrypt.VerifySignature(this.m_sToken, sTimeStamp, sNonce, sEchoStr, sMsgSignature);
			if (num != 0)
			{
				return num;
			}
			sReplyEchoStr = "";
			string a = "";
			try
			{
				sReplyEchoStr = Cryptography.AES_decrypt(sEchoStr, this.m_sEncodingAESKey, ref a);
			}
			catch (Exception)
			{
				sReplyEchoStr = "";
				return -40007;
			}
			if (a != this.m_sCorpID)
			{
				sReplyEchoStr = "";
				return -40005;
			}
			return 0;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00006BA0 File Offset: 0x00004DA0
		public int DecryptMsg(string sMsgSignature, string sTimeStamp, string sNonce, string sPostData, ref string sMsg)
		{
			if (this.m_sEncodingAESKey.Length != 43)
			{
				return -40004;
			}
			XmlDocument xmlDocument = new XmlDocument();
			string innerText;
			try
			{
				xmlDocument.LoadXml(sPostData);
				XmlNode firstChild = xmlDocument.FirstChild;
				innerText = firstChild["Encrypt"].InnerText;
			}
			catch (Exception)
			{
				return -40002;
			}
			int num = WXBizMsgCrypt.VerifySignature(this.m_sToken, sTimeStamp, sNonce, innerText, sMsgSignature);
			if (num != 0)
			{
				return num;
			}
			string a = "";
			try
			{
				sMsg = Cryptography.AES_decrypt(innerText, this.m_sEncodingAESKey, ref a);
			}
			catch (FormatException)
			{
				sMsg = "";
				return -40010;
			}
			catch (Exception)
			{
				sMsg = "";
				return -40007;
			}
			if (a != this.m_sCorpID)
			{
				return -40005;
			}
			return 0;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00006C8C File Offset: 0x00004E8C
		public int EncryptMsg(string sReplyMsg, string sTimeStamp, string sNonce, ref string sEncryptMsg)
		{
			if (this.m_sEncodingAESKey.Length != 43)
			{
				return -40004;
			}
			string text = "";
			try
			{
				text = Cryptography.AES_encrypt(sReplyMsg, this.m_sEncodingAESKey, this.m_sCorpID);
			}
			catch (Exception)
			{
				return -40006;
			}
			string str = "";
			int num = WXBizMsgCrypt.GenarateSinature(this.m_sToken, sTimeStamp, sNonce, text, ref str);
			if (num != 0)
			{
				return num;
			}
			sEncryptMsg = "";
			string text2 = "<Encrypt><![CDATA[";
			string text3 = "]]></Encrypt>";
			string str2 = "<MsgSignature><![CDATA[";
			string str3 = "]]></MsgSignature>";
			string str4 = "<TimeStamp><![CDATA[";
			string str5 = "]]></TimeStamp>";
			string str6 = "<Nonce><![CDATA[";
			string str7 = "]]></Nonce>";
			sEncryptMsg = string.Concat(new string[]
			{
				sEncryptMsg,
				"<xml>",
				text2,
				text,
				text3
			});
			sEncryptMsg = sEncryptMsg + str2 + str + str3;
			sEncryptMsg = sEncryptMsg + str4 + sTimeStamp + str5;
			sEncryptMsg = sEncryptMsg + str6 + sNonce + str7;
			sEncryptMsg += "</xml>";
			return 0;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00006DB8 File Offset: 0x00004FB8
		private static int VerifySignature(string sToken, string sTimeStamp, string sNonce, string sMsgEncrypt, string sSigture)
		{
			string a = "";
			int num = WXBizMsgCrypt.GenarateSinature(sToken, sTimeStamp, sNonce, sMsgEncrypt, ref a);
			if (num != 0)
			{
				return num;
			}
			if (a == sSigture)
			{
				return 0;
			}
			return -40001;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00006DF0 File Offset: 0x00004FF0
		public static int GenarateSinature(string sToken, string sTimeStamp, string sNonce, string sMsgEncrypt, ref string sMsgSignature)
		{
			ArrayList arrayList = new ArrayList();
			arrayList.Add(sToken);
			arrayList.Add(sTimeStamp);
			arrayList.Add(sNonce);
			arrayList.Add(sMsgEncrypt);
			arrayList.Sort(new WXBizMsgCrypt.DictionarySort());
			string text = "";
			for (int i = 0; i < arrayList.Count; i++)
			{
				text += arrayList[i];
			}
			string text2 = "";
			try
			{
				SHA1 sha = new SHA1CryptoServiceProvider();
				ASCIIEncoding asciiencoding = new ASCIIEncoding();
				byte[] bytes = asciiencoding.GetBytes(text);
				byte[] value = sha.ComputeHash(bytes);
				text2 = BitConverter.ToString(value).Replace("-", "");
				text2 = text2.ToLower();
			}
			catch (Exception)
			{
				return -40003;
			}
			sMsgSignature = text2;
			return 0;
		}

		// Token: 0x040001B1 RID: 433
		private string m_sToken;

		// Token: 0x040001B2 RID: 434
		private string m_sEncodingAESKey;

		// Token: 0x040001B3 RID: 435
		private string m_sCorpID;

		// Token: 0x02000052 RID: 82
		private enum WXBizMsgCryptErrorCode
		{
			// Token: 0x040001B5 RID: 437
			WXBizMsgCrypt_OK,
			// Token: 0x040001B6 RID: 438
			WXBizMsgCrypt_ValidateSignature_Error = -40001,
			// Token: 0x040001B7 RID: 439
			WXBizMsgCrypt_ParseXml_Error = -40002,
			// Token: 0x040001B8 RID: 440
			WXBizMsgCrypt_ComputeSignature_Error = -40003,
			// Token: 0x040001B9 RID: 441
			WXBizMsgCrypt_IllegalAesKey = -40004,
			// Token: 0x040001BA RID: 442
			WXBizMsgCrypt_ValidateCorpid_Error = -40005,
			// Token: 0x040001BB RID: 443
			WXBizMsgCrypt_EncryptAES_Error = -40006,
			// Token: 0x040001BC RID: 444
			WXBizMsgCrypt_DecryptAES_Error = -40007,
			// Token: 0x040001BD RID: 445
			WXBizMsgCrypt_IllegalBuffer = -40008,
			// Token: 0x040001BE RID: 446
			WXBizMsgCrypt_EncodeBase64_Error = -40009,
			// Token: 0x040001BF RID: 447
			WXBizMsgCrypt_DecodeBase64_Error = -40010
		}

		// Token: 0x02000053 RID: 83
		public class DictionarySort : IComparer
		{
			// Token: 0x060001DF RID: 479 RVA: 0x00006EC4 File Offset: 0x000050C4
			public int Compare(object oLeft, object oRight)
			{
				string text = oLeft as string;
				string text2 = oRight as string;
				int length = text.Length;
				int length2 = text2.Length;
				int num = 0;
				while (num < length && num < length2)
				{
					if (text[num] < text2[num])
					{
						return -1;
					}
					if (text[num] > text2[num])
					{
						return 1;
					}
					num++;
				}
				return length - length2;
			}
		}
	}
}
