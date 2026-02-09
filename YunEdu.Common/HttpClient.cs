using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text;
using System.Web;

namespace YunEdu.Common
{
	// Token: 0x02000028 RID: 40
	public class HttpClient
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000153 RID: 339 RVA: 0x0000F860 File Offset: 0x0000E860
		// (remove) Token: 0x06000154 RID: 340 RVA: 0x0000F898 File Offset: 0x0000E898
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventHandler<StatusUpdateEventArgs> StatusUpdate;

		// Token: 0x06000155 RID: 341 RVA: 0x0000F8D0 File Offset: 0x0000E8D0
		private void OnStatusUpdate(StatusUpdateEventArgs e)
		{
			EventHandler<StatusUpdateEventArgs> statusUpdate = this.StatusUpdate;
			bool flag = statusUpdate != null;
			if (flag)
			{
				statusUpdate(this, e);
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000156 RID: 342 RVA: 0x0000F8F8 File Offset: 0x0000E8F8
		// (set) Token: 0x06000157 RID: 343 RVA: 0x0000F910 File Offset: 0x0000E910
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

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000158 RID: 344 RVA: 0x0000F91C File Offset: 0x0000E91C
		// (set) Token: 0x06000159 RID: 345 RVA: 0x0000F934 File Offset: 0x0000E934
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

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600015A RID: 346 RVA: 0x0000F940 File Offset: 0x0000E940
		// (set) Token: 0x0600015B RID: 347 RVA: 0x0000F958 File Offset: 0x0000E958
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

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600015C RID: 348 RVA: 0x0000F964 File Offset: 0x0000E964
		// (set) Token: 0x0600015D RID: 349 RVA: 0x0000F97C File Offset: 0x0000E97C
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

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600015E RID: 350 RVA: 0x0000F988 File Offset: 0x0000E988
		public List<HttpUploadingFile> Files
		{
			get
			{
				return this.files;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600015F RID: 351 RVA: 0x0000F9A0 File Offset: 0x0000E9A0
		public Dictionary<string, string> PostingData
		{
			get
			{
				return this.postingData;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000160 RID: 352 RVA: 0x0000F9B8 File Offset: 0x0000E9B8
		// (set) Token: 0x06000161 RID: 353 RVA: 0x0000F9D0 File Offset: 0x0000E9D0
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

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000162 RID: 354 RVA: 0x0000F9DC File Offset: 0x0000E9DC
		public WebHeaderCollection ResponseHeaders
		{
			get
			{
				return this.responseHeaders;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000163 RID: 355 RVA: 0x0000F9F4 File Offset: 0x0000E9F4
		// (set) Token: 0x06000164 RID: 356 RVA: 0x0000FA0C File Offset: 0x0000EA0C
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

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000165 RID: 357 RVA: 0x0000FA18 File Offset: 0x0000EA18
		// (set) Token: 0x06000166 RID: 358 RVA: 0x0000FA30 File Offset: 0x0000EA30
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

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000167 RID: 359 RVA: 0x0000FA3C File Offset: 0x0000EA3C
		// (set) Token: 0x06000168 RID: 360 RVA: 0x0000FA54 File Offset: 0x0000EA54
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

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000169 RID: 361 RVA: 0x0000FA60 File Offset: 0x0000EA60
		// (set) Token: 0x0600016A RID: 362 RVA: 0x0000FA78 File Offset: 0x0000EA78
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

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600016B RID: 363 RVA: 0x0000FA84 File Offset: 0x0000EA84
		// (set) Token: 0x0600016C RID: 364 RVA: 0x0000FA9C File Offset: 0x0000EA9C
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

		// Token: 0x0600016D RID: 365 RVA: 0x0000FAA6 File Offset: 0x0000EAA6
		public HttpClient() : this(null)
		{
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0000FAB1 File Offset: 0x0000EAB1
		public HttpClient(string url) : this(url, null)
		{
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000FABD File Offset: 0x0000EABD
		public HttpClient(string url, HttpClientContext context) : this(url, context, false)
		{
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000FACC File Offset: 0x0000EACC
		public HttpClient(string url, HttpClientContext context, bool keepContext)
		{
			this.url = url;
			this.context = context;
			this.keepContext = keepContext;
			bool flag = this.context == null;
			if (flag)
			{
				this.context = new HttpClientContext();
			}
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000FB58 File Offset: 0x0000EB58
		public void AttachFile(string fileName, string fieldName)
		{
			HttpUploadingFile item = new HttpUploadingFile(fileName, fieldName);
			this.files.Add(item);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000FB7C File Offset: 0x0000EB7C
		public void AttachFile(byte[] data, string fileName, string fieldName)
		{
			HttpUploadingFile item = new HttpUploadingFile(data, fileName, fieldName);
			this.files.Add(item);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000FBA0 File Offset: 0x0000EBA0
		public void Reset()
		{
			this.verb = HttpVerb.GET;
			this.files.Clear();
			this.postingData.Clear();
			this.responseHeaders = null;
			this.startPoint = 0;
			this.endPoint = 0;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000FBD8 File Offset: 0x0000EBD8
		private HttpWebRequest CreateRequest()
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(this.url);
			httpWebRequest.AllowAutoRedirect = false;
			httpWebRequest.CookieContainer = new CookieContainer();
			httpWebRequest.Headers.Add("Accept-Language", this.defaultLanguage);
			httpWebRequest.Accept = this.accept;
			httpWebRequest.UserAgent = this.userAgent;
			httpWebRequest.KeepAlive = false;
			bool flag = this.context.Cookies != null;
			if (flag)
			{
				httpWebRequest.CookieContainer.Add(this.context.Cookies);
			}
			bool flag2 = !string.IsNullOrEmpty(this.context.Referer);
			if (flag2)
			{
				httpWebRequest.Referer = this.context.Referer;
			}
			bool flag3 = this.verb == HttpVerb.HEAD;
			HttpWebRequest result;
			if (flag3)
			{
				httpWebRequest.Method = "HEAD";
				result = httpWebRequest;
			}
			else
			{
				bool flag4 = this.postingData.Count > 0 || this.files.Count > 0;
				if (flag4)
				{
					this.verb = HttpVerb.POST;
				}
				bool flag5 = this.verb == HttpVerb.POST;
				if (flag5)
				{
					httpWebRequest.Method = "POST";
					MemoryStream memoryStream = new MemoryStream();
					StreamWriter streamWriter = new StreamWriter(memoryStream);
					bool flag6 = this.files.Count > 0;
					if (flag6)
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
						foreach (HttpUploadingFile httpUploadingFile in this.files)
						{
							streamWriter.Write("--" + str + text);
							streamWriter.Write("Content-Disposition: form-data; name=\"{0}\"; filename=\"{1}\"{2}", httpUploadingFile.FieldName, httpUploadingFile.FileName, text);
							streamWriter.Write("Content-Type: application/octet-stream" + text + text);
							streamWriter.Flush();
							memoryStream.Write(httpUploadingFile.Data, 0, httpUploadingFile.Data.Length);
							streamWriter.Write(text);
							streamWriter.Write("--" + str + text);
						}
					}
					else
					{
						httpWebRequest.ContentType = "application/x-www-form-urlencoded";
						StringBuilder stringBuilder = new StringBuilder();
						foreach (string text3 in this.postingData.Keys)
						{
							stringBuilder.AppendFormat("{0}={1}&", HttpUtility.UrlEncode(text3), HttpUtility.UrlEncode(this.postingData[text3]));
						}
						bool flag7 = stringBuilder.Length > 0;
						if (flag7)
						{
							StringBuilder stringBuilder2 = stringBuilder;
							int length = stringBuilder2.Length;
							stringBuilder2.Length = length - 1;
						}
						streamWriter.Write(stringBuilder.ToString());
					}
					streamWriter.Flush();
					using (Stream requestStream = httpWebRequest.GetRequestStream())
					{
						memoryStream.WriteTo(requestStream);
					}
				}
				bool flag8 = this.startPoint != 0 && this.endPoint != 0;
				if (flag8)
				{
					httpWebRequest.AddRange(this.startPoint, this.endPoint);
				}
				else
				{
					bool flag9 = this.startPoint != 0 && this.endPoint == 0;
					if (flag9)
					{
						httpWebRequest.AddRange(this.startPoint);
					}
				}
				result = httpWebRequest;
			}
			return result;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00010018 File Offset: 0x0000F018
		public HttpWebResponse GetResponse()
		{
			HttpWebRequest httpWebRequest = this.CreateRequest();
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			this.responseHeaders = httpWebResponse.Headers;
			bool flag = this.keepContext;
			if (flag)
			{
				this.context.Cookies = httpWebResponse.Cookies;
				this.context.Referer = this.url;
			}
			return httpWebResponse;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0001007C File Offset: 0x0000F07C
		public Stream GetStream()
		{
			return this.GetResponse().GetResponseStream();
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0001009C File Offset: 0x0000F09C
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

		// Token: 0x06000178 RID: 376 RVA: 0x00010130 File Offset: 0x0000F130
		public string GetString()
		{
			byte[] bytes = this.GetBytes();
			string text = this.GetEncodingFromHeaders();
			bool flag = text == null;
			if (flag)
			{
				text = this.GetEncodingFromBody(bytes);
			}
			bool flag2 = text == null;
			Encoding encoding;
			if (flag2)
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

		// Token: 0x06000179 RID: 377 RVA: 0x000101A8 File Offset: 0x0000F1A8
		public string GetString(Encoding encoding)
		{
			byte[] bytes = this.GetBytes();
			return encoding.GetString(bytes);
		}

		// Token: 0x0600017A RID: 378 RVA: 0x000101C8 File Offset: 0x0000F1C8
		private string GetEncodingFromHeaders()
		{
			string result = null;
			string text = this.responseHeaders["Content-Type"];
			bool flag = text != null;
			if (flag)
			{
				int num = text.IndexOf("charset=");
				bool flag2 = num != -1;
				if (flag2)
				{
					result = text.Substring(num + 8);
				}
			}
			return result;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00010220 File Offset: 0x0000F220
		private string GetEncodingFromBody(byte[] data)
		{
			string text = null;
			string @string = Encoding.ASCII.GetString(data);
			bool flag = @string != null;
			if (flag)
			{
				int num = @string.IndexOf("charset=");
				bool flag2 = num != -1;
				if (flag2)
				{
					int num2 = @string.IndexOf("\"", num);
					bool flag3 = num2 != -1;
					if (flag3)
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

		// Token: 0x0600017C RID: 380 RVA: 0x000102B8 File Offset: 0x0000F2B8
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

		// Token: 0x0600017D RID: 381 RVA: 0x00010310 File Offset: 0x0000F310
		public void SaveAsFile(string fileName)
		{
			this.SaveAsFile(fileName, FileExistsAction.Overwrite);
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0001031C File Offset: 0x0000F31C
		public bool SaveAsFile(string fileName, FileExistsAction existsAction)
		{
			byte[] bytes = this.GetBytes();
			bool result;
			if (existsAction != FileExistsAction.Overwrite)
			{
				if (existsAction != FileExistsAction.Append)
				{
					bool flag = !File.Exists(fileName);
					if (flag)
					{
						using (BinaryWriter binaryWriter = new BinaryWriter(new FileStream(fileName, FileMode.Create, FileAccess.Write)))
						{
							binaryWriter.Write(bytes);
						}
						result = true;
					}
					else
					{
						result = false;
					}
				}
				else
				{
					using (BinaryWriter binaryWriter2 = new BinaryWriter(new FileStream(fileName, FileMode.Append, FileAccess.Write)))
					{
						binaryWriter2.Write(bytes);
					}
					result = true;
				}
			}
			else
			{
				using (BinaryWriter binaryWriter3 = new BinaryWriter(new FileStream(fileName, FileMode.OpenOrCreate, FileAccess.Write)))
				{
					binaryWriter3.Write(bytes);
				}
				result = true;
			}
			return result;
		}

		// Token: 0x0400006F RID: 111
		private bool keepContext;

		// Token: 0x04000070 RID: 112
		private string defaultLanguage = "zh-CN";

		// Token: 0x04000071 RID: 113
		private Encoding defaultEncoding = Encoding.UTF8;

		// Token: 0x04000072 RID: 114
		private string accept = "*/*";

		// Token: 0x04000073 RID: 115
		private string userAgent = "Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.2; SV1; .NET CLR 1.1.4322; .NET CLR 2.0.50727)";

		// Token: 0x04000074 RID: 116
		private HttpVerb verb = HttpVerb.GET;

		// Token: 0x04000075 RID: 117
		private HttpClientContext context;

		// Token: 0x04000076 RID: 118
		private readonly List<HttpUploadingFile> files = new List<HttpUploadingFile>();

		// Token: 0x04000077 RID: 119
		private readonly Dictionary<string, string> postingData = new Dictionary<string, string>();

		// Token: 0x04000078 RID: 120
		private string url;

		// Token: 0x04000079 RID: 121
		private WebHeaderCollection responseHeaders;

		// Token: 0x0400007A RID: 122
		private int startPoint;

		// Token: 0x0400007B RID: 123
		private int endPoint;
	}
}
