using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace System.Web
{
	// Token: 0x0200002D RID: 45
	[TypeForwardedFrom("System.Web.Abstractions, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public class HttpPostedFileWrapper : HttpPostedFileBase
	{
		// Token: 0x060002DB RID: 731 RVA: 0x0000521D File Offset: 0x0000341D
		public HttpPostedFileWrapper(HttpPostedFile httpPostedFile)
		{
			if (httpPostedFile == null)
			{
				throw new ArgumentNullException("httpPostedFile");
			}
			this._file = httpPostedFile;
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060002DC RID: 732 RVA: 0x0000523A File Offset: 0x0000343A
		public override int ContentLength
		{
			get
			{
				return this._file.ContentLength;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060002DD RID: 733 RVA: 0x00005247 File Offset: 0x00003447
		public override string ContentType
		{
			get
			{
				return this._file.ContentType;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060002DE RID: 734 RVA: 0x00005254 File Offset: 0x00003454
		public override string FileName
		{
			get
			{
				return this._file.FileName;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060002DF RID: 735 RVA: 0x00005261 File Offset: 0x00003461
		public override Stream InputStream
		{
			get
			{
				return this._file.InputStream;
			}
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0000526E File Offset: 0x0000346E
		public override void SaveAs(string filename)
		{
			this._file.SaveAs(filename);
		}

		// Token: 0x0400010C RID: 268
		private HttpPostedFile _file;
	}
}
