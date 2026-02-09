using System;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace ECB.API.Common
{
	// Token: 0x02000024 RID: 36
	public class RequestHelper
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000178 RID: 376 RVA: 0x0000BF81 File Offset: 0x0000A181
		// (set) Token: 0x06000179 RID: 377 RVA: 0x0000BF89 File Offset: 0x0000A189
		public WebProxy SetProxy { get; set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600017A RID: 378 RVA: 0x0000BF94 File Offset: 0x0000A194
		// (set) Token: 0x0600017B RID: 379 RVA: 0x0000BFAC File Offset: 0x0000A1AC
		public Encoding RequestEncoding
		{
			get
			{
				return this.defaultCode;
			}
			set
			{
				this.defaultCode = value;
			}
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000BFB8 File Offset: 0x0000A1B8
		public string RequestWithGet(string url)
		{
			string result;
			try
			{
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(url));
				bool flag = this.SetProxy != null;
				if (flag)
				{
					ServicePointManager.ServerCertificateValidationCallback = ((object <sender>, X509Certificate <certificate>, X509Chain <chain>, SslPolicyErrors <sslPolicyErrors>) => true);
					httpWebRequest.Proxy = this.SetProxy;
				}
				httpWebRequest.Method = "GET";
				HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream());
				string text = streamReader.ReadToEnd();
				streamReader.Close();
				result = text;
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000C06C File Offset: 0x0000A26C
		public string RequestWithPost(string url, string transData, string type = "application/x-www-form-urlencoded")
		{
			string result;
			try
			{
				ServicePointManager.Expect100Continue = false;
				Uri uri = new Uri(url);
				bool flag = uri.Scheme == "https";
				if (flag)
				{
					ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(RequestHelper.CheckValidationResult);
				}
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(uri);
				bool flag2 = this.SetProxy != null;
				if (flag2)
				{
					ServicePointManager.ServerCertificateValidationCallback = ((object <sender>, X509Certificate <certificate>, X509Chain <chain>, SslPolicyErrors <sslPolicyErrors>) => true);
					httpWebRequest.Proxy = this.SetProxy;
				}
				httpWebRequest.Method = "POST";
				httpWebRequest.ContentType = type;
				byte[] bytes = this.RequestEncoding.GetBytes(transData);
				httpWebRequest.ContentLength = (long)bytes.Length;
				Stream requestStream = httpWebRequest.GetRequestStream();
				requestStream.Write(bytes, 0, bytes.Length);
				requestStream.Flush();
				HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				Stream responseStream = httpWebResponse.GetResponseStream();
				StreamReader streamReader = new StreamReader(responseStream, this.RequestEncoding);
				string text = streamReader.ReadToEnd();
				result = text;
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
			}
			return result;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000C1BC File Offset: 0x0000A3BC
		private static bool CheckValidationResult(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			bool flag = (sslPolicyErrors & SslPolicyErrors.RemoteCertificateNotAvailable) != SslPolicyErrors.RemoteCertificateNotAvailable;
			if (flag)
			{
				return true;
			}
			throw new Exception("通讯异常");
		}

		// Token: 0x040000B6 RID: 182
		private Encoding defaultCode = Encoding.UTF8;
	}
}
