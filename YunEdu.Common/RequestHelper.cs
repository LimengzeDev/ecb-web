using System;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace YunEdu.Common
{
	// Token: 0x02000019 RID: 25
	public class RequestHelper
	{
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x0000884A File Offset: 0x0000784A
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x00008852 File Offset: 0x00007852
		public WebProxy SetProxy { get; set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x0000885C File Offset: 0x0000785C
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x00008874 File Offset: 0x00007874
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

		// Token: 0x060000A8 RID: 168 RVA: 0x00008880 File Offset: 0x00007880
		public string RequestWithGet(string url)
		{
			string result;
			try
			{
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(url));
				bool flag = this.SetProxy != null;
				if (flag)
				{
					httpWebRequest.Timeout = 600000;
					httpWebRequest.ReadWriteTimeout = 600000;
					ServicePointManager.ServerCertificateValidationCallback = ((object <p0>, X509Certificate <p1>, X509Chain <p2>, SslPolicyErrors <p3>) => true);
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

		// Token: 0x060000A9 RID: 169 RVA: 0x0000894C File Offset: 0x0000794C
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
					ServicePointManager.ServerCertificateValidationCallback = ((object <p0>, X509Certificate <p1>, X509Chain <p2>, SslPolicyErrors <p3>) => true);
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

		// Token: 0x060000AA RID: 170 RVA: 0x00008A9C File Offset: 0x00007A9C
		private static bool CheckValidationResult(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			bool flag = (sslPolicyErrors & SslPolicyErrors.RemoteCertificateNotAvailable) != SslPolicyErrors.RemoteCertificateNotAvailable;
			if (flag)
			{
				return true;
			}
			throw new Exception("通讯异常");
		}

		// Token: 0x04000033 RID: 51
		private Encoding defaultCode = Encoding.UTF8;
	}
}
