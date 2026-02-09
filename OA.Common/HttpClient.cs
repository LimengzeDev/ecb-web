using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Web;

namespace OA.Common
{
	// Token: 0x02000025 RID: 37
	public class HttpClient
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060000C4 RID: 196 RVA: 0x00005DDC File Offset: 0x00003FDC
		// (remove) Token: 0x060000C5 RID: 197 RVA: 0x00005E14 File Offset: 0x00004014
		public event EventHandler<StatusUpdateEventArgs> StatusUpdate;

		// Token: 0x060000C6 RID: 198 RVA: 0x00005E4C File Offset: 0x0000404C
		private void OnStatusUpdate(StatusUpdateEventArgs e)
		{
			EventHandler<StatusUpdateEventArgs> statusUpdate = this.StatusUpdate;
			if (statusUpdate != null)
			{
				statusUpdate(this, e);
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00005E6B File Offset: 0x0000406B
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x00005E73 File Offset: 0x00004073
		public bool KeepContext
		{
			get
			{
				return this.keepContext;
			}
			set
			{
				this.keepContext = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00005E7C File Offset: 0x0000407C
		// (set) Token: 0x060000CA RID: 202 RVA: 0x00005E84 File Offset: 0x00004084
		public string DefaultLanguage
		{
			get
			{
				return this.defaultLanguage;
			}
			set
			{
				this.defaultLanguage = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00005E8D File Offset: 0x0000408D
		// (set) Token: 0x060000CC RID: 204 RVA: 0x00005E95 File Offset: 0x00004095
		public Encoding DefaultEncoding
		{
			get
			{
				return this.defaultEncoding;
			}
			set
			{
				this.defaultEncoding = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00005E9E File Offset: 0x0000409E
		// (set) Token: 0x060000CE RID: 206 RVA: 0x00005EA6 File Offset: 0x000040A6
		public HttpVerb Verb
		{
			get
			{
				return this.verb;
			}
			set
			{
				this.verb = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00005EAF File Offset: 0x000040AF
		public List<HttpUploadingFile> Files
		{
			get
			{
				return this.files;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00005EB7 File Offset: 0x000040B7
		public Dictionary<string, string> PostingData
		{
			get
			{
				return this.postingData;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00005EBF File Offset: 0x000040BF
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00005EC7 File Offset: 0x000040C7
		public string Url
		{
			get
			{
				return this.url;
			}
			set
			{
				this.url = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00005ED0 File Offset: 0x000040D0
		public WebHeaderCollection ResponseHeaders
		{
			get
			{
				return this.responseHeaders;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00005ED8 File Offset: 0x000040D8
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x00005EE0 File Offset: 0x000040E0
		public string Accept
		{
			get
			{
				return this.accept;
			}
			set
			{
				this.accept = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00005EE9 File Offset: 0x000040E9
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x00005EF1 File Offset: 0x000040F1
		public string UserAgent
		{
			get
			{
				return this.userAgent;
			}
			set
			{
				this.userAgent = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00005EFA File Offset: 0x000040FA
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x00005F02 File Offset: 0x00004102
		public HttpClientContext Context
		{
			get
			{
				return this.context;
			}
			set
			{
				this.context = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00005F0B File Offset: 0x0000410B
		// (set) Token: 0x060000DB RID: 219 RVA: 0x00005F13 File Offset: 0x00004113
		public int StartPoint
		{
			get
			{
				return this.startPoint;
			}
			set
			{
				this.startPoint = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00005F1C File Offset: 0x0000411C
		// (set) Token: 0x060000DD RID: 221 RVA: 0x00005F24 File Offset: 0x00004124
		public int EndPoint
		{
			get
			{
				return this.endPoint;
			}
			set
			{
				this.endPoint = value;
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00005F2D File Offset: 0x0000412D
		public HttpClient() : this(null)
		{
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00005F36 File Offset: 0x00004136
		public HttpClient(string url) : this(url, null)
		{
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00005F40 File Offset: 0x00004140
		public HttpClient(string url, HttpClientContext context) : this(url, context, false)
		{
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00005F4C File Offset: 0x0000414C
		public HttpClient(string url, HttpClientContext context, bool keepContext)
		{
			this.url = url;
			this.context = context;
			this.keepContext = keepContext;
			if (this.context == null)
			{
				this.context = new HttpClientContext();
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00005FCC File Offset: 0x000041CC
		public void AttachFile(string fileName, string fieldName)
		{
			HttpUploadingFile item = new HttpUploadingFile(fileName, fieldName);
			this.files.Add(item);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00005FF0 File Offset: 0x000041F0
		public void AttachFile(byte[] data, string fileName, string fieldName)
		{
			HttpUploadingFile item = new HttpUploadingFile(data, fileName, fieldName);
			this.files.Add(item);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00006012 File Offset: 0x00004212
		public void Reset()
		{
			this.verb = HttpVerb.GET;
			this.files.Clear();
			this.postingData.Clear();
			this.responseHeaders = null;
			this.startPoint = 0;
			this.endPoint = 0;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00006048 File Offset: 0x00004248
		private HttpWebRequest CreateRequest()
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(this.url);
			httpWebRequest.AllowAutoRedirect = false;
			httpWebRequest.CookieContainer = new CookieContainer();
			httpWebRequest.Headers.Add("Accept-Language", this.defaultLanguage);
			httpWebRequest.Accept = this.accept;
			httpWebRequest.UserAgent = this.userAgent;
			httpWebRequest.KeepAlive = false;
			if (this.context.Cookies != null)
			{
				httpWebRequest.CookieContainer.Add(this.context.Cookies);
			}
			if (!string.IsNullOrEmpty(this.context.Referer))
			{
				httpWebRequest.Referer = this.context.Referer;
			}
			if (this.verb == HttpVerb.HEAD)
			{
				httpWebRequest.Method = "HEAD";
				return httpWebRequest;
			}
			if (this.postingData.Count > 0 || this.files.Count > 0)
			{
				this.verb = HttpVerb.POST;
			}
			if (this.verb == HttpVerb.POST)
			{
				httpWebRequest.Method = "POST";
				MemoryStream memoryStream = new MemoryStream();
				StreamWriter streamWriter = new StreamWriter(memoryStream);
				if (this.files.Count > 0)
				{
					string text = "\r\n";
					string str = Guid.NewGuid().ToString().Replace("-", "");
					httpWebRequest.ContentType = "multipart/form-data; boundary=" + str;
					foreach (string text2 in this.postingData.Keys)
					{
						streamWriter.Write("--" + str + text);
						streamWriter.Write("Content-Disposition: form-data; name=\"{0}\"{1}{1}", text2, text);
						streamWriter.Write(this.postingData[text2] + text);
					}
					using (List<HttpUploadingFile>.Enumerator enumerator2 = this.files.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							HttpUploadingFile httpUploadingFile = enumerator2.Current;
							streamWriter.Write("--" + str + text);
							streamWriter.Write("Content-Disposition: form-data; name=\"{0}\"; filename=\"{1}\"{2}", httpUploadingFile.FieldName, httpUploadingFile.FileName, text);
							streamWriter.Write("Content-Type: application/octet-stream" + text + text);
							streamWriter.Flush();
							memoryStream.Write(httpUploadingFile.Data, 0, httpUploadingFile.Data.Length);
							streamWriter.Write(text);
							streamWriter.Write("--" + str + text);
						}
						goto IL_2FA;
					}
				}
				httpWebRequest.ContentType = "application/x-www-form-urlencoded";
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string text3 in this.postingData.Keys)
				{
					stringBuilder.AppendFormat("{0}={1}&", HttpUtility.UrlEncode(text3), HttpUtility.UrlEncode(this.postingData[text3]));
				}
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Length--;
				}
				streamWriter.Write(stringBuilder.ToString());
				IL_2FA:
				streamWriter.Flush();
				using (Stream requestStream = httpWebRequest.GetRequestStream())
				{
					memoryStream.WriteTo(requestStream);
				}
			}
			if (this.startPoint != 0 && this.endPoint != 0)
			{
				httpWebRequest.AddRange(this.startPoint, this.endPoint);
			}
			else if (this.startPoint != 0 && this.endPoint == 0)
			{
				httpWebRequest.AddRange(this.startPoint);
			}
			return httpWebRequest;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x000063E8 File Offset: 0x000045E8
		public HttpWebResponse GetResponse()
		{
			HttpWebRequest httpWebRequest = this.CreateRequest();
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			this.responseHeaders = httpWebResponse.Headers;
			if (this.keepContext)
			{
				this.context.Cookies = httpWebResponse.Cookies;
				this.context.Referer = this.url;
			}
			return httpWebResponse;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000643F File Offset: 0x0000463F
		public Stream GetStream()
		{
			return this.GetResponse().GetResponseStream();
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000644C File Offset: 0x0000464C
		public byte[] GetBytes()
		{
			HttpWebResponse response = this.GetResponse();
			int total = (int)response.ContentLength;
			MemoryStream memoryStream = new MemoryStream();
			byte[] array = new byte[256];
			Stream responseStream = response.GetResponseStream();
			for (int i = responseStream.Read(array, 0, array.Length); i > 0; i = responseStream.Read(array, 0, array.Length))
			{
				memoryStream.Write(array, 0, i);
				this.OnStatusUpdate(new StatusUpdateEventArgs((int)memoryStream.Length, total));
			}
			responseStream.Close();
			return memoryStream.ToArray();
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x000064D0 File Offset: 0x000046D0
		public string GetString()
		{
			byte[] bytes = this.GetBytes();
			string text = this.GetEncodingFromHeaders();
			if (text == null)
			{
				text = this.GetEncodingFromBody(bytes);
			}
			Encoding encoding;
			if (text == null)
			{
				encoding = this.defaultEncoding;
			}
			else
			{
				try
				{
					encoding = Encoding.GetEncoding(text);
				}
				catch (ArgumentException)
				{
					encoding = this.defaultEncoding;
				}
			}
			return encoding.GetString(bytes);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000652C File Offset: 0x0000472C
		public string GetString(Encoding encoding)
		{
			byte[] bytes = this.GetBytes();
			return encoding.GetString(bytes);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00006548 File Offset: 0x00004748
		private string GetEncodingFromHeaders()
		{
			string result = null;
			string text = this.responseHeaders["Content-Type"];
			if (text != null)
			{
				int num = text.IndexOf("charset=");
				if (num != -1)
				{
					result = text.Substring(num + 8);
				}
			}
			return result;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00006588 File Offset: 0x00004788
		private string GetEncodingFromBody(byte[] data)
		{
			string text = null;
			string @string = Encoding.ASCII.GetString(data);
			if (@string != null)
			{
				int num = @string.IndexOf("charset=");
				if (num != -1)
				{
					int num2 = @string.IndexOf("\"", num);
					if (num2 != -1)
					{
						int num3 = num + 8;
						text = @string.Substring(num3, num2 - num3 + 1);
						char[] trimChars = new char[]
						{
							'>',
							'"'
						};
						text = text.TrimEnd(trimChars);
					}
				}
			}
			return text;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00006600 File Offset: 0x00004800
		public int HeadContentLength()
		{
			this.Reset();
			HttpVerb httpVerb = this.verb;
			this.verb = HttpVerb.HEAD;
			int result;
			using (HttpWebResponse response = this.GetResponse())
			{
				this.verb = httpVerb;
				result = (int)response.ContentLength;
			}
			return result;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00006654 File Offset: 0x00004854
		public void SaveAsFile(string fileName)
		{
			this.SaveAsFile(fileName, FileExistsAction.Overwrite);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00006660 File Offset: 0x00004860
		public bool SaveAsFile(string fileName, FileExistsAction existsAction)
		{
			byte[] bytes = this.GetBytes();
			switch (existsAction)
			{
			case FileExistsAction.Overwrite:
				using (BinaryWriter binaryWriter = new BinaryWriter(new FileStream(fileName, FileMode.OpenOrCreate, FileAccess.Write)))
				{
					binaryWriter.Write(bytes);
				}
				return true;
			case FileExistsAction.Append:
				using (BinaryWriter binaryWriter2 = new BinaryWriter(new FileStream(fileName, FileMode.Append, FileAccess.Write)))
				{
					binaryWriter2.Write(bytes);
				}
				return true;
			default:
				if (!File.Exists(fileName))
				{
					using (BinaryWriter binaryWriter3 = new BinaryWriter(new FileStream(fileName, FileMode.Create, FileAccess.Write)))
					{
						binaryWriter3.Write(bytes);
					}
					return true;
				}
				return false;
			}
		}

		// Token: 0x040000B0 RID: 176
		private bool keepContext;

		// Token: 0x040000B1 RID: 177
		private string defaultLanguage = "zh-CN";

		// Token: 0x040000B2 RID: 178
		private Encoding defaultEncoding = Encoding.UTF8;

		// Token: 0x040000B3 RID: 179
		private string accept = "*/*";

		// Token: 0x040000B4 RID: 180
		private string userAgent = "Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.2; SV1; .NET CLR 1.1.4322; .NET CLR 2.0.50727)";

		// Token: 0x040000B5 RID: 181
		private HttpVerb verb;

		// Token: 0x040000B6 RID: 182
		private HttpClientContext context;

		// Token: 0x040000B7 RID: 183
		private readonly List<HttpUploadingFile> files = new List<HttpUploadingFile>();

		// Token: 0x040000B8 RID: 184
		private readonly Dictionary<string, string> postingData = new Dictionary<string, string>();

		// Token: 0x040000B9 RID: 185
		private string url;

		// Token: 0x040000BA RID: 186
		private WebHeaderCollection responseHeaders;

		// Token: 0x040000BB RID: 187
		private int startPoint;

		// Token: 0x040000BC RID: 188
		private int endPoint;
	}
}
