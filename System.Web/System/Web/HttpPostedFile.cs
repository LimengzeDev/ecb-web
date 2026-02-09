using System;
using System.IO;
using System.Web.Configuration;

namespace System.Web
{
	// Token: 0x020000A9 RID: 169
	public sealed class HttpPostedFile
	{
		// Token: 0x06000A6B RID: 2667 RVA: 0x00017FA8 File Offset: 0x000161A8
		internal HttpPostedFile(string filename, string contentType, HttpInputStream stream)
		{
			this._filename = filename;
			this._contentType = contentType;
			this._stream = stream;
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000A6C RID: 2668 RVA: 0x00017FC5 File Offset: 0x000161C5
		public string FileName
		{
			get
			{
				return this._filename;
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000A6D RID: 2669 RVA: 0x00017FCD File Offset: 0x000161CD
		public string ContentType
		{
			get
			{
				return this._contentType;
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x00017FD5 File Offset: 0x000161D5
		public int ContentLength
		{
			get
			{
				return (int)this._stream.Length;
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000A6F RID: 2671 RVA: 0x00017FE3 File Offset: 0x000161E3
		public Stream InputStream
		{
			get
			{
				return this._stream;
			}
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x00017FEC File Offset: 0x000161EC
		public void SaveAs(string filename)
		{
			if (!Path.IsPathRooted(filename))
			{
				HttpRuntimeSection httpRuntime = RuntimeConfig.GetConfig().HttpRuntime;
				if (httpRuntime.RequireRootedSaveAsPath)
				{
					throw new HttpException(SR.GetString("SaveAs_requires_rooted_path", new object[]
					{
						filename
					}));
				}
			}
			FileStream fileStream = new FileStream(filename, FileMode.Create);
			try
			{
				this._stream.WriteTo(fileStream);
				fileStream.Flush();
			}
			finally
			{
				fileStream.Close();
			}
		}

		// Token: 0x040003C8 RID: 968
		private string _filename;

		// Token: 0x040003C9 RID: 969
		private string _contentType;

		// Token: 0x040003CA RID: 970
		private HttpInputStream _stream;
	}
}
