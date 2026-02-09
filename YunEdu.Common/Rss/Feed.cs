using System;
using System.IO;
using System.Net;
using System.Text;
using System.Xml;

namespace YunEdu.Common.Rss
{
	// Token: 0x02000049 RID: 73
	public class Feed
	{
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0001A570 File Offset: 0x00019570
		// (set) Token: 0x06000295 RID: 661 RVA: 0x0001A588 File Offset: 0x00019588
		public string url
		{
			get
			{
				return this._url;
			}
			set
			{
				this._url = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000296 RID: 662 RVA: 0x0001A594 File Offset: 0x00019594
		public DateTime lastModified
		{
			get
			{
				return this._lastModified;
			}
		}

		// Token: 0x17000037 RID: 55
		// (set) Token: 0x06000297 RID: 663 RVA: 0x0001A5AC File Offset: 0x000195AC
		public DateTime lstRssDate
		{
			set
			{
				this._lastRssDate = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000298 RID: 664 RVA: 0x0001A5B8 File Offset: 0x000195B8
		public Channel Channel
		{
			get
			{
				return this.channel;
			}
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0001A5D0 File Offset: 0x000195D0
		public Feed()
		{
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0001A5E5 File Offset: 0x000195E5
		public Feed(string url, DateTime dt)
		{
			this._url = url;
			this._lastRssDate = dt;
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0001A608 File Offset: 0x00019608
		public void Read(int style)
		{
			XmlDocument xmlDocument = new XmlDocument();
			bool flag = style == 1;
			if (flag)
			{
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(this._url);
				httpWebRequest.Timeout = 150000;
				httpWebRequest.UserAgent = "Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.1; SV1; .NET CLR 2.0.40607; .NET CLR 1.1.4322)";
				HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				this._lastModified = httpWebResponse.LastModified;
				Stream responseStream = httpWebResponse.GetResponseStream();
				bool flag2 = this.Get_CH(httpWebResponse.Headers["Content-Type"].ToString()) == "GBK";
				if (flag2)
				{
					StreamReader txtReader = new StreamReader(responseStream, Encoding.GetEncoding("GB2312"));
					xmlDocument.Load(txtReader);
				}
				else
				{
					xmlDocument.Load(responseStream);
				}
			}
			else
			{
				xmlDocument.Load(this._url);
			}
			bool flag3 = this._lastRssDate < this._lastModified || style != 1;
			if (flag3)
			{
				XmlNodeList xmlNodeList = xmlDocument.DocumentElement["channel"].SelectNodes("item");
				int count = xmlNodeList.Count;
				foreach (object obj in xmlNodeList)
				{
					XmlNode xmlNode = (XmlNode)obj;
					Item item = new Item();
					item.title = xmlNode.SelectSingleNode("title").InnerText.Replace("'", "''");
					item.link = xmlNode.SelectSingleNode("link").InnerText.Replace("'", "''");
					item.category = xmlNode.SelectSingleNode("category").InnerText.Replace("'", "''");
					item.description = xmlNode.SelectSingleNode("description").InnerText.Replace("'", "''");
					try
					{
						item.pubDate = xmlNode.SelectSingleNode("pubDate").InnerText;
					}
					catch
					{
						item.pubDate = this._lastModified.ToString();
					}
					this.channel.Items.Add(item);
				}
			}
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0001A890 File Offset: 0x00019890
		public string Create()
		{
			return "";
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0001A8A8 File Offset: 0x000198A8
		private string Get_CH(string s)
		{
			int num = s.IndexOf("charset=") + 8;
			return s.Substring(num, s.Length - num);
		}

		// Token: 0x040000AB RID: 171
		private string _url;

		// Token: 0x040000AC RID: 172
		private DateTime _lastModified;

		// Token: 0x040000AD RID: 173
		private DateTime _lastRssDate;

		// Token: 0x040000AE RID: 174
		private Channel channel = new Channel();
	}
}
