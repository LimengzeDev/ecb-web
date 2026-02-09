using System;
using System.IO;
using System.Net;
using System.Web;

// Token: 0x02000242 RID: 578
public class Crawler
{
	// Token: 0x1700011B RID: 283
	// (get) Token: 0x060010F2 RID: 4338 RVA: 0x0015372D File Offset: 0x0015192D
	// (set) Token: 0x060010F3 RID: 4339 RVA: 0x00153735 File Offset: 0x00151935
	public string SourceUrl { get; set; }

	// Token: 0x1700011C RID: 284
	// (get) Token: 0x060010F4 RID: 4340 RVA: 0x0015373E File Offset: 0x0015193E
	// (set) Token: 0x060010F5 RID: 4341 RVA: 0x00153746 File Offset: 0x00151946
	public string ServerUrl { get; set; }

	// Token: 0x1700011D RID: 285
	// (get) Token: 0x060010F6 RID: 4342 RVA: 0x0015374F File Offset: 0x0015194F
	// (set) Token: 0x060010F7 RID: 4343 RVA: 0x00153757 File Offset: 0x00151957
	public string State { get; set; }

	// Token: 0x1700011E RID: 286
	// (get) Token: 0x060010F8 RID: 4344 RVA: 0x00153760 File Offset: 0x00151960
	// (set) Token: 0x060010F9 RID: 4345 RVA: 0x00153768 File Offset: 0x00151968
	private HttpServerUtility Server { get; set; }

	// Token: 0x060010FA RID: 4346 RVA: 0x00153771 File Offset: 0x00151971
	public Crawler(string sourceUrl, HttpServerUtility server)
	{
		this.SourceUrl = sourceUrl;
		this.Server = server;
	}

	// Token: 0x060010FB RID: 4347 RVA: 0x00153788 File Offset: 0x00151988
	public Crawler Fetch()
	{
		HttpWebRequest httpWebRequest = WebRequest.Create(this.SourceUrl) as HttpWebRequest;
		Crawler result;
		using (HttpWebResponse httpWebResponse = httpWebRequest.GetResponse() as HttpWebResponse)
		{
			if (httpWebResponse.StatusCode != HttpStatusCode.OK)
			{
				this.State = string.Concat(new object[]
				{
					"Url returns ",
					httpWebResponse.StatusCode,
					", ",
					httpWebResponse.StatusDescription
				});
				result = this;
			}
			else if (httpWebResponse.ContentType.IndexOf("image") == -1)
			{
				this.State = "Url is not an image";
				result = this;
			}
			else
			{
				this.ServerUrl = PathFormatter.Format(Path.GetFileName(this.SourceUrl), Config.GetString("catcherPathFormat"));
				string path = this.Server.MapPath(this.ServerUrl);
				if (!Directory.Exists(Path.GetDirectoryName(path)))
				{
					Directory.CreateDirectory(Path.GetDirectoryName(path));
				}
				try
				{
					Stream responseStream = httpWebResponse.GetResponseStream();
					BinaryReader binaryReader = new BinaryReader(responseStream);
					byte[] bytes;
					using (MemoryStream memoryStream = new MemoryStream())
					{
						byte[] array = new byte[4096];
						int count;
						while ((count = binaryReader.Read(array, 0, array.Length)) != 0)
						{
							memoryStream.Write(array, 0, count);
						}
						bytes = memoryStream.ToArray();
					}
					File.WriteAllBytes(path, bytes);
					this.State = "SUCCESS";
				}
				catch (Exception ex)
				{
					this.State = "抓取错误：" + ex.Message;
				}
				result = this;
			}
		}
		return result;
	}
}
