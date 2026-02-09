using System;
using System.IO;
using System.Net;
using System.Text;
using System.Web;
using Newtonsoft.Json;

namespace YunEdu.Weixin.Utilities
{
	// Token: 0x02000056 RID: 86
	internal sealed class CommonHttpUtility
	{
		// Token: 0x060001E5 RID: 485 RVA: 0x00006FEC File Offset: 0x000051EC
		public static T HttpGet<T>(string Url, string postDataStr)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(Url + ((postDataStr == "") ? "" : "?") + postDataStr);
			httpWebRequest.Method = "GET";
			httpWebRequest.ContentType = "text/html;charset=UTF-8";
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			Stream responseStream = httpWebResponse.GetResponseStream();
			StreamReader streamReader = new StreamReader(responseStream, Encoding.GetEncoding("utf-8"));
			string value = streamReader.ReadToEnd();
			streamReader.Close();
			responseStream.Close();
			return JsonConvert.DeserializeObject<T>(value);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00007080 File Offset: 0x00005280
		public static T HttpPost<T>(string Url, string postDataStr)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(Url);
			Encoding utf = Encoding.UTF8;
			byte[] bytes = Encoding.UTF8.GetBytes(postDataStr);
			string value = string.Empty;
			httpWebRequest.Method = "POST";
			httpWebRequest.ContentType = "application/x-www-form-urlencoded";
			httpWebRequest.ContentLength = (long)bytes.Length;
			using (Stream requestStream = httpWebRequest.GetRequestStream())
			{
				requestStream.Write(bytes, 0, bytes.Length);
				requestStream.Close();
			}
			using (HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse())
			{
				using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream(), utf))
				{
					value = streamReader.ReadToEnd().ToString();
				}
			}
			return JsonConvert.DeserializeObject<T>(value);
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00007174 File Offset: 0x00005374
		public static string HttpGetFile(string url, string path)
		{
			string text = "";
			try
			{
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
				httpWebRequest.Method = "GET";
				using (HttpWebResponse httpWebResponse = httpWebRequest.GetResponse() as HttpWebResponse)
				{
					if (httpWebResponse.StatusCode == HttpStatusCode.OK)
					{
						string text2 = httpWebResponse.Headers["Content-disposition"];
						string str = text2.Substring(text2.IndexOf("filename=") + "filename=".Length).Replace("\"", "");
						string path2 = HttpContext.Current.Server.MapPath(path);
						if (!Directory.Exists(path2))
						{
							Directory.CreateDirectory(path2);
						}
						text = path + str;
						Stream responseStream = httpWebResponse.GetResponseStream();
						BinaryReader binaryReader = new BinaryReader(responseStream);
						FileStream fileStream = new FileStream(HttpContext.Current.Server.MapPath(text), FileMode.Create, FileAccess.Write);
						byte[] buffer = new byte[1024];
						int num = 0;
						int num2 = 1024;
						while (num2 != 0)
						{
							num2 = binaryReader.Read(buffer, 0, 1024);
							num += num2;
							fileStream.Write(buffer, 0, num2);
						}
						binaryReader.Close();
						fileStream.Close();
						httpWebResponse.Close();
					}
					else
					{
						httpWebResponse.Close();
						text = "";
					}
				}
			}
			catch (Exception)
			{
				text = "";
			}
			return text;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x000072FC File Offset: 0x000054FC
		public static T HttpPostFile<T>(string url, string filePath)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
			string value = string.Empty;
			httpWebRequest.Method = "POST";
			httpWebRequest.Accept = "text/html, application/xhtml+xml, application/json, text/javascript, */*; q=0.01";
			httpWebRequest.Headers["Accept-Language"] = "en-US,en;q=0.5";
			httpWebRequest.ContentType = "application/x-www-form-urlencoded";
			httpWebRequest.Headers["Pragma"] = "no-cache";
			httpWebRequest.Expect = string.Empty;
			if (!string.IsNullOrEmpty(filePath))
			{
				using (FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
				{
					new BinaryReader(fileStream);
					string text = "----------" + DateTime.Now.Ticks.ToString("x");
					byte[] bytes = Encoding.ASCII.GetBytes("\r\n--" + text + "\r\n");
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("--");
					stringBuilder.Append(text);
					stringBuilder.Append("\r\n");
					stringBuilder.Append("Content-Disposition: form-data; name=\"");
					stringBuilder.Append("file");
					stringBuilder.Append("\"; filename=\"");
					stringBuilder.Append(fileStream.Name);
					stringBuilder.Append("\"");
					stringBuilder.Append("\r\n");
					stringBuilder.Append("Content-Type: ");
					stringBuilder.Append("application/octet-stream");
					stringBuilder.Append("\r\n");
					stringBuilder.Append("\r\n");
					string s = stringBuilder.ToString();
					byte[] bytes2 = Encoding.UTF8.GetBytes(s);
					httpWebRequest.ContentType = "multipart/form-data; boundary=" + text;
					long contentLength = fileStream.Length + (long)bytes2.Length + (long)bytes.Length;
					httpWebRequest.ContentLength = contentLength;
					DateTime now = DateTime.Now;
					byte[] array = new byte[fileStream.Length];
					fileStream.Read(array, 0, array.Length);
					using (Stream requestStream = httpWebRequest.GetRequestStream())
					{
						requestStream.Write(bytes2, 0, bytes2.Length);
						requestStream.Write(array, 0, array.Length);
						requestStream.Write(bytes, 0, bytes.Length);
					}
				}
			}
			Encoding utf = Encoding.UTF8;
			using (HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse())
			{
				using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream(), utf))
				{
					value = streamReader.ReadToEnd().ToString();
				}
			}
			return JsonConvert.DeserializeObject<T>(value);
		}
	}
}
