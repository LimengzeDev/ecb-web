using System;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Web;

namespace YunEdu.API.Payment.weixinpay
{
	// Token: 0x02000007 RID: 7
	public class WxHttpService
	{
		// Token: 0x06000044 RID: 68 RVA: 0x000039D4 File Offset: 0x00001BD4
		public static bool CheckValidationResult(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors errors)
		{
			return true;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000039E8 File Offset: 0x00001BE8
		public static string Post(string xml, string url, bool isUseCert, int timeout)
		{
			GC.Collect();
			string result = "";
			HttpWebRequest httpWebRequest = null;
			HttpWebResponse httpWebResponse = null;
			try
			{
				ServicePointManager.DefaultConnectionLimit = 200;
				if (url.StartsWith("https", StringComparison.OrdinalIgnoreCase))
				{
					ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(WxHttpService.CheckValidationResult);
				}
				httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
				httpWebRequest.Method = "POST";
				httpWebRequest.Timeout = timeout * 1000;
				httpWebRequest.ContentType = "text/xml";
				byte[] bytes = Encoding.UTF8.GetBytes(xml);
				httpWebRequest.ContentLength = (long)bytes.Length;
				if (isUseCert)
				{
					string physicalApplicationPath = HttpContext.Current.Request.PhysicalApplicationPath;
					X509Certificate2 value = new X509Certificate2(physicalApplicationPath + "cert/apiclient_cert.p12", "1233410002");
					httpWebRequest.ClientCertificates.Add(value);
					WxLog.Debug("WxPayApi", "PostXml used cert");
				}
				Stream requestStream = httpWebRequest.GetRequestStream();
				requestStream.Write(bytes, 0, bytes.Length);
				requestStream.Close();
				httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream(), Encoding.UTF8);
				result = streamReader.ReadToEnd().Trim();
				streamReader.Close();
			}
			catch (ThreadAbortException ex)
			{
				WxLog.Error("HttpService", "Thread - caught ThreadAbortException - resetting.");
				WxLog.Error("Exception message: {0}", ex.Message);
				Thread.ResetAbort();
			}
			catch (WebException ex2)
			{
				WxLog.Error("HttpService", ex2.ToString());
				if (ex2.Status == WebExceptionStatus.ProtocolError)
				{
					WxLog.Error("HttpService", "StatusCode : " + ((HttpWebResponse)ex2.Response).StatusCode);
					WxLog.Error("HttpService", "StatusDescription : " + ((HttpWebResponse)ex2.Response).StatusDescription);
				}
				throw new WxPayException(ex2.ToString());
			}
			catch (Exception ex3)
			{
				WxLog.Error("HttpService", ex3.ToString());
				throw new WxPayException(ex3.ToString());
			}
			finally
			{
				if (httpWebResponse != null)
				{
					httpWebResponse.Close();
				}
				if (httpWebRequest != null)
				{
					httpWebRequest.Abort();
				}
			}
			return result;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003CA4 File Offset: 0x00001EA4
		public static string Get(string url)
		{
			GC.Collect();
			string result = "";
			HttpWebRequest httpWebRequest = null;
			HttpWebResponse httpWebResponse = null;
			try
			{
				ServicePointManager.DefaultConnectionLimit = 200;
				if (url.StartsWith("https", StringComparison.OrdinalIgnoreCase))
				{
					ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(WxHttpService.CheckValidationResult);
				}
				httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
				httpWebRequest.Method = "GET";
				httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream(), Encoding.UTF8);
				result = streamReader.ReadToEnd().Trim();
				streamReader.Close();
			}
			catch (ThreadAbortException ex)
			{
				WxLog.Error("HttpService", "Thread - caught ThreadAbortException - resetting.");
				WxLog.Error("Exception message: {0}", ex.Message);
				Thread.ResetAbort();
			}
			catch (WebException ex2)
			{
				WxLog.Error("HttpService", ex2.ToString());
				if (ex2.Status == WebExceptionStatus.ProtocolError)
				{
					WxLog.Error("HttpService", "StatusCode : " + ((HttpWebResponse)ex2.Response).StatusCode);
					WxLog.Error("HttpService", "StatusDescription : " + ((HttpWebResponse)ex2.Response).StatusDescription);
				}
				throw new WxPayException(ex2.ToString());
			}
			catch (Exception ex3)
			{
				WxLog.Error("HttpService", ex3.ToString());
				throw new WxPayException(ex3.ToString());
			}
			finally
			{
				if (httpWebResponse != null)
				{
					httpWebResponse.Close();
				}
				if (httpWebRequest != null)
				{
					httpWebRequest.Abort();
				}
			}
			return result;
		}
	}
}
