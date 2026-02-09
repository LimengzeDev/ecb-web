using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Net.Http.Headers;
using System.Net.Http.Properties;
using System.Web.Http;

namespace System.Net.Http
{
	// Token: 0x02000065 RID: 101
	public class MultipartFileStreamProvider : MultipartStreamProvider
	{
		// Token: 0x060002FB RID: 763 RVA: 0x0000DB6D File Offset: 0x0000BD6D
		public MultipartFileStreamProvider(string rootPath) : this(rootPath, 4096)
		{
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0000DB7C File Offset: 0x0000BD7C
		public MultipartFileStreamProvider(string rootPath, int bufferSize)
		{
			if (rootPath == null)
			{
				throw Error.ArgumentNull("rootPath");
			}
			if (bufferSize < 1)
			{
				throw Error.ArgumentMustBeGreaterThanOrEqualTo("bufferSize", bufferSize, 1);
			}
			this._rootPath = Path.GetFullPath(rootPath);
			this._bufferSize = bufferSize;
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060002FD RID: 765 RVA: 0x0000DBE1 File Offset: 0x0000BDE1
		public Collection<MultipartFileData> FileData
		{
			get
			{
				return this._fileData;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060002FE RID: 766 RVA: 0x0000DBE9 File Offset: 0x0000BDE9
		protected string RootPath
		{
			get
			{
				return this._rootPath;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060002FF RID: 767 RVA: 0x0000DBF1 File Offset: 0x0000BDF1
		protected int BufferSize
		{
			get
			{
				return this._bufferSize;
			}
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0000DBFC File Offset: 0x0000BDFC
		public override Stream GetStream(HttpContent parent, HttpContentHeaders headers)
		{
			if (parent == null)
			{
				throw Error.ArgumentNull("parent");
			}
			if (headers == null)
			{
				throw Error.ArgumentNull("headers");
			}
			string text;
			try
			{
				string localFileName = this.GetLocalFileName(headers);
				text = Path.Combine(this._rootPath, Path.GetFileName(localFileName));
			}
			catch (Exception innerException)
			{
				throw Error.InvalidOperation(innerException, Resources.MultipartStreamProviderInvalidLocalFileName, new object[0]);
			}
			MultipartFileData item = new MultipartFileData(headers, text);
			this._fileData.Add(item);
			return File.Create(text, this._bufferSize, FileOptions.Asynchronous);
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000DC8C File Offset: 0x0000BE8C
		public virtual string GetLocalFileName(HttpContentHeaders headers)
		{
			if (headers == null)
			{
				throw Error.ArgumentNull("headers");
			}
			return string.Format(CultureInfo.InvariantCulture, "BodyPart_{0}", new object[]
			{
				Guid.NewGuid()
			});
		}

		// Token: 0x04000169 RID: 361
		private const int MinBufferSize = 1;

		// Token: 0x0400016A RID: 362
		private const int DefaultBufferSize = 4096;

		// Token: 0x0400016B RID: 363
		private string _rootPath;

		// Token: 0x0400016C RID: 364
		private int _bufferSize = 4096;

		// Token: 0x0400016D RID: 365
		private Collection<MultipartFileData> _fileData = new Collection<MultipartFileData>();
	}
}
