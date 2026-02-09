using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace System.Net.Http
{
	// Token: 0x02000012 RID: 18
	public abstract class MultipartStreamProvider
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000072 RID: 114 RVA: 0x000041F8 File Offset: 0x000023F8
		public Collection<HttpContent> Contents
		{
			get
			{
				return this._contents;
			}
		}

		// Token: 0x06000073 RID: 115
		public abstract Stream GetStream(HttpContent parent, HttpContentHeaders headers);

		// Token: 0x06000074 RID: 116 RVA: 0x00004200 File Offset: 0x00002400
		public virtual Task ExecutePostProcessingAsync()
		{
			return TaskHelpers.Completed();
		}

		// Token: 0x04000016 RID: 22
		private Collection<HttpContent> _contents = new Collection<HttpContent>();
	}
}
