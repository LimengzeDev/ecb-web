using System;
using System.Web;
using YunEdu.Common;

namespace YunEdu.API.Payment.alipay
{
	// Token: 0x02000002 RID: 2
	public class AliPayConfig
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		static AliPayConfig()
		{
			XMLDoc xmldoc = new XMLDoc();
			xmldoc.FilePath = HttpRuntime.AppDomainAppPath + "/config/alipay.config";
			xmldoc.OpenXML();
			AliPayConfig.seller_id = (AliPayConfig.partner = xmldoc.GetXmlNodeValue("/Root/partner"));
			AliPayConfig.private_key = xmldoc.GetXmlNodeValue("/Root/private_key");
			AliPayConfig.alipay_public_key = xmldoc.GetXmlNodeValue("/Root/alipay_public_key");
			AliPayConfig.notify_url = xmldoc.GetXmlNodeValue("/Root/notify_url");
			AliPayConfig.return_url = xmldoc.GetXmlNodeValue("/Root/return_url");
			AliPayConfig.sign_type = xmldoc.GetXmlNodeValue("/Root/sign_type");
			AliPayConfig.log_path = HttpRuntime.AppDomainAppPath.ToString() + xmldoc.GetXmlNodeValue("/Root/log_path");
			AliPayConfig.input_charset = xmldoc.GetXmlNodeValue("/Root/input_charset");
			AliPayConfig.payment_type = xmldoc.GetXmlNodeValue("/Root/payment_type");
			AliPayConfig.service = xmldoc.GetXmlNodeValue("/Root/service");
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000002 RID: 2 RVA: 0x000021BC File Offset: 0x000003BC
		// (set) Token: 0x06000003 RID: 3 RVA: 0x000021D3 File Offset: 0x000003D3
		public static string Partner
		{
			get
			{
				return AliPayConfig.partner;
			}
			set
			{
				AliPayConfig.partner = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000004 RID: 4 RVA: 0x000021DC File Offset: 0x000003DC
		// (set) Token: 0x06000005 RID: 5 RVA: 0x000021F3 File Offset: 0x000003F3
		public static string Seller_id
		{
			get
			{
				return AliPayConfig.seller_id;
			}
			set
			{
				AliPayConfig.seller_id = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000006 RID: 6 RVA: 0x000021FC File Offset: 0x000003FC
		// (set) Token: 0x06000007 RID: 7 RVA: 0x00002213 File Offset: 0x00000413
		public static string Private_key
		{
			get
			{
				return AliPayConfig.private_key;
			}
			set
			{
				AliPayConfig.private_key = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000008 RID: 8 RVA: 0x0000221C File Offset: 0x0000041C
		// (set) Token: 0x06000009 RID: 9 RVA: 0x00002233 File Offset: 0x00000433
		public static string Alipay_public_key
		{
			get
			{
				return AliPayConfig.alipay_public_key;
			}
			set
			{
				AliPayConfig.alipay_public_key = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000A RID: 10 RVA: 0x0000223C File Offset: 0x0000043C
		// (set) Token: 0x0600000B RID: 11 RVA: 0x00002253 File Offset: 0x00000453
		public static string Notify_url
		{
			get
			{
				return AliPayConfig.notify_url;
			}
			set
			{
				AliPayConfig.notify_url = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000C RID: 12 RVA: 0x0000225C File Offset: 0x0000045C
		// (set) Token: 0x0600000D RID: 13 RVA: 0x00002273 File Offset: 0x00000473
		public static string Return_url
		{
			get
			{
				return AliPayConfig.return_url;
			}
			set
			{
				AliPayConfig.return_url = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000E RID: 14 RVA: 0x0000227C File Offset: 0x0000047C
		// (set) Token: 0x0600000F RID: 15 RVA: 0x00002293 File Offset: 0x00000493
		public static string Sign_type
		{
			get
			{
				return AliPayConfig.sign_type;
			}
			set
			{
				AliPayConfig.sign_type = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000010 RID: 16 RVA: 0x0000229C File Offset: 0x0000049C
		// (set) Token: 0x06000011 RID: 17 RVA: 0x000022B3 File Offset: 0x000004B3
		public static string Log_path
		{
			get
			{
				return AliPayConfig.log_path;
			}
			set
			{
				AliPayConfig.log_path = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000022BC File Offset: 0x000004BC
		// (set) Token: 0x06000013 RID: 19 RVA: 0x000022D3 File Offset: 0x000004D3
		public static string Input_charset
		{
			get
			{
				return AliPayConfig.input_charset;
			}
			set
			{
				AliPayConfig.input_charset = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000014 RID: 20 RVA: 0x000022DC File Offset: 0x000004DC
		// (set) Token: 0x06000015 RID: 21 RVA: 0x000022F3 File Offset: 0x000004F3
		public static string Payment_type
		{
			get
			{
				return AliPayConfig.payment_type;
			}
			set
			{
				AliPayConfig.payment_type = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000022FC File Offset: 0x000004FC
		// (set) Token: 0x06000017 RID: 23 RVA: 0x00002313 File Offset: 0x00000513
		public static string Service
		{
			get
			{
				return AliPayConfig.service;
			}
			set
			{
				AliPayConfig.service = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000018 RID: 24 RVA: 0x0000231C File Offset: 0x0000051C
		// (set) Token: 0x06000019 RID: 25 RVA: 0x00002333 File Offset: 0x00000533
		public static string Anti_phishing_key
		{
			get
			{
				return AliPaySubmit.Query_timestamp();
			}
			set
			{
				AliPayConfig.anti_phishing_key = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001A RID: 26 RVA: 0x0000233C File Offset: 0x0000053C
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002353 File Offset: 0x00000553
		public static string Exter_invoke_ip
		{
			get
			{
				return AliPayConfig.exter_invoke_ip;
			}
			set
			{
				AliPayConfig.exter_invoke_ip = value;
			}
		}

		// Token: 0x04000001 RID: 1
		private static string partner = "";

		// Token: 0x04000002 RID: 2
		private static string seller_id = "";

		// Token: 0x04000003 RID: 3
		private static string private_key = "";

		// Token: 0x04000004 RID: 4
		private static string alipay_public_key = "";

		// Token: 0x04000005 RID: 5
		private static string notify_url = "";

		// Token: 0x04000006 RID: 6
		private static string return_url = "";

		// Token: 0x04000007 RID: 7
		private static string sign_type = "";

		// Token: 0x04000008 RID: 8
		private static string log_path = "";

		// Token: 0x04000009 RID: 9
		private static string input_charset = "";

		// Token: 0x0400000A RID: 10
		private static string payment_type = "";

		// Token: 0x0400000B RID: 11
		private static string service = "";

		// Token: 0x0400000C RID: 12
		private static string anti_phishing_key = "";

		// Token: 0x0400000D RID: 13
		private static string exter_invoke_ip = "";
	}
}
